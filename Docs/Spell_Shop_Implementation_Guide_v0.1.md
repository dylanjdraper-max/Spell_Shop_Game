# THE SPELL SHOP
## Pre-Alpha Implementation & Content Architecture Guide
**Version:** 0.1 — December 30, 2026  
**Owner:** Dylan Draper, Creative Director  
**Purpose:** Authoritative handoff of approved design workshops to the Unity programming agent.  
**Scope:** Books-only playable alpha; future systems explicitly marked below.

## 0. Instructions to the programming agent

This specification consolidates the creator's latest decisions. It supersedes conflicting earlier proposals, not unrelated working systems. Before implementing, inspect the actual repository, Unity version, scenes, scripts, data files, tests and current branch. Preserve functioning behavior; make incremental changes. Do not replace the game wholesale, invent finalized content, or mark an untested feature as complete.

Use the following status distinction throughout: **APPROVED** = creator decision; **RECOMMENDED** = implementation approach, subject to existing architecture; **DEFERRED** = intentionally outside immediate scope; **OPEN** = decision still required. An approved design is not evidence of implementation. The creator's most recent explicit decisions take precedence over earlier documents. Keep an implementation checklist with file changes, tests, and blockers. Obtain approval before consequential architectural or dependency changes.

Project references:
- Repository: https://github.com/dylanjdraper-max/Spell_Shop_Game
- Curriculum Workshop: https://docs.google.com/spreadsheets/d/1D9VMbsNuj0O7nLOnp3-ZGTV-aSbksgSD2cWcJEEmFnc/edit
- Master Course Catalogue: https://docs.google.com/document/d/1Iq6NYLhaqbcJM8ggmCoTNLpCnO9ILl-wHrUOhc0D0sk/edit
- Master Project Instructions v0.0.3 (December 28, 2026); use latest decisions in this handoff where they supersede it.

## 1. Product identity and alpha boundary

**APPROVED.** The Spell Shop is a cozy first-person 3D Unity desktop game about operating an inherited magical academic supply shop. Knowledge of merchandise, professors, course requirements and physical shelf locations is gameplay. The player is a merchant, not a student or combat wizard. Prefer physical interaction, readable information and satisfying order fulfillment over abstract menus, timers or financial penalties.

- Start Campaign with authorization for first-year books only. One school initially; subsequent academic years unlock at semester boundaries through school authorization and campaign progression. Earlier authorized years remain served. Unlock advanced books on existing shelves as well as new shelving areas.
- Books are the entire active merchandise scope until their gameplay is complete and tested. Wands remain physically locked; potion kits follow wands. Other equipment, instruments, clothing, artifacts, specialized professional items and additional schools are future expansions.
- Books-only alpha should establish reliable movement, retrieval, six-slot inventory, student requirements, reference guide, order assembly and validation, working-day lifecycle, saves and data-driven content. Build Compendium, Ledger, student continuity and authorization in incremental blocks. Do not require exhaustive content or fully polished visuals for the first functional milestone.
- No traditional customer checkout: students receive academic supplies without paying the merchant directly; institutional reimbursement is background context. Do not implement a WIZVISA payment mechanic from superseded proposals. No new economy, timers, punishment for incorrect orders, inventory purchasing or combat unless approved later. Reimbursement UI/accounting details are not specified and are not a prerequisite for alpha.
- Long-term visual direction: cozy semi-realism, eclectic merchant shop, warm heritage palette, mixed publishing ecosystem, subtle magical effects. Placeholder assets are acceptable during testing.

## 2. Data-driven architecture

**APPROVED principle:** program behavior once; author content indefinitely. Keep game logic, visual assets, editable content and player save data separate. A new class/book/professor/student definition must not require C# edits or a bespoke prefab script.

**RECOMMENDED:** Maintain one authoritative Google Sheets production workbook, separate from the creative Curriculum Workshop. Export approved data to versioned local CSV or JSON, validate it and commit a known-good snapshot to GitHub. Unity reads the validated snapshot offline. Use existing importer if suitable; avoid adding a live Google API dependency to the shipped game. Drafts and shortlists never enter production automatically. Provide an editor import command and a developer reload action; use atomic validated replacement, schema version, content version and a rollback path. Do not assume this architecture already exists.

