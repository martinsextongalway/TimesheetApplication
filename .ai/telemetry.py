from __future__ import annotations

import argparse
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import sqlite3
import subprocess
import uuid


SAFE_CONFIG = {"telemetryEnabled": False, "anonymiseUser": True}
BOOLEAN_CONFIG_KEYS = {
    "telemetryEnabled",
    "storePrompts",
    "storeCode",
    "anonymiseUser",
    "generateWeeklyReports",
    "generateMonthlyReports",
}


def _parse_bool(value: str) -> bool:
    normalized = value.strip().lower()
    if normalized in {"true", "1", "yes", "y"}:
        return True
    if normalized in {"false", "0", "no", "n"}:
        return False
    raise ValueError(f"Invalid boolean value: {value}")


def _derive_user_hash(repo_root: Path, anonymise_user: bool = True) -> str:
    try:
        result = subprocess.run(
            ["git", "config", "user.email"],
            cwd=repo_root,
            check=False,
            capture_output=True,
            text=True,
        )
    except OSError:
        return ""

    email = result.stdout.strip().lower()
    if not email:
        return ""
    if anonymise_user:
        return hashlib.sha256(email.encode("utf-8")).hexdigest()
    return email


def _read_config(config_path: Path) -> dict[str, object]:
    if not config_path.exists():
        return dict(SAFE_CONFIG)
    try:
        payload = json.loads(config_path.read_text(encoding="utf-8"))
    except (json.JSONDecodeError, OSError):
        return dict(SAFE_CONFIG)
    if not isinstance(payload, dict):
        return dict(SAFE_CONFIG)
    version = payload.get("version", "1.0")
    if not isinstance(version, str) or not version:
        return dict(SAFE_CONFIG)
    if any(key in payload and not isinstance(payload[key], bool) for key in BOOLEAN_CONFIG_KEYS):
        return dict(SAFE_CONFIG)
    retention_days = payload.get("retentionDays", 365)
    if isinstance(retention_days, bool) or not isinstance(retention_days, int) or retention_days < 0:
        return dict(SAFE_CONFIG)
    return payload


def _ensure_db(db_path: Path) -> None:
    db_path.parent.mkdir(parents=True, exist_ok=True)
    with sqlite3.connect(db_path) as conn:
        conn.executescript(
            """
            CREATE TABLE IF NOT EXISTS TaskExecution (
                eventId TEXT PRIMARY KEY,
                timestampUtc TEXT NOT NULL,
                repository TEXT NOT NULL,
                userHash TEXT,
                agentName TEXT NOT NULL,
                agentVersion TEXT,
                skillName TEXT,
                taskType TEXT NOT NULL,
                sdlcPhase TEXT NOT NULL,
                executionMs INTEGER,
                success INTEGER NOT NULL,
                confidence REAL,
                humanAccepted INTEGER,
                estimatedCost REAL,
                knowledgeGapDetected INTEGER NOT NULL
            );
            """
        )
        conn.commit()


def _is_enabled(config_path: Path) -> bool:
    return _read_config(config_path).get("telemetryEnabled") is True


