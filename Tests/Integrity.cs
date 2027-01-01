using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

static class Integrity
{
    static void Require(bool ok, string label)
    {
        if (!ok) throw new Exception("Integrity failure: " + label);
    }

    static void Reject(string dir, string file, int row, string value)
    {
        string path = Path.Combine(dir, file);
        var lines = File.ReadAllLines(path);
        string original = lines[row];
        try
        {
            lines[row] = value;
            File.WriteAllLines(path, lines);
            try { new ShopData(dir); }
            catch (InvalidDataException e) { Require(e.Message.Contains(file), file + " diagnostic"); return; }
            throw new Exception("Accepted malformed " + file);
        }
        finally
        {
            lines[row] = original;
            File.WriteAllLines(path, lines);
        }
    }

    static void CheckArtwork(ShopData shop)
    {
        var ids = new HashSet<string>(shop.Books);
        using (var reader = new BinaryReader(File.OpenRead("Assets/Resources/Bindings.bytes")))
        {
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                string id = reader.ReadString();
                int size = reader.ReadInt32();
                Require(ids.Remove(id), "unknown or duplicate binding " + id);
                Require(size >= 8 && size <= reader.BaseStream.Length - reader.BaseStream.Position, "binding length " + id);
                Require(reader.ReadBytes(8).SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}), "binding PNG " + id);
                reader.BaseStream.Seek(size - 8, SeekOrigin.Current);
            }
        }
        Require(ids.Count == 0, "missing bindings " + string.Join(", ", ids));
        Console.WriteLine("Every orderable volume has exactly one illustrated binding.");
    }

    static void ReplaySaves(string dir, string path)
    {
        for (int n = 0; n <= ShopData.VisitCount; ++n)
        {
            bool closing = n > 0 && n % ShopData.PerDay == 0;
            var original = new ShopData(dir, n, closing);
            var state = new ShopSave { Started = true, Served = n, Closing = closing };
            state.Write(path);
            bool recovered;
            var disk = ShopSave.Load(path, out recovered);
            var restored = new ShopData(dir, disk.Served, disk.Closing);
            Require(!recovered && original.Sold == restored.Sold && original.Served == restored.Served &&
                original.Closing == restored.Closing && original.Books.All(id => original.Available(id) == restored.Available(id)),
                "disk checkpoint " + n);
        }
        Console.WriteLine("All 55 disk checkpoints restored with matching inventory and totals.");
    }

    static void MultiTrip(string dir)
    {
        var path=Path.Combine(dir,"Sections.csv");
        var catalogue=Path.Combine(dir,"Catalogue.psv");
        var original=File.ReadAllText(path);
        var books=File.ReadAllLines(catalogue).ToList();
        try {
            books.Insert(10,"A99|Fixture only|Astronomy|1");
            File.WriteAllLines(catalogue,books);
            File.WriteAllText(path,original.Replace("sky,sky,Vale,A01-1,,,1","sky,sky,Vale,A01-1,A99-1,B01-1,1"));
            var shop=new ShopData(dir);
            var order=shop.Required(shop.Student);
            Require(order.Count==7 && order.Contains("A99-1") && shop.Unlocked("A99-1"),"new volume and shared reading");
            Require(!shop.Take("A03-1") && !shop.Unlocked("A03-1"),"later year locked");
            shop.Collect(ShopData.ClassList);
            foreach(var id in order.Take(6)) Require(shop.Take(id),"first trip");
            Require(!shop.Take(order.Last()) && shop.Deposit() && !shop.Deposit(),"six slots");
            Require(shop.Submit().Contains("exactly") && shop.Served==0,"incomplete stack");
            Require(shop.Take("F01-1") && shop.Deposit() && shop.Submit().Contains("titles"),"wrong stack");
            Require(shop.Retrieve(6),"retrieve extra");
            shop.ReturnBook();
            Require(shop.Available("F01-1")==5 && shop.Take(order.Last()),"return and second trip");
            var empty=new HashSet<string>();
            var snapshot=shop.Snapshot(empty,empty);
            var resumed=new ShopData(dir);
            Require(resumed.Restore(snapshot,empty,empty) && resumed.Counter.Count==6 && resumed.Bag.Count==1,"restore split order");
            Require(!resumed.Restore(snapshot+","+order.First(),empty,empty),"reject duplicate draft");
            Require(resumed.Deposit() && resumed.Submit().Contains("complete"),"multi-trip completion");
            resumed.Submit();
            Require(resumed.Served==1 && resumed.DailySold==7 && order.All(id=>resumed.Available(id)==4),"exactly once");
            Console.WriteLine("Data-only seventh book, overlapping readings, two trips, correction, resume and single submission passed.");
        } finally {
            File.WriteAllText(path,original);
            books.RemoveAt(10);
            File.WriteAllLines(catalogue,books);
        }
    }

    public static void Run(string folder)
    {
        string dir = Path.Combine(Path.GetTempPath(), "SpellCheck-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            foreach (string file in Directory.GetFiles(folder).Where(f => !f.EndsWith(".meta")))
                File.Copy(file, Path.Combine(dir, Path.GetFileName(file)));
            Reject(dir, "Courses.csv", 0, "id,course,department");
            Reject(dir, "Courses.csv", 2, "EL1,O,Duplicate");
            Reject(dir, "Courses.csv", 1, "EL1,Z,Unknown subject");
            Reject(dir, "Catalogue.psv", 1, "Z01|Wrong shelf|Astronomy|1");
            Reject(dir, "Catalogue.psv", 1, "A01|Bad volume|Astronomy|three");
            Reject(dir, "Sections.csv", 1, "EL1,EL1,Lark,Z01-1,,,");
            Reject(dir, "Visits.csv", 1, "Mira Finch,1,EL1,missing,ch_B,def,,");
            Reject(dir, "Visits.csv", 10, "Oren Greaves,2,EL1,pot,el,trans,,");
            Reject(dir, "Visits.csv", 54, "");
            Console.WriteLine("Nine invalid content cases rejected.");

            var shop = new ShopData(dir);
            CheckArtwork(shop);
            MultiTrip(dir);
            ReplaySaves(dir, Path.Combine(dir, "campaign.txt"));
            var copied = new HashSet<string> { "stars" };
            var marks = new HashSet<string>();
            shop.Collect(ShopData.ClassList);
            shop.Take("A01-1");
            var snapshot = shop.Snapshot(copied, marks);
            Require(!shop.Restore(null, copied, marks), "null draft");
            Require(!shop.Restore(snapshot.Substring(0,snapshot.Length-1)+"x", copied, marks), "bad selection");
            Require(snapshot == shop.Snapshot(copied, marks), "rejected draft changed inventory");

            string path = Path.Combine(dir, "test.txt");
            bool recovered;
            Require(ShopSave.Load(path, out recovered) == null, "new profile");
            var save = new ShopSave { Started = true, Draft = snapshot, ProfessorSort = true, Pennant = 2 };
            save.Write(path);
            save.Practice = "0|Charlene|2|||||0|0|0";
            save.Write(path);
            var check = ShopSave.Load(path, out recovered);
            Require(!recovered && check.Practice == save.Practice && check.Draft == snapshot && check.ProfessorSort && check.Pennant == 2, "practice isolation");
            save.Write(path);
            File.WriteAllText(path, "interrupted");
            check = ShopSave.Load(path, out recovered);
            Require(recovered && check.Draft == snapshot, "backup restore");
            check.Write(path, true);
            Require(ShopSave.Load(path, out recovered).Draft == snapshot && !recovered, "backup repair");
            File.WriteAllText(path, "broken");
            File.WriteAllText(path + ".bak", "broken");
            bool rejected = false;
            try { ShopSave.Load(path, out recovered); } catch (InvalidDataException) { rejected = true; }
            Require(rejected, "damaged pair");
            Console.WriteLine("Save round trip, practice isolation, corruption and backup recovery passed.");
        }
        finally
        {
            foreach (string f in Directory.GetFiles(dir)) File.Delete(f);
            Directory.Delete(dir);
        }
    }
}