### Suggested data tables and minimum relationships

Names and fields below are proposed schema, not a demand to rebuild compatible existing structures. Use stable immutable IDs, not title text, row position or display names, as foreign keys. References may use junction tables (one relationship per row). Keep normalized production records and human-friendly worksheet views where useful.

| Table | Essential data / relationship |
|---|---|
| Subjects | Subject ID, display name, status |
| Courses | Course ID, title, subject, available academic years/semesters, enrollment constraints, status |
| CurriculumRules | Required foundations, graduation requirements, elective eligibility, prerequisites, language-path rules |
| Languages | Four pathway IDs, associated classes, eligibility and switch rules |
| Books / Merchandise | Stable item ID, name, description, author/publisher IDs, shelf/position ID, size/binding/material, cover/visual-effect/sound IDs, authorization requirement, active status |
| CourseBookEligibility | Course ID + book ID, approved relevance; optional primary/supplementary eligibility flags and weights |
| Authors / Publishers | IDs, names and worldbuilding descriptions |
| Faculty | Authored definitions or generation templates; qualifications, credentials, portrait, persistent identity |
| TeachingAssignments | Professor + course + academic period; optionally section and timetable slot |
| ReadingRequirements | Teaching assignment + book ID + primary/supplementary role, stable within academic period |
| StudentTemplates | Authored students, procedural name/portrait pools, personality and preference parameters |
| Clubs | Eligibility, interests, leadership roles, future merchandise links |
| Distinctions | Award category, eligibility, recipient limit, award timing, probabilities |
| Shelves | Classification, physical anchor, slot ordering, capacity, unlock rule, visual symbol |
| Progression | Authorization milestones, enabled academic years, enabled departments, narrative conditions |
| CampaignDays | Semester/day, scheduled days, customer count ranges, academic-year constraints, exceptions |
| Dialogue / Events | Authored dialogue, triggers, conditions and reusable event actions |
| GameSettings | Mode settings, cohort bounds, generation parameters and tunable rules |
| AssetRegistry | Stable asset key, model/material/texture/audio/effect references |

Keep generated students, professors, assignments, acquired items, grades, awards, club history, completed orders, unlocked merchandise and event flags in persistent game state/save data, not the authoring sheet. Preserve saved identities and historic records across content revisions. Generated decisions should be reproducible for testing (seeded randomness where feasible). Do not regenerate a student's entire identity on every visit or rewrite historical grades when loading new content.

### Import validation and deployment

Reject duplicate or missing IDs; unknown references; invalid years/semesters; malformed enums; invalid prerequisite cycles; invalid reading counts; impossible course or professor schedules; locked required merchandise; inaccessible shelf positions; mismatched book/asset references; and content that cannot meet stock or capacity constraints. Unassigned optional metadata can use clear development placeholders. Report validation failures by table, row, field and record ID. Preserve last known-good data on a rejected import. Include schema migrations for saves and do not silently delete retired IDs that saves reference.

**Acceptance test:** add an approved class and book to the production workbook, make a valid faculty assignment and reading requirement, assign a shelf and authorization, import, then generate a legitimate student order and Compendium entry in Unity without changing C# or creating a title-specific script.

## 3. Education and curriculum

**APPROVED:** Five academic years, Fall/Spring semesters, ten semesters, four classes each semester normally including one continuing magical language. Core subjects: Charms / Daily Magic, Defence and Counter Magic, Elemental Magic, Potions, Transfiguration. Electives begin Year 2; students may take multiple classes within one subject in a semester where eligible. Subjects branch after foundations rather than enforcing one linear course per year. Students may stop a subject after required foundations or where progression rules permit. A language pathway normally continues for five years; occasional switches are allowed under conditions still to be defined.

