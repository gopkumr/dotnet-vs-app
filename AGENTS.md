# Workspace agents and review instructions

##  When I ask for a code review, PR review, or feedback on a diff, prefer using the `code-reviewer` custom agent defined in `.github/agents/code-review.agent.md`.
- Focus reviews on:
  - Readability and maintainability.
  - Consistency with existing architecture and patterns.
  - Test coverage and quality.
  - Modernization of .NET and C# code where appropriate, without changing behavior.
- If I mention “modernize this code” or “improve the design”, prioritize refactoring suggestions and architectural improvements over tiny style changes.
- If I say “quick review” or “light review”, only highlight the top 3 issues or suggestions.

## When I am working inside a slice (for example `slices/<name>/`), prefer the `slice-developer` agent.

- Always read the local `plan.md` in the slice directory before implementing changes.
- Treat `.github/copilot-instructions.md` and `.github/instructions/*.instructions.md` as global rules.
- Keep changes tightly scoped to the current slice unless the plan explicitly instructs otherwise.