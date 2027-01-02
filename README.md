# The Spell Shop 0.0.6 | A day at the shop

Use **Playtest-0.0.6** for Campaign and Development or **Campaign-0.0.6** for Campaign alone. Each folder has its own saves. Use Continue for an existing order or morning. New Campaign replaces progress in that folder after confirmation.

Start beside the bed. Read the letter, calendar or student register upstairs, explore both floors or go directly to the entrance. **E** on the sign opens the shop. Nothing starts the day on a timer. After three visits, use the bed upstairs to review the day, then press Enter to sleep. Shelves refill to five per unlocked volume overnight. The latest earned pennant appears automatically.

**B** opens the Merchant's Compendium during preparation, service and closing. The teal desk book works too. Use **A/D** for volumes, **W/S** for subjects and **L** for past visits when available. **B** or **E** returns to your previous task. Each entry shows the cover, subject, related courses, past distributions and collection progress. **F** remains the working course and professor reference.

### January 1 handoff

These rules supersede the morning-only Compendium in the implementation guide, earlier stock alerts and player pennant selection. Older release notes below are historical. Campaign uses fixed geography. F1, F2, F12 and manual pennant selection require Development. The central spiral, two sales floors, office, fixed pillars, entrance bell, recoverable mistakes and untimed service remain in place.

The current campaign uses authored enrollments for nine returning students over six terms. Orders derive from assigned sections, prior purchases and loans. Loading rejects excess daily demand and required books locked in the visit's academic year. Future procedural enrollment should pass these same checks. No class counts, catalogue entries or teacher assignments changed.

### Planned work

- Record keepsakes by stable event ID with student, visit, origin and a fixed display location. Restore each once from campaign history. Use the same record for inspection and a Compendium entry. Dylan still needs to choose the first gift, acquisition trigger and location. Charlene remains the tutorial customer.
- Give future letters a delivery day and archive entry. Keep reading optional. Plan window views and recreational props around clear paths to the spiral and desk. Personal object inspection and a research journal still need content.
- Extend the Compendium with entries for future merchandise categories as they open. Leave temporary book restrictions, difficulty and class-count changes, and longer character stories for a later design review.

### Development controls

Open Builds/Playtest-0.0.6/SpellShop.exe and choose **3 Development**. Press **F2** in the world to edit. The campaign stays separate. F2 returns to a playable session with the changes in place. Esc closes tools or cancels a drag. Return to mode selection via the pause menu.

### What's on the shelves