Fifteen candidate disciplines: Astronomy; Charms / Daily Magic; Defence and Counter Magic; Herbology; History of Magic; Potions; Transfiguration; Rune Magic / Enchanting; Astromancy / Astrology; Magical Creatures; Healing Magic; Spirit Studies; Elemental Magic; Magical Geology; Magical Languages. Four language pathways: Elvish, Dwarvish, Faerie, combined Celestial and Demonic Languages. Astronomy and Astromancy remain separate; two compulsory Astronomy foundations in Years 1 and 2 precede Astromancy. Earlier Astronomy plan included electives in Years 3 and 4 and no Year 5 course; later shortlists broaden candidate titles, so reconcile before production. Elemental Magic begins with shared foundations and branches into Earth, Air, Fire and Water.

**OPEN:** final course titles, semester/year placements, prerequisite graph, compulsory graduation requirements vs. subject foundations, exact course frequency, language switch conditions, timetable structure and faculty workload. Preserve selected creative titles in Workshop; do not promote them into live requirements before approval. Last reviewed live Subject Register showed nine of fifteen class workshops shortlisted; Magical Creatures classes were next. Its totals and some selection checkboxes disagree, so reconcile the register before import. Authors, publishers and specific course-book eligibility still require development. No finalized complete production course guide is implied.

## 4. Faculty and academic requirements

- Predominantly procedural faculty, with authored professors for significant characters. Maintain persistent identity, portrait, qualifications, credentials, teaching history and reading assignments.
- Professors may teach any discipline for which qualified, including multiple disciplines/classes. Multiple professors may teach the same class with different reading requirements. No professor may teach two classes in the same timetable slot if timetables are implemented.
- Teaching assignments may change procedurally or through authored events. Evaluate textbook changes annually; actual changes are infrequent. Requirements remain stable for all students in a professor's class during the relevant period.
- Exactly one primary textbook plus zero to two supplementary books per class. Secondary requirements vary substantially by professor and course complexity. Selection based on academic relevance, not explicit author/publisher favoritism.
- Cross-discipline relevant books are permitted. Reuse required textbooks across academic years within a subject. Later creator clarification rejects rigid book classification: a book can be relevant to any number of classes/subjects. **RECOMMENDED reconciliation:** use explicit course-book eligibility and primary/secondary roles rather than hard-coding a single book subject; preserve within-subject recurring primary reuse by default, and allow cross-disciplinary supplemental readings. Clarify any edge cases involving cross-subject primary reuse before implementing restrictive validation.
- Books may exist without active course assignments. No mandatory literary categories or reading difficulty ratings. Physical shelving classification is separate from academic relevance. Do not add editions as a routine product variant.
- Reference guide refreshes current assignments each semester, but prior student histories retain the actual courses/professors/items involved.

## 5. Students, persistent academic histories and generation

### Population and identity

- Vast majority procedural, small authored cast. The merchant eventually serves every student in each cohort. Incoming cohort sizes vary within configured bounds. Recurrence reflects actual requirements and weighted customer selection, not identity regeneration. Friendships and early departures are authored only.
- Persist name, portrait, cohort, language pathway, academic history, current courses, grades, acquired merchandise, clubs, achievements, significant authored developments, interests and career aspirations.
- Hidden stable personality variables: academic aptitude, sociability and confidence; additional variables not finalized. Favored and disliked subjects. All internal numerical traits are invisible to player. Personality is fixed; experiences, preferences expressed through choices, academic history and aspirations develop. Career aspirations emerge organically, with some authored exceptions.
- Outcomes are lightweight controlled procedural generation, not a full school simulation. Condition plausible results on stable traits, preferences and previous history. Use authored override where required. Ensure repeated generation does not randomly alter already saved outcomes.

### Academic outcomes

- Grades generated at semester conclusion. Institutional scale: **High Distinction, Distinction, Merit, Pass, Fail**. Professor strictness does not affect grades. Occasional noteworthy professor comments. Performance-related dialogue reserved for authored students.
- Failed compulsory course: retry the next academic year or abandon that discipline where permitted; failed elective: repeat only when required for desired specialization. Students generally graduate in five years; rare delayed graduation or early departure only via authored narrative. Do not silently waive true graduation requirements; define compulsory-vs-foundation distinctions before full simulation.
- Specialization develops organically through interests, performance and eligible coursework. Completing high-level study can improve chances of a relevant distinction (e.g., provisional Distinguished Gardener). Formal award names and criteria are open.
- Graduates move into a separate alumni register; future alumni may visit in authored narratives and eventually as professional merchandise customers. Professional orders deferred.

