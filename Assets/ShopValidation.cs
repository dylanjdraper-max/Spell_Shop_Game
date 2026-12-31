using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public partial class ShopData
{
    // Save positions in this campaign are indexes into a fixed sequence.
    public const int CohortSize = 9, VisitCount = CohortSize * 6;

    static List<string[]> Rows(string dir, string file, string header, char separator = ',')
    {
        string[] lines = File.ReadAllLines(Path.Combine(dir, file));
        if (lines.Length == 0 || lines[0] != header)
            throw new InvalidDataException(file + ": expected " + header);
        int width = header.Split(separator).Length;
        var rows = new List<string[]>();
        var ids = new HashSet<string>();
        for (int i = 1; i < lines.Length; ++i)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            var row = lines[i].Split(separator);
            string at = file + " line " + (i + 1) + ": ";
            if (row.Length != width || string.IsNullOrWhiteSpace(row[0]) || row[0].IndexOfAny(new[]{'|',','}) >= 0)
                throw new InvalidDataException(at + "invalid ID or field count");
            if (file != "Visits.csv" && !ids.Add(row[0]))
                throw new InvalidDataException(at + "duplicate ID " + row[0]);
            rows.Add(row);
        }
        if (rows.Count == 0) throw new InvalidDataException(file + ": no data");
        return rows;
    }

    void ValidateDirectory()
    {
        if (Subjects.Count != 15 || Subjects.Distinct().Count() != Subjects.Count)
            throw new InvalidDataException("Catalogue.psv: expected one department per bay A through O");
        foreach (var course in courses.Values)
            if (course[1].Length != 1 || course[1][0] < 'A' || course[1][0] > 'O' ||
                string.IsNullOrWhiteSpace(course[2]))
                throw new InvalidDataException("Courses.csv: invalid course " + course[0]);
        foreach (var section in sections.Values)
        {
            if (section[6].Any(year => year != '1' && year != '2' && year != '3') ||
                Reading(section).Distinct().Count() != Reading(section).Count())
                throw new InvalidDataException("Sections.csv: bad years or duplicate volume in " + section[0]);
        }
        foreach (string id in lessons.SelectMany(row => row.Skip(2).Take(4)).Concat(new[]{"ch_B","stars_D"}))
            if (id != "" && !sections.ContainsKey(id))
                throw new InvalidDataException("Sections.csv: missing practice section " + id);
    }

    void ValidateRoster(List<string[]> visits)
    {
        if (visits.Count != VisitCount)
            throw new InvalidDataException("Visits.csv: expected six complete terms");
        var names = visits.Take(CohortSize).Select(row => row[0]).ToArray();
        if (names.Distinct().Count() != CohortSize || names.Contains("Charlene"))
            throw new InvalidDataException("Visits.csv: duplicate or reserved student name");
        for (int i = 0; i < visits.Count; ++i)
        {
            string[] row = visits[i];
            if (row[0] != names[i % CohortSize] || row[1] != (i / CohortSize + 1).ToString() ||
                row.Skip(2).Take(4).Any(id => !sections.ContainsKey(id)))
                throw new InvalidDataException("Visits.csv: invalid student order, term or section at row " + (i + 2));
        }
    }
}