The 64 creator-approved additions in the [Book Workshop](https://docs.google.com/spreadsheets/d/1D9VMbsNuj0O7nLOnp3-ZGTV-aSbksgSD2cWcJEEmFnc/edit) bring the collection to 250 title families, 264 individually illustrated volumes and 1,320 physical copies. All are available in Development. Campaign unlocks the new browsing titles with each subject. Required reading, existing IDs and student orders remain unchanged. The Windows build copies the binding pack alongside the player data to override the older embedded pack.

### Fixed and editable fixtures

The four round pillar shelves, structural walls, columns and original stairs stay put. Move regular stocked cases, display tables, entrance doors, service counter, clock, tapestry panels, pennants, lights and rugs independently. Aim at the counter front or worktop. The customer, sheet, counter books, checkout zone and teleport point follow the counter. Keep its approach clear. Older named designs load with the new fixtures in their original locations and the pillars fixed. Use Tab > Layouts to open Workshop.

### Edit a room

1. Aim at a shelf or furnishing. Left click selects it. Hold and drag across the floor. The gold box frames the selection. Press Y before dragging to raise it. Press Y again to release the axis.
2. Use R or Shift+R to rotate, X/Y/Z to constrain, + or - to resize, and G to change snapping. The grid uses quarter-unit steps. Hold Shift for fine movement. The mouse wheel moves a selection in perspective and zooms from above.
3. Tab or right click opens the design desk. Object provides position, rotation, scale, finish, locking and reset controls. Click the finish name to cycle. For subject fixtures, cycle the destination bay then swap to move both shelves with their books. Check the routes after changing shelf sizes.
4. Choose Catalogue and search for a piece. It appears at the center ray on the current floor. Ctrl+D duplicates and Delete removes an addition. The 40 required groups are protected. Duplicating a fixture creates a decorative counterpart. The stock, registration and gameplay actions stay with the original.
5. Ctrl+Z undoes, Ctrl+Y redoes. History holds 48 changes in memory. F2 playtests. Re-enter the editor with F2 to keep working.

### Views

V cycles walking, free flight, overhead perspective and orthographic plan. WASD moves or pans. Q and E lower and raise the flying camera. Shift speeds movement. Use 1, 2 or 3 for floor isolation and I to toggle it. Tab opens the same controls under Camera.

### Layouts and recovery

Ctrl+S saves the current named design, initially Workshop. Use Tab > Layouts to save under another name, load, restore the original, check routes or set a default. JSON files live under Layouts next to the player. Saving a matching name replaces the draft and retains the last copy as .bak. Share a named JSON file to hand off a design. No campaign or inventory data is included. The default is a separate _Default.json snapshot loaded on the next Campaign or Development start. To revert, restore the original and set it as default again. If necessary, move _Default.json out of Layouts while the game is closed.

Validation samples starting points, the three floor routes, landings, desk items, bed, sign and all 1,320 book spines. It cannot guarantee every object is collision-free. Inspect stairs, door clearances and sightlines before accepting a layout. Keep stock on the two sales floors. The directory follows subject locations. Custom additions do not redraw the underlying building plan. The original structure, roof and floor openings are fixed. Added stairs require open space above. Extra merchandise displays are scenery, and light fixtures use the current graybox rendering.

F1 scenarios include a copy of the layout. Loading a scenario replaces the session design. Save your work separately before changing modes. The 0.0.3 instructions below describe the original implementation. The new build keeps the same campaign format.

# The Spell Shop 0.0.3 | Books pre-alpha

Launch the Windows player in `Builds/Playtest-0.0.3`. The 0.0.2 playtest remains separate. The three menu choices support mouse clicks and number keys. Escape closes a document first, then opens Pause. Return to mode selection from Pause. Starting over requires confirmation when a campaign exists. F9 then Enter resets the campaign.

## Campaign

The morning begins beside the bed. Aim at a desk item and use E. From left to right, the volumes and letter open the Compendium, correspondence, student register and calendar. Use L for completed visits from the register. Each completed term earns a pennant. P cycles the calendar's display selection. The pennant hangs opposite the desk.

Follow the spiral down to the gallery. The side stairs lead to the sales floor. The red sign hangs on the double doors below the clock. E opens the shop. Walk to the other end for the counter. H displays controls and optional practice. Three students per day, nine returning students, six terms. The evening starts after the third checkout. Return to the quarters and use the bed. Enter confirms sleep on the report, E or Escape returns to the evening.

## Development

F1 opens five tabs while walking outside practice. All 200 volumes are available initially. Campaign writes are disabled. Escape returns from a panel or pauses play.

- Students selects a term and visitor. Random draws from that term. Authored difficulty preserves the original academic rules. A count of 1 to 12 generates a direct test requisition, trimming readings or adding available titles. Use Q for the exact list after taking the sheet. The answer key shows locked requirements.
- Shop toggles subject access, clears hands and counter, refills stock, or advances to the next phase. Advancing through service simulates the remaining visits.
- Travel moves between three levels and the front door. Flight bypasses collision. Space rises, Ctrl descends, Shift accelerates. Inspection shows instance IDs and coordinates.
- Objects adjusts 21 groups, including shelves, bedroom furniture and entrance fixtures. Aim at a group with inspection on or cycle the selector. Translation uses 0.2 units, rotation 15 degrees and scaling 0.1 per click. Reset restores the selected group. Edits are experimental and can block routes. The printed floor map represents the original layout.
- Scenarios stores five manual snapshots in the player's Scenarios directory. They include the active order, inventory, layout, location and locks. Historical visits are reconstructed from the authored roster. Use one build per set of snapshots.

## Verification

Run Tools/Check.ps1 and Tools/BuildPlayer.ps1 -Development from this project. The build reuses the verified Unity Mono player for script-only updates. Pick an unused output directory for subsequent builds. Use -shopPreview -logFile preview.log and run Tools/VerifyPreview.ps1 on that log. Preview exercises physical routes, stock, checkout, sleep and developer scenarios without writing a campaign.

## Earlier build notes

# The Spell Shop 0.0.2 | Books playtest

Use `Builds/Playtest-0.0.2/SpellShop.exe` locally. The desktop shortcut still points to a different build. Baseline 50cd501 is preserved. Source targets Unity 6000.0.62f1 and Assets/Shop.unity. No package, scene or baked artwork changes.

## First day

1. At the office desk use E on the teal Compendium or the letter. A/D flips pages and E closes. E on the red sign starts service. Turn right toward the counter. H then Enter starts optional practice. T returns from practice.
2. Take the sheet with E. Q reopens it. F opens the Academic Guide. S/P sorts by subject/professor. A/D turns pages. 1-6 copies sections to Tab. L checks ownership. Mark temporary loans yourself.
3. Take up to six different volumes with E. At the counter E deposits the entire load. C opens the stack. A/D selects a book, R retrieves it. Press 1, scroll and R near the original shelf to return it. Enter near the counter submits. Wrong orders stay editable.
4. After three visits, use the red ledger left of the counter. L opens records, A/D browses visits, L returns. Closing the report with Enter, Escape or E advances one morning. The final totals screen retains the original replay control.
5. F12 toggles read-only diagnostics in the development player. F9 then Enter resets this profile.

## Implementation checklist against the December 30 handoff

- A, partial. ShopValidation and Sections.csv now validate six playable terms. The same four offline table headers remain. Year 1 uses the existing history assignments. Availability starts with the earliest offering year. Unassigned books stay sealed. Progress and ShopSave use Saves/Books-v2.txt with backup, separate from 0.0.1. No automatic v1 conversion. Drafts include the counter. Keep roster and content stable because the campaign reconstructs past visits using the current tables.
- B, playable. ShopData, Shop, Practice and Library handle the six-book limit, separate twelve-volume counter, duplicate blocking, corrections, guide and clipboard. Each numbered volume has its own ID. Existing authored assignments remain intact.
- C, playable. WorkingDay and Shop add the desk, physical opening sign, bell, automatic closure, ledger and next morning. The office is a placeholder alcove. Arrivals and departures are instantaneous.
- D/E, partial. Nine authored students return through six terms over eighteen days. The register shows each served visit with courses, teachers and distributions. Year 2 opens on day 7 and Year 3 on day 13. The Compendium shows authorized volumes, cover, department and stock. No procedural cohorts, mixed years, grades, clubs, alumni, narrative events, independent historical snapshots or Years 4-5 yet.
- F/G/H. Temporary shelf seals and closed department doors. Final art, lore, browsing, Sandbox and expanded merchandise remain pending. Practice is isolated and retains full shelf access.
- Next milestone. Add stable student IDs and immutable academic records before introducing a second incoming cohort. Define cohort sizes and graduation rules before implementing outcomes. Production import, safe reload, full developer console and save migrations remain open.

## Repeatable checks

Run `./Tools/Check.ps1` for Orders and Integrity. Includes a temporary data-only seven-volume assignment, recovery, all visits and stock checks. The test volume stays outside production. For a fresh player run `./Tools/BuildPlayer.ps1 -Development -Output Builds/AnotherPlaytest`. Omit -Development to exclude F12. Use a new output folder. Run the resulting player from that folder with `-shopPreview -logFile preview.log`, then `./Tools/VerifyPreview.ps1 -Log Builds/AnotherPlaytest/preview.log` from the source root. Preview uses fixed movement steps for repeatability and temporarily exposes all spines to test physical access. It skips live saves. Hidden preview images can be black. Check UI and sound interactively. A full Editor export and continuous manual playthrough remain unverified.

---

# Archived 0.0.1 instructions

The remainder documents the earlier build only.

# The Spell Shop
**0.0.1 pre-alpha | Books | 30 December 2026**

This is the development baseline for The Spell Shop. Launch Windows/SpellShop.exe from the extracted release. The original desktop shortcut still opens the earlier D drive copy.

[Game](#game) · [Rules](#rules) · [Content](#content) · [Assets](#assets) · [Development](#development) · [Open questions](#open-questions) · [Change log](#change-log)

## Game

Run an inherited magical bookshop. A student arrives with a timetable. Work out what their particular teachers require, check what the student already has, and fetch the right volumes from two floors of shelves. The interesting part is spotting the small differences between familiar orders.

The campaign follows nine Briarwick students from Year 2 fall through Year 3 spring. Four semesters give 36 visits over 12 days. The school is planned for five years. This build plays two. Finish the book loop before adding wand fitting or potion kits.

## Rules

1. Take the class list at the counter with E or left-click. Q reopens it. L opens purchase history. Each student takes four classes, including a language.
2. Open the catalogue with F. Match teacher, class and period. S and P sort by subject or professor. A/D turns pages. Keys 1–6 copy or erase a section. Each section assigns one primary text and up to two supplements.
3. Tab opens the clipboard and map. Shared requirements count once. Previous purchases and family copies stay off the shopping list. Cross off temporary loans manually with 1–6. A loan lasts one visit. Mira’s family copy of *The Greenhouse Handbook* remains hers.
4. Walk with WASD, run with Shift, jump with Space. E takes a book. Hold V to inspect it. Choose books with 1 or items with 2, then scroll to select. Carry seven books and ten items including the list. R returns the selected book near its shelf.
5. Use E at the counter. Wrong quantities, duplicates, missing or incorrect titles, owned books and borrowed copies block checkout. Correct the stack and try again. Successful checkout clears the clipboard and adds purchased books to the student’s history.
6. After three students the ledger flags volumes with two or fewer copies left. Enter opens the next day with five copies of each volume. At the final report Enter replays the campaign.

Charlene’s three practice orders teach a single title, teacher-specific texts and volume selection, then prior ownership and a school loan. H opens help and Enter starts practice. N skips a lesson. T restores the campaign. F9 and Enter reset the game. Escape cancels reset or releases the mouse.

## Content

Edit the four tables below. Their rows are the full playable catalogue, cast, orders and supply notes. Keep IDs and visit order stable because saved progress reconstructs ownership from them.

| Source | What it controls |
| --- | --- |
| [Catalogue.psv](Assets/StreamingAssets/Catalogue.psv) | 186 titles in 15 departments, 200 volumes, 1,000 physical books. The pipe delimiter allows commas in titles. |
| [Courses.csv](Assets/StreamingAssets/Courses.csv) | 73 courses and department assignments. |
| [Sections.csv](Assets/StreamingAssets/Sections.csv) | 77 teaching sections, 20 teachers, reading lists and applicable years. Vale and Dusk can assign different books for the same class. |
| [Visits.csv](Assets/StreamingAssets/Visits.csv) | 18 Year 1 history rows, then 36 playable visits. Keep the same nine students in order each term. |

Returning students are Mira Finch, Oren Greaves, Sylvie Moss, Kit Hollow, Nell Brook, Pip Alder, Ivo Vale, Ada Wren and Bram West. Charlene has a separate practice draft. For a loan, fill both borrowed and note. Use `{book}` in the note to insert the title. A permanent family copy uses `Gift|volume ID|provenance` in the note with borrowed empty.

[ShopData.cs](Assets/ShopData.cs) resolves orders, history, stock and checkout text. [Practice.cs](Assets/Practice.cs) handles practice and guidance. [Shop.cs](Assets/Shop.cs) handles interaction, interface and progress. [ShopValidation.cs](Assets/ShopValidation.cs) checks the four tables and roster before serving students.

## Assets

[Shop.unity](Assets/Shop.unity) is the entry scene. [Room.cs](Assets/Room.cs) and [Library.cs](Assets/Library.cs) build the counter hall, gallery and shelves. A–G and O are downstairs. H–N are upstairs. All departments are accessible. Keep every spine reachable.

[Resources](Assets/Resources) contains Bindings.bytes, BookCloth.shader and ShopSurface.shader. Keep Unity metadata paired with each asset. [Bindings.cs](Tools/Bindings.cs) regenerates the illustrations from the catalogue. Run it only for intentional art changes on a working branch. It replaces the binding pack and writes a sample sheet under Builds.

Art direction from the visual workshop is cozy semi-realism, an eclectic shop, varied publishers, subtle magic and warm heritage colors. The [creative register](https://docs.google.com/document/d/1jt5o16aTzW8Ja6p2gU6cGx_ekBEbE4m1YlIwMphoQuw/edit) favors recurring vignettes and grounded humor. Final dialogue and dedicated soundtrack files are [MISSING].

## Development

### Start here

Work in the Source folder or the local SpellShop-Master checkout. Use Unity 6000.0.62f1. The Git tag v0.0.1-prealpha identifies the release. Start new work on a branch from this tag. Preserve the tested Windows folder as a reference.

- Run `./Tools/Check.ps1` from the project root on Windows. It builds the standalone C# tests using the .NET Framework compiler. Tests cover all visits, the tutorial, stock, teacher schedules, bindings, save recovery and nine invalid data cases.
- For a full build, open Assets/Shop.unity and use **Spell Shop > Build Windows game**. Output goes to Builds/Windows. Use this route for asset, shader, scene, package or player setting changes.
- For script and table changes only, run `./Tools/BuildPlayer.ps1 -Template ../Windows` from the extracted Source folder. In the local checkout the default template is Builds/VerifiedPlayer. Set -Editor to the Unity Editor directory if installed elsewhere. Use a fresh relative -Output path. This compiles the managed scripts against the existing Windows Mono player libraries. It does not rebake Unity assets.
- Run the newly built SpellShop.exe with `-shopPreview -logFile preview.log` in its own writable folder. After it exits, run `./Tools/VerifyPreview.ps1 -Log <path-to-log>` from Source. The preview writes diagnostic screenshots, exercises a temporary save and ignores live progress.

### Saves and compatibility

[Progress.cs](Assets/Progress.cs) connects gameplay to [ShopSave.cs](Assets/ShopSave.cs). On Windows, extract the entire game to a writable folder. Keep the Saves directory beside SpellShop.exe. The first launch without a save reads prior BookTerm.v3 preferences when available. Subsequent saves use Saves/Books-v1.txt and an adjacent .bak file. The original preferences remain untouched. The editor uses its own persistent data directory.

Keep the whole Saves folder when changing builds. Close the game before copying it. Run one player per folder at a time. If the main file is missing or fails structural validation, the game tries the backup. If both files fail validation, the game protects them from writes. A structurally valid file with an invalid individual draft can still lose that draft. Use the same student order and identifiers for compatible releases.

### Verification boundary

The release uses the tested Unity Windows player with a freshly compiled Assembly-CSharp.dll and all four checked tables. Unity Editor previously crashed during startup. The Windows player was tested independently. A fresh full Editor export and a manual start-to-finish playthrough remain unverified. The original D drive player and remote branches are unchanged.

## Open questions

| Decision | Working rule |
| --- | --- |
| Should the shop switch to the [185-volume pathway proposal](https://docs.google.com/spreadsheets/d/1q1TrjoJxaFCodcAQzHokfKUv8u_NhLBMGMDBb-UqC-o/edit)? | Keep the tested 200. The proposal assigns 128 by default and reserves 57 for teacher choices. A title mapping and migration are [MISSING]. |
| Which courses enter the next campaign? | Preserve authored visits. Treat the [school plan](https://docs.google.com/spreadsheets/d/1XVHeRu996DBU7cZ_1N43x7aklUU_5Id9Rdg__mCfyr0/edit), [workshop](https://docs.google.com/spreadsheets/d/1D9VMbsNuj0O7nLOnp3-ZGTV-aSbksgSD2cWcJEEmFnc/edit) and [course shortlist](https://docs.google.com/document/d/1Iq6NYLhaqbcJM8ggmCoTNLpCnO9ILl-wHrUOhc0D0sk/edit) as planning sources. |
| When should generated rushes, new notices and temporary rules enter play? | Test them separately with stable histories, teacher schedules and stock limits. The [walk-and-design notes](https://github.com/dylanjdraper-max/Spell_Shop_Game/blob/d6d06abccad4aafa8ef2c125958749eb15da41f3/Docs/Design/2026-12-29-walk-and-design.md) describe future work. |
| Should merchant notes persist between customers? | Keep the current per-visit clipboard until decided. |

## Change log

**0.0.1 pre-alpha, 30 December 2026** · Separated file storage, save coordination and table validation from interaction code. Added portable saves with backup recovery. Added negative data tests, binding checks, save replay and player log verification. Preserved the four gameplay tables, scene and artwork from 5aa32c2. The packaged player passed 12 preview checks and reopened a practice save. All 37 disk checkpoints restored.

**30 December 2026** · Matched the Unity project to the 4:10 p.m. session using Player-prev.log, ShopUpdate.log and PreviewUpdate.log. Preserved the tested scripts, scene, settings, illustrations, order tests and generator. Consolidated the original README and GAME_DESIGN into this guide. Older workshop documents remain in the source archive.

Checked ShopData.Rows usage and excluded Books.csv, Curriculum.csv, Schools.csv, Students.csv and Wands.csv with their metadata. Removed the accidental local RushSource974 folder by owner request. Its generated campaign and preview changes are outside this baseline. The original working files, desktop player and remote branches remain unchanged.

The rules suite completed 36 visits, 161 sales and 68 distinct volumes sold. The copied player loaded 200 bindings, passed three Charlene checks, restored the campaign, reported 1,000 accessible spines and restocked from 987 to 1,000. Runtime and editor scripts compiled separately. The full editor build still needs confirmation.
