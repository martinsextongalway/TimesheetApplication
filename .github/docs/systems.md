# Systems

Feature and module index for Standalone Application.

## Feature Index
- Name
- Path or route
- Owner module
- Dependencies

Example entries to include and keep current:
- CLI command parsing and dispatch (`agent-pack <command>`) owned by `agent_pack_cli/cli.py`
- Telemetry inspection/query (`agent-pack telemetry`) owned by `agent_pack_cli/cli.py` and local runtime `.ai/telemetry.py`

## API Module Index
- Endpoint group
- Location
- Key commands/queries

For CLI-first repositories, list the command surface explicitly (for example: install, validate, intro, update, update-skills, setup, export, telemetry).

## Contracts Overview
- Public interfaces and external integrations to protect.
