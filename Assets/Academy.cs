using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public partial class ShopData
{
    public bool Alpha { get; private set; }
    public bool Tutorial { get { return Alpha && !Done && Student[1]=="0"; } }
    public string Description(string[] s) { return courses[s[1]][8]; }
    public IEnumerable<string[]> DirectorySections()
    {
        var assigned = Students.Where(v=>v[1]==Student[1]).SelectMany(Classes).Distinct();
        if(!Alpha) return assigned.OrderBy(Course).ThenBy(s=>s[2]);
        var ids = new HashSet<string>(assigned.Select(s=>s[1]));
        return sections.Values.Where(s=>ids.Contains(s[1])).OrderBy(s=>s[2]).ThenBy(Course);
    }

    readonly Dictionary<string,int> full = new Dictionary<string,int>();
    readonly Dictionary<string,int> remaining = new Dictionary<string,int>();
    public int Copies(string id) { return Alpha ? remaining[id] : 1; }
    void Restock() { foreach(var pair in full) remaining[pair.Key]=pair.Value; }

    public ShopData(string folder, int resume, int seed, int preference)
    {
        Alpha=true;
        string root=Path.Combine(folder,"BooksAlpha");
        foreach(var group in Rows(root,"Volumes.psv",8,'|').Where(r=>r[3]=="active").GroupBy(r=>r[2]))
        {
            if(group.Count()>32 || Bays.Count>=15) throw new InvalidDataException(group.Key);
            Subjects.Add(group.Key);
            Bays.Add(group.Select(r=>r[0]).ToList());
            foreach(var r in group)
            {
                Books.Add(r[0]);
                Stock.Add(r[0],r);
                full.Add(r[0],int.Parse(r[7]));
            }
        }
        courses=Rows(root,"Courses.psv",9,'|').ToDictionary(r=>r[0]);
        sections=new Dictionary<string,string[]>();
        var faculty=Rows(root,"Faculty.psv",3,'|').ToDictionary(r=>r[0]);
        foreach(var r in Rows(root,"ReadingLists.psv",6,'|'))
        {
            string key=r[0]+"."+r[1];
            int bay=Subjects.IndexOf(courses[r[0]][1]);
            if(bay<0 || r[3]=="" || Reading(r).Any(id=>!Stock.ContainsKey(id)))
                throw new InvalidDataException(key);
            if(r[2]=="") r[2]=faculty[courses[r[0]][1]][r[1]=="default"?1:2];
            r[1]=r[0];
            r[0]=key;
            sections.Add(key,r);
        }
        Students=Rows(root,"Visits.psv",8,'|');
        var roster=Rows(root,"Roster.psv",2,'|');
        var rng=new Random(seed);
        foreach(var person in roster)
            Students.AddRange(Career(person[0],person[1],rng,Math.Max(1,preference)));
        Students=Students.OrderBy(v=>int.Parse(v[1])).ToList();
        Schedule();
        foreach(var v in Students) owned[v[0]]=new HashSet<string>();
        // Replay every sale to verify daily stock before opening the doors.
        Restock();
        while(!Done)
        {
            var order=Required(Student);
            if(order.Count<1 || order.Count>Capacity || order.Any(id=>Copies(id)<1))
                throw new InvalidDataException("Impossible order for "+Student[0]);
            Advance();
        }
        if(resume<0 || resume>Students.Count) throw new InvalidDataException("Invalid checkpoint");
        foreach(var set in owned.Values) set.Clear();
        Served=0;
        Restock();
        while(Served<resume) Advance();
    }

    List<string[]> Career(string name,string path,Random rng,int preference)
    {
        for(int attempt=0;attempt<500;attempt++)
        {
            var history=new HashSet<string>();
            var interests=new HashSet<string>();
            var purchases=new HashSet<string>();
            var visits=new List<string[]>();
            for(int term=1;term<=10;term++)
            {
                var eligible=courses.Values.Where(c=>int.Parse(c[4])<=term && term<=int.Parse(c[5])
                    && !history.Contains(c[0]) && (c[6]=="" || history.Contains(c[6]))).ToList();
                var chosen=eligible.Where(c=>c[3]=="Required" || c[7]==path).ToList();
                while(chosen.Count<4)
                {
                    var pool=eligible.Where(c=>c[3]=="Elective" && term>=3 && !chosen.Contains(c)
                        && (!chosen.Any(x=>x[1]==c[1]) || history.Any(i=>courses[i][1]==c[1]))).ToList();
                    if(pool.Count==0) break;
                    int draw=rng.Next(pool.Sum(c=>interests.Contains(c[1])?preference:1));
                    chosen.Add(pool.First(c=>(draw-=interests.Contains(c[1])?preference:1)<0));
                }
                if(chosen.Count!=4 || chosen.Count(c=>c[7]==path)!=1) break;
                var visit=new[]{name,term.ToString(),"","","","","",""};
                for(int j=0;j<4;j++)
                {
                    var c=chosen[j];
                    history.Add(c[0]);
                    if(c[3]=="Elective") interests.Add(c[1]);
                    string alt=c[0]+".alternate";
                    visit[j+2]=sections.ContainsKey(alt) && rng.Next(4)==0 ? alt : c[0]+".default";
                }
                var order=Classes(visit).SelectMany(Reading).Distinct().Except(purchases).ToList();
                if(order.Count<1 || order.Count>Capacity) break;
                if(order.Count>1 && rng.Next(5)==0)
                {
                    visit[6]=order[rng.Next(order.Count)];
                    visit[7]="I've borrowed {book} for this term.";
                    order.Remove(visit[6]);
                }
                purchases.UnionWith(order);
                visits.Add(visit);
            }
            if(visits.Count==10 && history.Count==40) return visits;
        }
        throw new InvalidDataException("Cannot schedule "+name);
    }
}