### Clubs and distinctions

- Club-specific minimum year; variable club count influenced by personality/interests; students may join, leave or change clubs between years. Leadership roles possible. Selected clubs and courses may eventually add equipment/merchandise requirements, but such items remain inactive in books-only alpha.
- Award categories: subject mastery, general academic excellence, extracurricular accomplishments, community service/leadership, competitions/tournaments. Not exceptional-discovery category by default.
- Awards at academic year ends. Multiple recipients generally allowed, with configurable exclusive awards (e.g., one valedictorian per graduating cohort). Strong grades and relevant coursework/activities influence eligibility and chance. Awards may affect future electives/interests/opportunities and may be recognized in authored dialogue. No player-facing trait manipulation system.

## 6. Campaign and Sandbox progression

| Rule | Campaign | Sandbox |
|---|---|---|
| Initial access | First-year books only; academic-year unlocks at semester boundaries | All implemented merchandise immediately available within chosen configuration |
| Semester length | Predetermined by campaign data | Fixed configurable number of playable days |
| Customer volume | Spreadsheet-defined ranges + authored exceptions | Configurable |
| School attendance | All cohort students eventually served | Same underlying coverage rules, subject to configured population |
| Authored characters | Yes, with campaign stories | Yes, without campaign storylines; procedural majority |
| End of semester | Major narrative update/correspondence, seasonal/environmental transition | Procedural semester transition; no campaign storyline |
| Ending | Narrative conclusion, then indefinite play | Indefinite |

Sandbox settings: population, customers per day, working days per semester, available academic years, available merchandise departments, order complexity. Settings must respect implemented departments and playable supply constraints; if customer capacity cannot cover the configured cohort, surface the conflict rather than silently omit students. **DEFERRED recommendation:** implement full Sandbox after stable core loop unless existing mode is already functional. No separate engine.

Campaign orders occur primarily at semester-opening rushes; ordinary intervening academic days are skipped. Each student receives their semester's required merchandise in one visit. Academic-year-specific days and mixed-year days both supported via school instructions. Noncommercial visits reserved for authored encounters. Difficulty grows through larger orders, varied merchandise, complicated academic requirements and previously acquired books, not timing penalties. Determine exact rush calendars, cohort bounds and daily volumes through data. At every Campaign semester end, provide a major narrative update; nature of magical catastrophe and major plot are not yet approved. Seasonal visual changes are planned, not required to validate semester logic.

## 7. Working-day state machine

**APPROVED sequence:**

1. **Morning / office** — Spawn in private merchant office. Morning untimed. Review official school letters, Compendium and historical student records. Daily magical restocking; visible self-shelving animation deferred. Initial implementation may replenish before opening. Office location/layout deferred to environmental design.
2. **Opening** — Merchant physically flips Closed sign to Open. This explicitly starts the day's service. Important professor visits may occur immediately after opening and initiate dialogue; ordinary authorizations delivered by letter.
3. **Service** — Audible arrival bell, one student at a time. Student hands schedule to merchant. Player can consult portable clipboard and Academic Guide. No voluntary midday closing. Serve scheduled customers; authored exceptions supported.
4. **Automatic closing** — When final scheduled customer departs, shop closes automatically. Transition to end-of-day review; avoid closing before final departure or unresolved authored events.
5. **Ledger review** — Merchant goes to office desk, opens ledger, reviews daily statistics and student histories without time limit. Exiting the ledger after the end-of-day review begins the next day automatically. Save completed state at end-of-day/transition; avoid duplicate advancement from repeated inputs. At semester boundary, resolve outcomes, progression and narrative, then start next appropriate morning.

**OPEN:** exact physical office/sign/counter placement, transition animations, delivery presentation, save timing details for mid-day interruption. Preserve state-machine invariants and define safe recovery before release. Compendium unavailable during customer-service gameplay; Academic Guide remains active during service. No economic penalties for incorrect orders.

