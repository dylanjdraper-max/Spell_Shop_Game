# Books alpha data | December 30, 2026

This directory contains the curriculum source. Update the matching three files in Assets/StreamingAssets/BooksAlpha together with these tables. Tests/check_rush_data.py checks parity. The runtime adds editable sample faculty, tutorial visits and a roster. Do not copy these files over the four playtest tables. The existing loader expects four sections per visit, a fixed bay code and an ordered visit history. It cannot parse this schema.

## Sources and precedence

Use the December 30 programming assignment for editorial decisions and tutorial rules. Use the [School Curriculum](https://docs.google.com/spreadsheets/d/1XVHeRu996DBU7cZ_1N43x7aklUU_5Id9Rdg__mCfyr0/edit) Courses tab for eligibility and descriptions, and Books for the inventory pool. Use [Student Pathways and Reading Lists](https://docs.google.com/spreadsheets/d/1q1TrjoJxaFCodcAQzHokfKUv8u_NhLBMGMDBb-UqC-o/edit) for section choices and the Volume index. Its Method tab describes the original simulation. The [Curriculum Workshop](https://docs.google.com/spreadsheets/d/1D9VMbsNuj0O7nLOnp3-ZGTV-aSbksgSD2cWcJEEmFnc/edit) and [Master Course Catalogue](https://docs.google.com/document/d/1Iq6NYLhaqbcJM8ggmCoTNLpCnO9ILl-wHrUOhc0D0sk/edit) contain broader candidate lists. Reserve course concepts remain in the school workbook. None of these sheets sync automatically.

## Editing

UTF-8, one record per line, pipe-separated with a header. Keep pipes and line breaks out of fields. Preserve assigned IDs across edits and sorting.

- Courses.psv has 12 compulsory courses, 68 electives and 40 language classes. Terms 1 through 10 alternate fall and spring. A blank prerequisite means none. Course IDs belong to this curriculum. For example EL2 now means the second semester, while the playtest used it for Year 2.
- Volumes.psv expands 236 source families into 250 volumes and adds 16 proposals. The six proposed renames retain their source IDs and original titles. All 186 existing Unity volume IDs are preserved. S and P identifiers are new permanent keys for this snapshot. Derive shelf location separately. Collection determines availability. Origin records provenance independently of approval.
- ReadingLists.psv contains 120 defaults and 73 distinct alternatives. Each row is a complete reading list. For an alternative, a blank source primary or supplement inherits the corresponding default. A supplied supplement replaces the default supplement. Blank professor names are unassigned. Only B1 has explicit Bell and Fox assignments. Bind variants consistently to faculty and term before generating orders.
- Replacements.psv traces all ten affected fields. Of 26 retirements, eight affected the 185-volume draft. Seven merged into already listed titles. Farmer's Enchantments entered the active pool in place of The Fruits of Magic. G6 and H2 now have identical default and alternative requirements, so only the default is stored. No replacement was invented. The Transformation of Living Things remains assigned to G5 and available for G7. A House with Other Ideas remains in reserve.

The result includes 125 volumes on default lists and 53 exclusive to alternatives. Full stock is 890 copies across 178 active volumes. There are 62 reserve and 26 retired volumes. The reserve includes retained titles without assignments.

## Validation

Run `python3 Tests/check_curriculum.py` from the repository root. Seed 3112, 2,500 accepted careers per language, fourfold preference after prior elective study. A complete career is retried on the same pathway if any semester needs fewer than one or more than six purchases. This standalone model excludes professor changes, loans, daily demand and faculty scheduling.

The reference run reached all 120 courses. Of 10,844 attempts, 839 exceeded capacity and five had empty orders. The 100,000 accepted orders ranged from one to six books. 79.36% contained three to five. Mean subjects studied were 10.72, with 4.28 skipped and 2.54 compulsory subjects discontinued. Mean purchases were 43.14 per career or 4.31 per semester. Students reused 10.99 previously owned volumes per career on average, counting once per later term. All 125 default volumes were purchased. The 53 alternative-only volumes require separate faculty tests. The script prints the most and least purchased titles.

Before release, verify the sample faculty, stock limits, saves and tutorial in Unity. Five copies should be tracked independently from the unique volume ID used for ownership.
