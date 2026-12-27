using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Plain C# so order rules can be tested without starting Unity.
public class ShopData
{
    public const int Capacity = 6;
    public readonly Dictionary<string,string[]> Stock = new Dictionary<string,string[]>();
    public readonly Dictionary<string,string> Reading = new Dictionary<string,string>();
    public readonly List<string[]> Students;
    public readonly List<string> Bag = new List<string>();
    public readonly HashSet<string> Sold = new HashSet<string>();
    public int Served { get; private set; }
    public bool Done { get { return Served == Students.Count; } }
    public string[] Student { get { return Students[Served]; } }

    static List<string[]> Rows(string folder, string file, int width)
    {
        var rows = File.ReadAllLines(Path.Combine(folder, file + ".csv")).Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Split(',')).ToList();
        if (rows.Any(row => row.Length != width || row[0].Length == 0))
            throw new InvalidDataException("Check columns in " + file);
        return rows;
    }

    public ShopData(string folder)
    {
        foreach (var row in Rows(folder, "Books", 7)) Stock.Add(row[0], row);
        foreach (var row in Rows(folder, "Wands", 9)) Stock.Add(row[0], row);
        foreach (var row in Rows(folder, "Curriculum", 2))
        {
            if (Stock[row[1]].Length != 7) throw new InvalidDataException(row[0]);
            Reading.Add(row[0], row[1]);
        }
        Students = Rows(folder, "Students", 4);
        var reserved = new HashSet<string>();
        foreach (var row in Students)
        {
            var books = Courses(row).Select(c => Reading[c]).ToList();
            if (row[3] != "")
            {
                if (Stock[row[3]].Length != 9) throw new InvalidDataException(row[3]);
                books.Add(row[3]);
            }
            if (books.Count == 0 || books.Count > Capacity || books.Any(id => !reserved.Add(id)))
                throw new InvalidDataException("Check available copies for " + row[0]);
        }
    }

    public static IEnumerable<string> Courses(string[] row)
    {
        return row.Skip(1).Take(2).Where(c => c != "");
    }

    public bool Take(string id)
    {
        if (Done || Bag.Count >= Capacity || !Stock.ContainsKey(id) || Sold.Contains(id) || Bag.Contains(id))
            return false;
        Bag.Add(id);
        return true;
    }

    public int Score(string id, string ideal)
    {
        return Enumerable.Range(1,6).Count(i => Stock[id][i] == Stock[ideal][i]) * 100 / 6;
    }

    public string Submit()
    {
        if (Done) return "The shop is closed.";
        var required = Courses(Student).Select(c => Reading[c]).ToList();
        string ideal = Student[3];
        if (Bag.Count != required.Count + (ideal == "" ? 0 : 1))
            return "Present the entire order with no extras.";
        if (!required.All(Bag.Contains)) return "Check the title and exact edition in the register.";
        string fit = "";
        if (ideal != "")
        {
            string wand = Bag.FirstOrDefault(id => Stock[id].Length == 9);
            if (wand == null) return "This student needs a wand.";
            int score = Score(wand, ideal);
            fit = "Wand fit " + score + "%  ";
            if (score < 80) return fit + "Return it and try another.";
            if (Students.Skip(Served + 1).Any(row => row[3] == wand))
                return fit + "That wand is reserved for a later fitting.";
        }
        Sold.UnionWith(Bag);
        Bag.Clear();
        return fit + StudentNameAndAdvance();
    }

    string StudentNameAndAdvance()
    {
        return Students[Served++][0] + " is ready for school!";
    }
}