## 8. Three books and player-facing information

| Interface | Location / phase | Purpose / data |
|---|---|---|
| Merchant's Compendium | Physical book on office desk; morning downtime | All unlocked products, individually written descriptions, artwork, physical properties and lore; full records of previously served students accessible here too, via separate register/index |
| Academic Guide | Permanent physical book on shop counter; during active order fulfillment | Current faculty/course/reading requirements. Multiple indexes by professor, subject and academic year. Professor name, portrait, subjects, credentials, all current classes with required books beneath each class. Merchandise shelving classification only, not precise location. Updated each semester; no historical guide archive required |
| Merchant's Ledger | Office desk; end-of-day | Students served and merchandise distributed, day's accomplishments, complete academic histories through current date, academic distinctions, merchant achievements and historical daily records. Exiting advances day. No direct reimbursement statistic requested |

Compendium/Guide/Ledger names and art are provisional. All populate dynamically from database and save state, not bespoke pages per item/student. The Compendium lists unlocked merchandise regardless of whether currently required or sold. No approved separate item familiarity state or completion meter; optional ideas are not requirements. Student records only for personally served students, with alumni section; automatic maintenance, no personal note editing. Include name/portrait, year/semester, courses current and past, complete acquisition history, class grades, clubs, academic accomplishments and significant narrative developments. The same history dataset powers both morning and end-of-day interfaces. No hidden traits displayed. Do not expose exact shelf locations in Guide or use Compendium as active order answer sheet. Interface should be legible, not blur-prone.

## 9. Merchandise, appearance, shelves and inspection

### Physical books

- Several predefined book sizes; sturdy bindings, hardcovers/leather/unusual magical materials; no paperbacks. Each title has individually designed cover art. All copies of same title use same cover and design, minor wear allowed. Reuse shared meshes/materials/effect components and assign asset keys in data.
- Magical visual effects common across catalogue but generally thematic and visible only while held/inspected: glowing inscriptions, particles, shifting colors, moving ornamental elements, unusual materials. No animated cover illustrations. Occasional distinctive sounds. Overall effects restrained rather than constantly distracting. Effect presets/asset registry; individual cover art and descriptions authored, not procedural template covers as final assets.
- Every title has an individually written description for the Compendium. No rigid type or reading difficulty taxonomy; books may be relevant to multiple subjects/classes. Keep title and author/publisher independent of course title. No routine edition variants.
- Inspection brings book closer in first-person, with a small contextual information panel. No opening merchandise books or reading interior pages. Spines generally readable, with occasional intentional exceptions. Visual effects can assist identification.

### Shelving

- Group by academic relevance within broader physical departments/classifications. Existing favored classifications: Applied Magic, Natural Magic, Celestial Studies, Alchemy. Full taxonomy open.
- Distinct visual symbols, not written category signs. Distinct subject environmental identities. No floating shelf-content lists that give away exact titles. Book positions remain consistent, with slight adjustments during expansions. Empty positions remain visible without title labels. Locked areas visible but physically inaccessible. Wands/potions physically closed until future department release.
- Earlier design: five copies per title per shelf, morning self-restock, no inventory procurement. Demand must fit stock. Treat five as configurable default pending balance; do not spawn impossible customer sequences or restock mid-day without approval. Returns can go to original position or designated returns station; define stock accounting so a returned item cannot duplicate. Exact shelf dimensions, anchor positions and returns-station behavior open.

## 10. Customer service, inventory and orders

### Student arrival and interaction

- Student physically hands merchant their academic schedule. Portable clipboard remains available while working. Schedule identifies current classes/professors; student communicates prior ownership where necessary. Reference Guide reveals professor-specific requirements. Do not transform all orders into a simple highlighted shopping list.
- Student idle animations and nearby browsing; returns to counter as merchant approaches, expecting attention. Start with stationary/idle placeholder if pathing is not yet implemented; full browsing requires separate navigation tests. Arrival bell. Dialogue skippable, including routine and narrative under latest selection. Correct order acknowledged with brief gratitude; prior positive audiovisual feedback direction may be achieved subtly but no extra mandatory magical success effect selected.

