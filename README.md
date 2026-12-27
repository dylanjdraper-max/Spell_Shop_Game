# The Spell Shop

Run a school supply shop in first person. Translate a student's course list into exact textbook editions, fit a wand and present the whole order at the counter.

## First playthrough

1. In Unity Hub, add the folder containing this README. Open it with Unity 6 (project version 6000.0.62f1). Allow the first import to finish.
2. Double-click **Assets/Shop.unity**, press Play and click the Game view. The room is built when Play starts. The edit view contains only the shopkeeper.
3. Walk with WASD and look with the mouse. Aim down at the white sheet on the counter and press E. Press E again to close it.
4. Read the dark register on the left to match courses to titles and editions. Use the round reader on the right to see wand specifications.
5. Face the counter to orient yourself. Books are along the left wall and wands along the right. Look directly at an item to inspect it. Press E to take it.
6. Aim at the bare counter and press E. A rejected order stays in your hands. Select a slot with 1–6, return to the original shelf position and press R to put that item back.

Escape releases the mouse. Click to resume. Stop and restart Play to reset the two-student demo. For a desktop build, select Windows in Build Profiles and build into a Builds folder.

## Check the sample orders

Try T1, W1 and B for Mira. The counter should reject the edition. Return T1 and pick up T2 instead. B is an exact match. A also passes with five of six properties matching (83%). C fails. Oren needs W3 alone.

## Change the stock

Edit the CSV files in Assets/StreamingAssets before starting Play. Keep the headers and column order. Use plain UTF-8, no commas inside fields, unique item IDs and numeric wand lengths in centimetres. Each row represents one physical copy for the session. Courses reference book IDs. Students have up to two courses and an optional ideal wand ID. Leave unused fields empty. Each required copy must be available once per session.

ShopData.cs handles order rules independently of Unity. Shop.cs creates the graybox and handles interaction. To run the sample regression checks in a Visual Studio Developer Command Prompt from this folder, run

    csc /out:Orders.exe Assets\ShopData.cs Tests\Orders.cs
    Orders.exe

## Prototype scope

The first scene uses the built-in renderer and legacy Input Manager. Stock, names, prices and the equal weighting of wand traits are sample data and tuning choices. The palm reader currently displays specifications directly. Interactive palm examination, illustrated merchandise, daily phases, restocking, finances and saves are future work.
