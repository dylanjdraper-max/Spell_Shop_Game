# Walk-and-design handoff — 2026-12-29

Scope: books-only Unity alpha. Source: creator's voice workshop and Master Project Instructions v0.0.3. Latest explicit decisions take precedence. No code changes or tests performed. The creator withdrew an unfinished order-generation idea; it is excluded. Preserve existing architecture until inspected.

## D01 — approved
Student's physical class schedule replaces separate clipboard; class and professor drive lookup. Timetable is flavor; faculty cannot be double-booked.

Affected systems: Order UI, schedule data.

Acceptance / follow-up: Schedule remains accessible during retrieval; changing timetable flavor alone does not change required books.

## D02 — approved
Reference directory organized by school, then faculty and classes taught; one school in alpha, expandable later. Official notices and recurring students communicate changes.

Affected systems: Reference UI, academic data.

Acceptance / follow-up: Same class taught by different professors resolves to their respective requirements.

## D03 — approved
Morning book delivery self-shelves in a short magical scene; no routine stock management. Generated daily demand must remain within stock.

Affected systems: Day controller, stock, order generation.

Acceptance / follow-up: No generated day can require more copies of a title than available; morning restores stock.

## D04 — approved
Deposit all carried books at counter; incorrect orders trigger student quip and block progression until corrected. No incorrect sale.

Affected systems: Counter validation.

Acceptance / follow-up: Wrong, missing or extra books prevent completion; correct order advances.

## D05 — approved
Scripted tutorial followed almost immediately by procedural orders, with authored narrative customers alongside.

Affected systems: Tutorial, customer generator.

Acceptance / follow-up: Tutorial deterministic; generated orders use valid unlocked academic requirements.

## D06 — approved
Progression expands available classes and catalogue and introduces temporary rules. Play semester-start rushes rather than entire semesters.

Affected systems: Progression, day configuration.

Acceptance / follow-up: Day configuration controls available content and active rules; semester transitions supported.

## D07 — approved
Use both notices and recurring characters to introduce rule changes.

Affected systems: Notices, dialogue.

Acceptance / follow-up: Both channels convey consistent rule information.

## D08 — approved
Distinct visual shelf identifiers and consistent visual language across reference materials and shop; reduce reliance on sandbox shelf-content overlays.

Affected systems: Shelf presentation, reference UI.

Acceptance / follow-up: Player can identify sections from physical visual cues; do not rely solely on color.

## D09 — proposed
Five copies per unique title as a starting hypothesis; prioritize diverse titles over editions or excessive volume series.

Affected systems: Catalogue, stock.

Acceptance / follow-up: Tune quantity after playtest; no fixed five-copy commitment.

## D10 — deferred
Exact order sizes, correction hint specificity, catalogue location precision, shelf taxonomy, unlock sequence and temporary rule details.

Affected systems: Design.

Acceptance / follow-up: Do not hardcode unapproved choices.

## D11 — proposed
Separate academic purchasing directory (what to sell) from shop catalogue (where to find it); official amendments may supersede printed requirements.

Affected systems: Reference data.

Acceptance / follow-up: Confirm exact amendment precedence and catalogue detail before implementation.

## Implementation sequence (recommended, not approved)
1. Inspect Unity version, scenes, scripts and existing data schema; map each decision to actual files.
2. Implement schedule/reference lookup and validate teacher requirements, prior purchases and unlocked content.
3. Enforce daily stock feasibility across authored and generated orders; preserve existing counter behavior and test correction.
4. Add scripted tutorial and configurable day/semester progression, notices and authored customer hooks.
5. Add shelf identifiers and morning delivery presentation using placeholders first.
6. Playtest full tutorial and normal day, invalid orders, returning students and semester transition. Record actual test results.

Do not add economy, wands, potion kits, extra schools or extensive narrative arcs to this milestone. Preserve four classes per semester including language, six inventory slots, end-of-day autosave and WIZVISA payment direction. Do not equate unlocked merchandise with changing student course-load rules.