### Required-item calculation

1. Resolve student's valid course enrollment and corresponding teaching assignments for current period.
2. Collect each assignment's one primary + zero-to-two supplementary book IDs.
3. Deduplicate IDs across all classes. Remove books already acquired by that student. Do not request extra copies of same title.
4. Ensure every required book is authorized, physically available for the day's remaining demand, and represented in the current reference guide. If constraints cannot be satisfied, report/repair schedule generation before serving; do not silently omit a genuine requirement.
5. Store the expected order once for this encounter; compare against actual assembled counter contents. Student receives all newly required items in one completed visit. Handle zero-new-book cases consistently with coverage requirement (open decision: automatic record vs. brief visit), not an invented compulsory order.

### Inventory and assembly

- Permanently six inventory slots, one book occupies one slot regardless of size; cannot carry two copies of same title simultaneously. Full inventory blocks retrieval. No capacity upgrade.
- Counter receives partial deposits across multiple trips. Books visibly accumulate as physical objects. Do not constrain orders to six items; four classes may require up to twelve unique new books. Preserve inventory and counter bookkeeping; avoid duplicates/loss across transfers.
- Merchant manually submits assembled order. Verify only at submission, not on individual deposits. Exact required IDs and quantities must match; missing, excess or incorrect books block completion. Student indicates discrepancy without specifying the incorrect title. No penalty, and order may be retried.
- Retrieve unwanted counter books individually; return to original shelf or returns station. Preserve stock counts and unique physical instance ownership. Successful completion atomically records acquisition, removes distributed items from stock/counter, marks student served, and progresses queue once. A successful order cannot be counted twice.
- Keep order requirements distinct from available shelves, inventory contents, counter staging and owned-book history. Maintain clear player feedback for full inventory, return, deposit and invalid submission. Controls and UI exact bindings open except physical shop sign interaction and debug access below.

## 11. Developer console and testing tools

**APPROVED:** Creator accepted recommended options. Hidden Developer Console accessible by F12 and hidden main-menu option, development builds only. Support isolated test saves and deliberate current-save debug with explicit warnings. Reload spreadsheet-derived content without restart where safe. Include automated simulations, not only manual tools.

| Panel | Initial capability target |
|---|---|
| Campaign | Jump year/semester/day; set authorization; trigger known narrative events |
| Students | Generate/summon student; inspect hidden traits, courses, grades, club/award and acquisition histories |
| Merchandise | Unlock item; spawn book; restock; inspect metadata, shelf/asset references |
| Shop | Force open/close, skip customer, generate test orders, toggle movement/collision restrictions |
| Diagnostics | Show import validation, event/error logs, save inspection, content version, safe reload |
| Simulation | Run deterministic seeded student/schedule/order/progression scenarios; summarize violations |

**RECOMMENDED safeguards:** gate both UI and actions behind development-build checks, prevent release access, warn before mutating normal saves, tag synthetic events, provide reset, route debug through shared domain services, use separate test profiles, disallow unsafe reload during transaction or stage reload for next safe boundary. Debug shortcuts may bypass normal gameplay but must preserve/report invariants. Start with read-only diagnostics and isolated test controls before destructive options. No claim that mockup is already implemented.

## 12. Implementation blocks and acceptance gates

Prioritize reusable data architecture and a vertical slice; avoid one giant rewrite. Inspect what is already implemented, then map each requirement to existing code and status. These blocks are implementation recommendations rather than a mandate to ship all features at once.

