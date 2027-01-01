using System;
using System.IO;

// Plain data only. A campaign and its practice draft are committed together.
public sealed class ShopSave
{
    const string Header = "SpellShop/2";
    public int Served, Pennant;
    public bool Closing, ProfessorSort, Started;
    public string Draft = "", Practice = "";

    static bool Flag(string value)
    {
        if (value != "0" && value != "1") throw new InvalidDataException("Invalid save flag");
        return value == "1";
    }

    static ShopSave Read(string path)
    {
        var lines = File.ReadAllLines(path);
        int served;
        if ((lines.Length != 8 && lines.Length != 9) || lines[0] != Header || lines[lines.Length-1] != "END" ||
            !int.TryParse(lines[1], out served) || served < 0 || served > ShopData.VisitCount)
            throw new InvalidDataException("Incomplete or incompatible shop save");
        var state = new ShopSave {
            Served = served, Closing = Flag(lines[2]), Started = Flag(lines[3]),
            ProfessorSort = Flag(lines[4]), Draft = lines[5], Practice = lines[6]
        };
        if(lines.Length==9 && (!int.TryParse(lines[7],out state.Pennant) || state.Pennant<0 || state.Pennant>6))
            throw new InvalidDataException("Invalid display choice");
        if (state.Closing && (served == 0 || served % ShopData.PerDay != 0))
            throw new InvalidDataException("Invalid closing report");
        return state;
    }

    public static ShopSave Load(string path, out bool recovered)
    {
        recovered = false;
        if (File.Exists(path))
        {
            try { return Read(path); }
            catch (InvalidDataException) { if (!File.Exists(path + ".bak")) throw; }
        }
        if (!File.Exists(path + ".bak")) return null;
        var backup = Read(path + ".bak");
        recovered = true;
        return backup;
    }

    public void Write(string path, bool preserveBackup = false)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllLines(temp, new[] { Header, Served.ToString(), Closing ? "1" : "0",
                Started ? "1" : "0", ProfessorSort ? "1" : "0", Draft, Practice, Pennant.ToString(), "END" });
            Read(temp);
            if (File.Exists(path)) File.Replace(temp, path, preserveBackup ? null : path + ".bak");
            else File.Move(temp, path);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
