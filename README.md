# The Spell Shop | Books alpha

Open this branch in Unity 6000.0.62f1. Open Assets/Shop.unity and inspect Shopkeeper. Leave Legacy Campaign off for the new campaign. Select Spell Shop > Play in Editor. Rebuild with Spell Shop > Build Windows game before using a desktop shortcut. The build menu uses the existing project build script.

## Acceptance checks

1. Read Charlene’s first request. Check that blonde curls are visible at the counter. Close with E, use Tab for the shelf map, walk with WASD and aim at a spine. Press E to take the astronomy book and E at the counter to deliver. R returns a selected item near its shelf.
2. Open F. Browse faculty with arrows, read course details with F1–F4 and copy readings with 1–4. Q opens the working schedule. Test Fox’s supplement with the shared primary. The order must stay open. Return the wrong supplement and bring Bell’s.
3. Restart Play Mode. Charlene should return with four classes. Check the crystal for three past purchases. Deliver only the two Elvish books and one Defence book. Watch the morning delivery and serve the first regular student.
4. Check a loan note and skip the borrowed book with 1–6 on Q. Verify that checkout uses the bag independently of notes. Check stock after sales, between terms and after restarting. Test 1280×720 and 1920×1080 for text clipping.
5. Exit Play Mode. Toggle Legacy Campaign to test the original Mira and Oren campaign. Its checkpoint uses BookTerm.v1. The new mode saves after each sale, reconstructs ownership from a seed and verifies its visit history before resuming. Unfinished bags reset on exit. Restore the matching content if the signature check fails.

The sample roster uses four returning students per semester rush. Professor assignments, new dialogue and the two additional names are provisional. An alternate list has a one-in-four chance where available. Eligible loans have a one-in-five chance. The Inspector preference applies to new campaigns. The stock count represents copies behind one selectable spine. Each rush starts fully stocked. The new presentation and generated campaign still need a Unity playtest.

## Tests

Run python3 Tests/check_rush_data.py and python3 Tests/check_curriculum.py. With a C# compiler, run these commands from the repository root.

    csc /out:Rush.exe Assets\ShopData.cs Assets\Academy.cs Tests\Rush.cs
    Rush.exe
    csc /out:Orders.exe Assets\ShopData.cs Assets\Academy.cs Tests\Orders.cs
    Orders.exe

## Legacy campaign


Follow Mira Finch and Oren Greaves through five years at Briarwick Academy. Each fall and spring they bring four classes to the counter. Look for differences in their Charms assignments on the very first visit.

## Play on Windows

Open The Spell Shop desktop shortcut or D:\Unity\SpellShop\Builds\Windows\SpellShop.exe. Click to capture the mouse. Escape releases it.

1. Press E on the white letter or Q to see the current list. Read highlighted notes about loans. Press E to close.
2. Open the red semester reference on the left with E or press F anywhere. Match the student's courses, professors and periods against both pages. Use the left and right arrows to turn pages. Press 1–4 to copy a numbered section to your clipboard or press the same key again to erase it. Close with E. The crystal on the right shows past purchases used this term.
3. Turn around. Walk with WASD and run with Shift. Open Tab to check the clipboard and shelf map. Owned books stay off the list, shared texts appear once and packed books turn green. Press 1–6 on the clipboard to cross off a borrowed book or restore it. Use the department to start your search. Q, F and Tab switch directly between documents.
4. Aim at a spine and read the title and any volume number. E takes it. Select with 1–6 and press R near its shelf to return it.
5. Press E at the counter to submit. Rejected orders stay in your bag. Accepted orders save locally and open the next list. The current unfinished bag resets on exit. Press Enter after graduation to replay.

## Prototype data

Start with the [class workshop](Docs/Class-Workshop.md) to compare courses and plan changes.

[Curriculum Workshop](https://docs.google.com/spreadsheets/d/1D9VMbsNuj0O7nLOnp3-ZGTV-aSbksgSD2cWcJEEmFnc/edit) supplied the original titles. The playtest now uses 172 titles and 186 physical books. [Master Course Catalogue](https://docs.google.com/document/d/1Iq6NYLhaqbcJM8ggmCoTNLpCnO9ILl-wHrUOhc0D0sk/edit) guides the rules. Teachers, class schedules and reading lists are playtest examples. Books only. Earlier CSV files remain for reference.

Edit UTF-8 files in Assets/StreamingAssets or the built player's SpellShop_Data/StreamingAssets. Keep headers and column order. Avoid delimiters inside fields.

- Catalogue.psv uses pipes so titles can include commas. Group by bay A–O, up to 32 books each. O01-1 is series O01, volume 1.
- Courses.csv maps class IDs to departments and titles.
- Sections.csv links a teacher and class to a primary text and up to two supplements. Reuse the section ID for students with identical requirements.
- Visits.csv orders the ten terms. Names identify students. Assign four sections per visit and one to six distinct new books. For a loan, fill both borrowed and note. Use {book} to insert the title. A borrowed book is excluded for this visit only. The save stores completed visits and reconstructs ownership from this schedule. Change SaveKey in Shop.cs when replacing an active campaign.

## Development

Open the project in Unity 6000.0.62f1 and choose Spell Shop > Play in Editor. Use Spell Shop > Build Windows game to refresh the Windows player. The local build project is D:\Unity\SpellShop. Sync changed assets there before rebuilding. See [current design decisions](GAME_DESIGN.md). Run the rules tests from a Developer Command Prompt at the repository root.

    csc /out:Orders.exe Assets\ShopData.cs Assets\Academy.cs Tests\Orders.cs
    Orders.exe

The -shopPreview player flag ignores saved progress, captures screenshots, checks shelf access and exits.
