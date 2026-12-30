# The Spell Shop

The player runs an inherited magical bookstore. They learn the shelves, get to know returning students and spot small differences between reading lists. Keep the counter cozy, the text legible and the work intellectually engaging. Finish the books loop before starting wand fitting or potion kits.

## Original campaign (Legacy Campaign in the Inspector)

[Play instructions](README.md) describe the current Unity scene. Mira Finch and Oren Greaves visit Briarwick Academy twice a year for five years. The prototype loads Catalogue.psv, Courses.csv, Sections.csv and Visits.csv from Assets/StreamingAssets. Its 57 courses and 186 orderable volumes remain the playable baseline. It uses a separate packing clipboard, restores shelves after each sale and records completed visits under BookTerm.v1. See the [original playtest design](Docs/Design/playtest-2026-12-29.md).

## Approved books alpha

The [December 29 handoff](Docs/Design/2026-12-29-walk-and-design.md) and [decision register](Docs/Design/2026-12-29-decisions.json) preserve the original workshop statuses. The December 30 assignment confirms five copies per active volume for this alpha and specifies the following tutorial. The new default reads the [books alpha tables](Assets/StreamingAssets/BooksAlpha) and uses a separate SchoolRush.v1 save. The original files and BookTerm.v1 remain available in legacy mode. See [verification steps](README.md) before treating this implementation as playtested.

### Charlene Witch

Give Charlene recognizable blonde curls visible at the counter. Keep instructions short, contextual and available to reread. Use three visits.

1. Charlene names one book. Teach inspection, retrieval and counter delivery without requiring a lookup.
2. Introduce the Charms reference. Bell and Fox share *Small Spells, Steady Hands*. Bell adds *A Hundred Ways to Save an Afternoon*. Fox adds *Spellcasting Without a Fuss*. Stock both alternatives. Let the player identify the assigned professor without an objective marker.
3. Present four classes with teachers and reading requirements. Carry a purchase forward so Charlene already owns at least one required book. Include a shared text if it helps the lesson. Start ordinary generated orders immediately afterward, with recurring authored customers mixed in.

### A school rush

- Start with one school. Play semester-start rushes. Expand available classes and books through progression. Introduce temporary rules through consistent notices and returning customers.
- Each morning, show a short magical delivery that restores five copies per volume. Check total scheduled demand including authored visits against available stock. No routine procurement.
- The student's physical schedule doubles as the working list throughout retrieval. Include personal notes and loan information. Organize the academic reference by school, faculty and classes. Show course descriptions and section readings. Timetable details add flavor. Never double-book faculty.
- Keep first-person movement, keyboard interaction, six inventory slots and physical book handling. Use distinctive marks shared by the shelves and reference, alongside legible labels and color. Avoid revealing entire shelf contents.
- Deposit all carried books at the counter. Check the actual submission independently of markings. A missing, extra, incorrect, owned or borrowed book blocks checkout. Give a supportive student response and allow correction without penalty. Record only completed purchases. Use WIZVISA and save at day end.

### Academic rules

Use ten semesters with four classes apiece. Continue one language pathway for ten distinct classes. Require two classes each in Astronomy, Charms, Defence, Elemental Magic, Potions and Transfiguration. The other 18 are electives beginning in Year 2. Respect term windows and completed prerequisites. A3 and A4 are independent after A2. Astromancy requires A2 and therefore A1.

Allow simultaneous classes in a subject after foundational study. Avoid repeat enrollments. Initially give eligible courses in previously chosen elective subjects four times the usual weight, adjustable in the Inspector. Compulsory study alone grants no bonus.

Each professor assigns one primary and up to two supplements per section and term. Share the same list across students in that section. Count a shared volume once, subtract permanent purchases and exclude temporary loans for their visit only. Keep individual volumes distinct. Omit edition mechanics.

### Integration boundaries

Protect BookTerm.v1. Its visit index reconstructs ownership from the original visits and assignments. Keep the legacy campaign available until migration or a separate save format has been tested. Generated students need persistent identities and histories. Keep approved content separate from proposed titles, faculty assignments and unlock details. Magical Art remains under review.