| Block | Deliverable | Gate |
|---|---|---|
| A — Baseline & data contract | Clean pre-alpha baseline; existing code audit; versioned data schema/importer; safe saves; initial debug diagnostics | Existing gameplay still works; valid data loads; invalid import rejected; add new book via data only |
| B — Books-only vertical slice | First-year sample content, shelf anchors, 6-slot inventory, portable schedule, current Guide, counter staging, manual verification | Complete valid and invalid orders including >6 titles; no duplication; prior-owned book excluded |
| C — Daily lifecycle | Office placeholder, morning/sign, arrivals, automatic closure, Ledger, next-day save/reload, daily restock | Complete consecutive days; no skipped or double transitions; ledger accurate; no forced timer |
| D — Curriculum & persistent students | Faculty/course assignments, eligibility, cohort generation, persistent history, grades/clubs/distinctions and return encounters | Seeded multi-semester simulation satisfies enrollment, coverage, ownership and award rules |
| E — Authorization & interfaces | First-year start; semester unlocks; Compendium, archived student/alumni records, narrative hooks, Guide refresh | Locked items not orderable; unlocked items automatically appear; histories survive changes |
| F — Visual polish | Unique covers, shared book meshes, inspection effects, symbols, readable UI, office/shop design, browsing and self-shelving | Distinct books remain identifiable; no regressions or performance failures; effects only on inspect/hold |
| G — Mode expansion | Configurable Sandbox, post-campaign indefinite play | Same services and data; valid settings; no campaign story in Sandbox |
| H — Future merchandise | Wands then potion kits; other departments afterward | Explicit approval and stable books-only game before activation |

### Test scenarios (minimum)

- Fresh Campaign save: only first-year authorized books available; later-year and wand areas visible but closed; Compendium excludes locked products.
- Two professors teach same course with different books; all students in same assignment get consistent requirements; valid cross-disciplinary reading and same-subject reuse.
- Four classes with overlapping requirements and previously owned books; exact unique new-item set; six-slot carry and multi-trip staging; wrong/extra/missing books blocked without penalty; correction and successful commit once.
- Inventory full and duplicate retrieval; return to shelf/station; stable stock through all transitions; multiple students needing same title within daily availability.
- Student queue: arrival, waiting, approach, submission, departure; final departure auto-closes; office review; exit Ledger once advances once; save/reload at day boundary.
- Semester rollover: grades from allowed scale, valid retakes/abandonment, annual awards only, stable student history; Guide current requirements, historic records unchanged. No unapproved graduation shortcuts.
- Mixed and grouped academic-year shopping days; all eligible cohort students accounted for; no oversubscribed stock; authored visits do not break order loop.
- Compendium entry generated for a new unlocked row; full prior student record morning-only via Compendium; Ledger and Guide access appropriate to phase. UI legibility at target resolutions.
- Debug test-save isolation, deterministic simulation and error diagnostics; release build has no debug mutation access; invalid reload keeps last valid state.
- If Sandbox implemented: configured capacities satisfy population/semester duration, immediate implemented catalogue access within settings, no campaign storyline, indefinite progression.

## 13. Decisions explicitly left open or deferred

- Final curriculum year/semester placements, prerequisites, graduation requirements, language switch conditions, exact student/professor procedural pools and academic grade probability weights.
- Exact club catalogue, distinctions and eligibility formulas, career paths, cohort sizes, days/customer counts, faculty staffing, timetable details, zero-new-book visit handling, exact narrative events and school catastrophe premise.
- Complete book metadata, authors/publishers, unique cover assets, shelf symbols/positions, exact visual effect presets, office layout, returns station flow, interface artwork, precise controls and transitions.
- Whether separate familiarity/discovery statistics belong in Compendium (not approved). Exact historical register naming and navigation. Save migration/recovery design.
- Visible restocking, student pathfinding/browsing, seasonal environment changes and polished assets may follow functional graybox. Full Sandbox can follow core alpha. Wand assessment and future departments remain locked; earlier wand compatibility threshold of 80% is retained for later design, not part of books-only implementation.

## 14. Required handoff response from programming agent

Return: (1) current repository/build audit with explicit observed vs. unverified statuses; (2) proposed minimal changes mapped to blocks; (3) files modified and data schema compatibility; (4) test results and reproduction steps, including what could not be executed; (5) open creator decisions or technical blockers; (6) next small playable milestone. Do not assert Unity launched or tests passed without evidence. Do not write speculative content over existing approved data. This document is a design handoff, not verification that any feature is currently implemented.