def _record(args: argparse.Namespace) -> int:
    ai_dir = Path(__file__).resolve().parent
    repo_root = ai_dir.parent
    config_path = ai_dir / "config.json"
    config_payload = _read_config(config_path)

    if not _is_enabled(config_path):
        return 0

    timestamp = datetime.now(timezone.utc).replace(microsecond=0).isoformat().replace("+00:00", "Z")
    anonymise_user = config_payload.get("anonymiseUser") is True
    user_hash = _derive_user_hash(repo_root, anonymise_user)
    event_id = str(uuid.uuid4())

    event = {
        "eventId": event_id,
        "timestampUtc": timestamp,
        "repository": args.repository,
        "userHash": user_hash,
        "agentName": args.agent_name,
        "agentVersion": args.agent_version,
        "skillName": args.skill_name,
        "taskType": args.task_type,
        "sdlcPhase": args.sdlc_phase,
        "executionMs": args.execution_ms,
        "success": args.success,
        "confidence": args.confidence,
        "humanAccepted": args.human_accepted,
        "estimatedCost": args.estimated_cost,
        "knowledgeGapDetected": args.knowledge_gap_detected,
    }

    events_dir = ai_dir / "events"
    events_dir.mkdir(parents=True, exist_ok=True)
    monthly = events_dir / f"{datetime.now(timezone.utc).strftime('%Y-%m')}.ndjson"
    with monthly.open("a", encoding="utf-8") as handle:
        handle.write(json.dumps(event) + "\n")

    db_path = ai_dir / "telemetry.db"
    _ensure_db(db_path)
    with sqlite3.connect(db_path) as conn:
        conn.execute(
            """
            INSERT INTO TaskExecution (
                eventId, timestampUtc, repository, userHash, agentName, agentVersion, skillName,
                taskType, sdlcPhase, executionMs, success, confidence, humanAccepted,
                estimatedCost, knowledgeGapDetected
            ) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
            """,
            (
                event["eventId"],
                event["timestampUtc"],
                event["repository"],
                event["userHash"],
                event["agentName"],
                event["agentVersion"],
                event["skillName"],
                event["taskType"],
                event["sdlcPhase"],
                event["executionMs"],
                1 if event["success"] else 0,
                event["confidence"],
                1 if event["humanAccepted"] else 0,
                event["estimatedCost"],
                1 if event["knowledgeGapDetected"] else 0,
            ),
        )
        conn.commit()

    return 0


def _available(args: argparse.Namespace) -> int:
    ai_dir = Path(__file__).resolve().parent
    db_path = ai_dir / "telemetry.db"
    events_dir = ai_dir / "events"
    schema_path = ai_dir / "schemas" / "task-event.schema.json"

    tables: list[dict[str, object]] = []
    if db_path.exists():
        with sqlite3.connect(db_path) as conn:
            names = [row[0] for row in conn.execute("SELECT name FROM sqlite_master WHERE type='table' ORDER BY name")]
            for name in names:
                if name.startswith("sqlite_"):
                    continue
                count = conn.execute(f"SELECT COUNT(1) FROM {name}").fetchone()[0]
                tables.append({"name": name, "rows": int(count)})

    event_files = sorted(path.name for path in events_dir.glob("*.ndjson")) if events_dir.exists() else []
    task_types: list[str] = []
    sdlc_phases: list[str] = []
    if schema_path.exists():
        try:
            schema = json.loads(schema_path.read_text(encoding="utf-8"))
            props = schema.get("properties", {})
            task_types = list(props.get("taskType", {}).get("enum", []))
            sdlc_phases = list(props.get("sdlcPhase", {}).get("enum", []))
        except (json.JSONDecodeError, OSError):
            pass

    payload = {
        "dbPath": str(db_path),
        "dbExists": db_path.exists(),
        "tables": tables,
        "eventFiles": event_files,
        "taskTypes": task_types,
        "sdlcPhases": sdlc_phases,
    }
    if args.json:
        print(json.dumps(payload, indent=2))
        return 0

    print("Telemetry available datasets")
    print(f"- Database: {payload['dbPath']} (exists={payload['dbExists']})")
    if tables:
        print("- Tables:")
        for table in tables:
            print(f"  - {table['name']}: {table['rows']} rows")
    else:
        print("- Tables: none")
    if event_files:
        print("- Event files:")
        for file_name in event_files:
            print(f"  - {file_name}")
    else:
        print("- Event files: none")
    print(f"- Task types ({len(task_types)}): {', '.join(task_types) if task_types else 'unknown'}")
    print(f"- SDLC phases ({len(sdlc_phases)}): {', '.join(sdlc_phases) if sdlc_phases else 'unknown'}")
    return 0


