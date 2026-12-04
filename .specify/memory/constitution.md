# DropZone Constitution

## Core Principles

### I. Test-First (NON-NEGOTIABLE)

- Every behavior change MUST start with an automated test that fails before the code is written
  (Red → Green → Refactor).
- Game logic (rules, scoring, state transitions, physics/collision, input mapping) MUST be
  separated from rendering so it can be unit-tested without a browser canvas.
- A feature is not done until its tests pass in CI/locally and cover the acceptance scenarios
  from its spec.
- Bug fixes MUST include a regression test that reproduces the bug.

Rationale: Games accumulate subtle state bugs; tests written first keep the rules honest and
make refactoring safe.

### II. Security & Privacy

- Secrets, API keys and credentials MUST NOT be committed to the repository or shipped in
  client bundles.
- All external input (player input, network messages, URL parameters, saved/loaded game data)
  MUST be validated before use; the client MUST NOT be trusted for authoritative outcomes in
  any multiplayer or leaderboard feature.
- The game MUST collect no personal data beyond what a feature strictly needs; any data
  collection MUST be stated in the feature spec.
- Dependencies MUST come from reputable sources, be pinned, and be kept free of known
  high-severity vulnerabilities.

Rationale: A browser game is public by nature; protecting players and the codebase is a
baseline, not a feature.

### III. Simplicity (YAGNI)

- Build only what the current spec requires; speculative features, abstractions and
  configuration MUST NOT be added.
- Each new dependency, framework or architectural layer MUST be justified in the plan's
  Complexity Tracking table, including the simpler alternative that was rejected and why.
- Prefer the platform (standard web APIs) over libraries when the platform is sufficient.

Rationale: A small, readable codebase ships faster and is easier for both humans and agents to
reason about.

### IV. Ask Before Major Decisions

- AI agents MUST stop and ask the project owner before making any major decision, including:
  choosing or changing the tech stack or a framework, adding a runtime dependency, changing
  the architecture or data/save formats, deleting or rewriting substantial existing work,
  changing game design (core mechanics, rules, art direction), and anything outward-facing
  (publishing, deploying, pushing, opening PRs).
- Minor, easily reversible choices within an approved plan MAY be made without asking, but
  MUST be noted in the agent's summary.
- When in doubt whether a decision is major, the agent MUST treat it as major and ask.

Rationale: The owner keeps control of direction; agents move fast on the details without
surprising them.

### V. Browser-Native, Zero Install

- The game MUST run directly in a current evergreen desktop browser (Chromium-based, Firefox,
  Safari) by opening a URL — no installer, plugin, extension or native runtime.
- Players MUST NOT be required to create an account to start playing.
- The playable build MUST be deployable as static files unless a spec explicitly requires a
  server component and the owner has approved it (Principle IV).

Rationale: Zero friction from link to gameplay is the core player experience.

### VI. Original Content Only

- All graphics, audio, music, characters, level designs, names and branding MUST be original
  to this project or come from sources whose license explicitly permits this use, with the
  license recorded in the repository.
- The game MUST NOT recreate, imitate or reference the names, characters, art, music, levels
  or recognizable look of an existing game or franchise.
- Generated or third-party assets MUST have their origin and license documented
  (e.g., in an `ASSETS.md` or `CREDITS.md`).

Rationale: Original content keeps DropZone legally safe and gives it its own identity.

## Platform & Content Constraints

- **Target**: Modern evergreen browsers on desktop; mobile/touch support is in scope only when
  a spec requires it.
- **Tech stack** (approved by the owner; features 001–003):
  - C# / .NET 10 with Blazor WebAssembly (standalone, static files), no third-party runtime
    packages.
  - Game rules, audio synthesis and font data live in the `DropZone.Core` class library; tests
    use xUnit.
  - JavaScript is limited to small, project-owned ES modules that wrap browser APIs Blazor
    cannot reach (currently `wwwroot/js/audio.js` for Web Audio, approved 2026-12-04). Such
    modules MUST NOT hold game rules. Each new module or JS dependency needs owner approval
    (Principle IV).
  - Changing any of the above requires an amendment.
- **Performance**: Gameplay SHOULD hold a steady 60 fps on a mid-range laptop; each plan MUST
  state concrete performance and load-size targets for its feature.
- **Assets**: Stored in the repository (or a documented asset pipeline) together with their
  origin/license records (Principle VI).

## Development Workflow & Quality Gates

- Work follows the Spec Kit flow: `/speckit-specify` → `/speckit-clarify` (as needed) →
  `/speckit-plan` → `/speckit-tasks` → `/speckit-implement`.
- Every plan MUST pass the Constitution Check gate before Phase 0 research and again after
  design; violations MUST be listed in Complexity Tracking or the plan is rejected.
- Before merging, a change MUST: pass all tests, introduce no committed secrets, document any new
  asset licenses, and run in at least one supported browser without errors.
- Commits and pushes to shared branches happen only with the owner's approval (Principle IV).

## Governance

- This constitution supersedes all other project practices and guidance. Where a runtime
  guidance file (e.g., `CLAUDE.md`) conflicts with it, the constitution wins.
- **Amendments**: Proposed via `/speckit-constitution`, reviewed and approved by the project owner,
  and recorded with a Sync Impact Report. Amendments that invalidate existing plans MUST
  include a migration note.
- **Versioning** (semantic):
  - MAJOR — a principle is removed or redefined incompatibly.
  - MINOR — a principle or section is added or materially expanded.
  - PATCH — clarifications and wording fixes with no change in meaning.
- **Compliance**: Every plan, task list and review MUST check against these principles;
  `/speckit-analyze` findings that conflict with the constitution are treated as CRITICAL.

**Version**: 1.1.0 | **Ratified**: 2026-12-03 | **Last Amended**: 2026-12-04
