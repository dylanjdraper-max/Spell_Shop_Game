using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public partial class ShopData
{
    public const int Capacity=6;
    public readonly Dictionary<string,string[]> Stock=new Dictionary<string,string[]>();
    public readonly List<string> Subjects=new List<string>();
    public readonly List<string> Books=new List<string>();
    public readonly List<List<string>> Bays=new List<List<string>>();
    public readonly List<string> Bag=new List<string>();
    public readonly List<string[]> Students;
    readonly Dictionary<string,string[]> courses,sections;
    readonly Dictionary<string,Dictionary<string,int>> periods=new Dictionary<string,Dictionary<string,int>>();
    public int Period(string[] section){return periods[Student[1]][section[0]];}

    void Schedule()
    {
        foreach(var term in Students.GroupBy(v=>v[1]))
        {
            // A shared section meets once, even if several visitors take it.
            var roster=term.SelectMany(v=>Classes(v).Select(s=>new {Section=s,Name=v[0]}))
                .ToLookup(entry=>entry.Section,entry=>entry.Name);
            var slots=new Dictionary<string,int>();
            periods.Add(term.Key,slots);
            foreach(var group in roster.OrderByDescending(g=>g.Count()))
            {
                var section=group.Key;
                var busy=new HashSet<int>();
                foreach(var pair in slots)
                {
                    var other=sections[pair.Key];
                    if(other[2]==section[2] || roster[other].Intersect(group).Any()) busy.Add(pair.Value);
                }
                int slot=1;
                while(busy.Contains(slot)) slot++;
                slots.Add(section[0],slot);
            }
        }
    }
    readonly Dictionary<string,HashSet<string>> owned=new Dictionary<string,HashSet<string>>();
    public int Served {get;private set;}
    public bool Done {get{return Served==Students.Count;}}
    public string[] Student {get{return Students[Served];}}
    public string SchoolYear {
        get {
            int term=int.Parse(Student[1]);
            if(Tutorial) return "Briarwick Academy    /    Charlene Witch    /    "+(Served+1)+" of 3";
            return "Briarwick Academy    /    Year "+((term+1)/2)+"    /    "+(term%2==1?"Fall":"Spring")+"    /    Term "+term+" of 10";
        }
    }
    static List<string[]> Rows(string dir,string file,int width,char separator=',')
    {
        var rows=File.ReadAllLines(Path.Combine(dir,file)).Skip(1).Where(l=>l.Trim()!="")
            .Select(l=>l.Split(separator)).ToList();
        if(rows.Any(r=>r.Length!=width || r[0]=="")) throw new InvalidDataException(file);
        return rows;
    }
    public IEnumerable<string[]> Classes(string[] student)
    {
        return student.Skip(2).Take(4).Where(id=>!Alpha || id!="").Select(id=>sections[id]);
    }
    public string Course(string[] section){return courses[section[1]][2];}
    public IEnumerable<string> Reading(string[] section){return section.Skip(3).Where(id=>id!="");}
    public bool Owned(string id){return owned[Student[0]].Contains(id);}
    public List<string> Required(string[] student)
    {
        return Classes(student).SelectMany(Reading).Distinct().Except(owned[student[0]]).Where(id=>id!=student[6]).ToList();
    }
    public string SupplyNote(string[] section)
    {
        return Reading(section).Contains(Student[6]) ? Student[7].Replace("{book}",Stock[Student[6]][1]) : "";
    }
    public ShopData(string folder,int resume=0)
    {
        foreach(var row in Rows(folder,"Catalogue.psv",4,'|'))
        {
            int bay=row[0][0]-'A', volumes=int.Parse(row[3]);
            if(bay==Bays.Count){Bays.Add(new List<string>()); Subjects.Add(row[2]);}
            if(bay>=15 || Subjects[bay]!=row[2] || volumes<1 || volumes>9 ||
                Bays[bay].Count+volumes>32) throw new InvalidDataException(row[0]);
            for(int v=1;v<=volumes;v++)
            {
                string id=row[0]+"-"+v;
                Stock.Add(id,new[]{id,row[1]+(volumes>1?" Vol. "+v:""),row[2]});
                Bays[bay].Add(id);
                Books.Add(id);
            }
        }
        courses=Rows(folder,"Courses.csv",3).ToDictionary(r=>r[0]);
        sections=Rows(folder,"Sections.csv",6).ToDictionary(r=>r[0]);
        foreach(var s in sections.Values)
            if(!courses.ContainsKey(s[1]) || s[2]=="" || s[3]=="" || Reading(s).Any(id=>!Stock.ContainsKey(id)))
                throw new InvalidDataException(s[0]);
        Students=Rows(folder,"Visits.csv",8);
        int last=0;
        foreach(var visit in Students)
        {
            int term=int.Parse(visit[1]);
            if(term<last || term>last+1 || term<1 || term>10 || Classes(visit).Select(s=>s[1]).Distinct().Count()!=4)
                throw new InvalidDataException(string.Join(",",visit));
            last=term;
            if(!owned.ContainsKey(visit[0])) owned.Add(visit[0],new HashSet<string>());
            if((visit[6]=="")!=(visit[7]=="") || (visit[6]!="" &&
                (!Classes(visit).SelectMany(Reading).Contains(visit[6]) || owned[visit[0]].Contains(visit[6]))))
                throw new InvalidDataException("Invalid loan for "+visit[0]+" term "+term);
            var order=Required(visit);
            if(order.Count<1 || order.Count>Capacity) throw new InvalidDataException("Order size: "+visit[0]+" term "+term);
            owned[visit[0]].UnionWith(order);
        }
        Schedule();
        foreach(var set in owned.Values) set.Clear();
        if(resume>=0 && resume<=Students.Count)
            while(Served<resume) Advance();
    }
    void Advance()
    {
        string day=Student[1];
        var sold=Required(Student);
        if(Alpha) foreach(string id in sold) remaining[id]--;
        owned[Student[0]].UnionWith(sold);
        Served++;
        if(Alpha && !Done && Student[1]!=day) Restock();
        Bag.Clear();
    }
    public bool Take(string id)
    {
        if(Done || Bag.Count>=Capacity || !Stock.ContainsKey(id) || Copies(id)<1 || Bag.Contains(id)) return false;
        Bag.Add(id);
        return true;
    }
    public string Submit()
    {
        if(Done) return "The shop is closed.";
        var list=Required(Student);
        if(Alpha && (Bag.Count!=list.Count || !list.All(Bag.Contains)))
        {
            if(Bag.Any(Owned)) return "I already have that one. Could you leave it out?";
            if(Bag.Contains(Student[6])) return "That one is on loan. I can give it back after term.";
            if(Bag.Any(id=>!list.Contains(id))) return "That doesn’t look like my list. Could you check the titles?";
            return "I think we’re a book short. Could you check again?";
        }
        if(Bag.Contains(Student[6])) return "Check the student's note on the supply list. One book is on loan.";
        if(Bag.Any(Owned)) return "Already owned! Return the earlier textbook to its shelf.";
        if(Bag.Count!=list.Count) return "Pack exactly "+list.Count+" new books. Check the semester reference.";
        if(!list.All(Bag.Contains)) return "Check the titles against the supply list and semester reference.";
        string name=Student[0],term=Student[1];
        Advance();
        if(Alpha) return Done?"All ten terms complete.":"WIZVISA accepted. Next up: "+Student[0];
        return Done?"Mira and Oren have graduated!":name+" is ready!    /    "+(term!=Student[1]?SchoolYear:("Next up: "+Student[0]));
    }
}