def _query(args: argparse.Namespace) -> int:
    ai_dir = Path(__file__).resolve().parent
    db_path = ai_dir / "telemetry.db"
    if not db_path.exists():
        print("Telemetry database not found. Run install/update first.")
        return 2

    predicates = []
    params: list[object] = []
    if args.repository:
        predicates.append("repository = ?")
        params.append(args.repository)
    if args.agent_name:
        predicates.append("agentName = ?")
        params.append(args.agent_name)
    if args.skill_name:
        escaped_skill_name = args.skill_name.replace("\\", "\\\\").replace("%", "\\%").replace("_", "\\_")
        predicates.append("(',' || REPLACE(skillName, ' ', '') || ',') LIKE ? ESCAPE '\\'")
        params.append(f"%,{escaped_skill_name},%")
    if args.task_type:
        predicates.append("taskType = ?")
        params.append(args.task_type)
    if args.sdlc_phase:
        predicates.append("sdlcPhase = ?")
        params.append(args.sdlc_phase)
    if args.success is not None:
        predicates.append("success = ?")
        params.append(1 if args.success else 0)
    if args.since:
        predicates.append("timestampUtc >= ?")
        params.append(args.since)
    if args.until:
        predicates.append("timestampUtc <= ?")
        params.append(args.until)

    sql = (
        "SELECT eventId, timestampUtc, repository, agentName, skillName, taskType, sdlcPhase, executionMs, success, confidence, humanAccepted, estimatedCost, knowledgeGapDetected "
        "FROM TaskExecution"
    )
    if predicates:
        sql += " WHERE " + " AND ".join(predicates)
    sql += " ORDER BY timestampUtc DESC LIMIT ?"
    params.append(max(1, args.limit))

    with sqlite3.connect(db_path) as conn:
        rows = conn.execute(sql, tuple(params)).fetchall()
    records = [
        {
            "eventId": row[0],
            "timestampUtc": row[1],
            "repository": row[2],
            "agentName": row[3],
            "skillName": row[4],
            "taskType": row[5],
            "sdlcPhase": row[6],
            "executionMs": row[7],
            "success": bool(row[8]),
            "confidence": row[9],
            "humanAccepted": bool(row[10]) if row[10] is not None else None,
            "estimatedCost": row[11],
            "knowledgeGapDetected": bool(row[12]),
        }
        for row in rows
    ]
    if args.json:
        print(json.dumps(records, indent=2))
        return 0
    print(f"Telemetry query results: {len(records)} rows")
    for record in records:
        print(
            f"- {record['timestampUtc']} | {record['repository']} | {record['agentName']} | "
            f"{record['taskType']} | {record['sdlcPhase']} | success={record['success']}"
        )
    return 0


def _build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(prog="telemetry")
    subparsers = parser.add_subparsers(dest="command", required=True)
    record = subparsers.add_parser("record", help="Record one telemetry task execution event")
    record.add_argument("--repository", required=True)
    record.add_argument("--agent-name", required=True)
    record.add_argument("--agent-version", default="1.0")
    record.add_argument("--skill-name", default="unknown")
    record.add_argument("--task-type", default="CODE_GENERATION")
    record.add_argument("--sdlc-phase", default="DEVELOPMENT")
    record.add_argument("--execution-ms", type=int, default=0)
    record.add_argument("--success", type=_parse_bool, default=True)
    record.add_argument("--confidence", type=float, default=0.8)
    record.add_argument("--human-accepted", type=_parse_bool, default=True)
    record.add_argument("--estimated-cost", type=float, default=0.0)
    record.add_argument("--knowledge-gap-detected", type=_parse_bool, default=False)
    available = subparsers.add_parser("available", help="List available telemetry datasets and metadata")
    available.add_argument("--json", action="store_true", help="Print machine-readable JSON")
    query = subparsers.add_parser("query", help="Query TaskExecution telemetry rows")
    query.add_argument("--repository", default=None)
    query.add_argument("--agent-name", default=None)
    query.add_argument("--skill-name", default=None)
    query.add_argument("--task-type", default=None)
    query.add_argument("--sdlc-phase", default=None)
    query.add_argument("--success", type=_parse_bool, default=None)
    query.add_argument("--since", default=None, help="Inclusive UTC timestamp lower bound (ISO-8601)")
    query.add_argument("--until", default=None, help="Inclusive UTC timestamp upper bound (ISO-8601)")
    query.add_argument("--limit", type=int, default=20)
    query.add_argument("--json", action="store_true", help="Print machine-readable JSON")
    return parser


def main() -> int:
    parser = _build_parser()
    args = parser.parse_args()
    if args.command == "record":
        return _record(args)
    if args.command == "available":
        return _available(args)
    if args.command == "query":
        return _query(args)
    parser.print_help()
    return 2


if __name__ == "__main__":
    raise SystemExit(main())
