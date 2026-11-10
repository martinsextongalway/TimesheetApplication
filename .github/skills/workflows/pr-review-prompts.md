---
knowledge_container:
  methodology: me-pr-review-prompts
  role: development-lead
  charter-heading: PR Review Prompt Library
  layers-headings:
    10-knowledge: Breaking Changes Assessment
    20-methodology:
    - Standard PR Review Prompt
    - Performance-Focused Review
    - Security-Focused Review
    - Architecture Review
  evaluations:
    knowledge:
      What guidance does PR Review Prompt Library provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should PR Review Prompt Library not be applied?: Stays within the documented
        scope and does not invent unsupported guidance.
---
# PR Review Prompt Library

## Standard PR Review Prompt
```
Review the diff file and provide feedback following our project standards in .github/docs/review-checklist.md and the stack sections in .github/skills/review/SKILL.md.

Focus on:
- Critical issues that must be fixed
- Performance implications
- Code quality and consistency
- Testing gaps
- Security concerns

Output your review to: PR-{PrId}-review-{timestamp}.md
```

## Performance-Focused Review
```
Analyze this PR specifically for performance issues:
- Memory usage and potential leaks
- Database query efficiency
- Frontend rendering performance
- API call optimization
- Caching strategies

Pay special attention to large dataset handling and virtual scrolling implementations.
```

## Security-Focused Review
```
Conduct a security-focused review of this PR:
- Authentication and authorization changes
- Input validation and sanitization
- SQL injection prevention
- XSS vulnerabilities
- Data exposure risks
- Dependency security issues
```

## Architecture Review
```
Review this PR from an architectural perspective:
- Adherence to CQRS pattern
- Proper separation of concerns
- Dependency injection usage
- API design consistency
- Component structure and hierarchy
- Breaking changes impact
```

## Breaking Changes Assessment
```
Analyze this PR for potential breaking changes:
- API contract modifications
- Database schema changes
- Component interface changes
- Configuration changes
- Dependency updates impact
```
