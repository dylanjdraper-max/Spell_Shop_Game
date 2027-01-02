using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public partial class ShopData
{
    public const int Copies=5, PerDay=3;
    public bool Closing {get;private set;}
    public int Day {get{return (Served-(Closing || Done?1:0))/PerDay+1;}}
    public int Customer {get{return Served%PerDay+1;}}
    readonly Dictionary<string,int> sales=new Dictionary<string,int>();
    public int DailySold {get{return sales.Values.Sum();}}
    public IEnumerable<string> LowStock {get{return sales.Keys.Where(id=>sales[id]>=Copies-2).OrderBy(id=>id);}}
    public int SoldToday(string id){int count; return sales.TryGetValue(id,out count)?count:0;}
    public int Available(string id){return Copies-SoldToday(id)-Bag.Count(b=>b==id)-Counter.Count(b=>b==id);}
    public void OpenDay()
    {
        if(!Closing) return;
        Closing=false;
        if(!Done) sales.Clear();
    }
    public static int LegacyIndex(int old){return old/2*PerDay+old%2;}
    public const int Capacity=6, ItemCapacity=10;
    public const int CounterCapacity=12;
    public readonly List<string> Counter=new List<string>();
    public bool Packed(string id){return Bag.Contains(id) || Counter.Contains(id);}
    public bool Deposit()
    {
        if(!HasList || Bag.Count==0 || Counter.Count+Bag.Count>CounterCapacity) return false;
        Counter.AddRange(Bag);
        Bag.Clear();
        BookIndex=0;
        return true;
    }
    public bool Retrieve(int index)
    {
        if(index<0 || index>=Counter.Count || Bag.Count>=Capacity) return false;
        Bag.Add(Counter[index]);
        Counter.RemoveAt(index);
        Select(false);
        BookIndex=Bag.Count-1;
        return true;
    }
    readonly Dictionary<string,int> access=new Dictionary<string,int>();
    public int Year {get{return (int.Parse(Students[Math.Max(0,Served-(Closing || Done?1:0))][1])+1)/2;}}
    public readonly HashSet<string> LockedSubjects=new HashSet<string>();
    public bool Development;
    public string[] TestOrder;
    public void Restock(){if(Development) sales.Clear();}
    public string[] TodayCopies(){return sales.SelectMany(p=>Enumerable.Repeat(p.Key,p.Value)).ToArray();}
    public void RestoreCopies(string[] ids){
        if(!Development || ids.Any(id=>!Stock.ContainsKey(id)) || ids.GroupBy(id=>id).Any(g=>g.Count()>Copies)) throw new InvalidDataException();
        sales.Clear();
        foreach(var id in ids) sales[id]=SoldToday(id)+1;
    }
    public void EmptyHands(){
        if(!Development) return;
        ClearOrder(); carried.Clear();
    }
    public bool Unlocked(string id){return Development ? Stock.ContainsKey(id) && !LockedSubjects.Contains(Stock[id][2]) : Practicing || (access.ContainsKey(id) && access[id]<=Year);}
    public const string ClassList="Class list";
    readonly List<string> carried=new List<string>();
    public int ItemCount {get{return carried.Count;}}
    public bool HasList {get{return carried.Contains(ClassList);}}
    public bool ItemsActive {get;private set;}
    public int BookIndex {get;private set;}
    public int ItemIndex {get;private set;}
    public string CurrentItem {get{return carried.Count==0?"":carried[ItemIndex];}}
    public bool Collect(string id)
    {
        if(Done || Closing || string.IsNullOrEmpty(id) || id.Contains(",") || id.Contains("|") || carried.Contains(id)
            || carried.Count>=ItemCapacity || (!HasList && id!=ClassList && carried.Count==ItemCapacity-1)) return false;
        carried.Add(id);
        ItemIndex=carried.Count-1;
        ItemsActive=true;
        return true;
    }
    public void Select(bool tools,int delta=0)
    {
        ItemsActive=tools;
        int n=tools?carried.Count:Bag.Count;
        if(n==0) return;
        if(tools) ItemIndex=(ItemIndex+delta%n+n)%n;
        else BookIndex=(BookIndex+delta%n+n)%n;
    }
    public void ReturnBook()
    {
        if(Bag.Count==0) return;
        Bag.RemoveAt(BookIndex);
        BookIndex=Math.Max(0,Math.Min(BookIndex,Bag.Count-1));
    }
    public readonly Dictionary<string,string[]> Stock=new Dictionary<string,string[]>();
    public readonly List<string> Subjects=new List<string>();
    public readonly List<string> Books=new List<string>();
    public readonly List<List<string>> Bays=new List<List<string>>();
    public readonly List<string> Bag=new List<string>();
    public readonly List<string[]> Students;
    readonly Dictionary<string,string[]> courses,sections;
    readonly Dictionary<string,Dictionary<string,int>> periods=new Dictionary<string,Dictionary<string,int>>();
    public int Period(string[] section){return Practicing?Array.IndexOf(PracticeSections(),section[0])+1:periods[Student[1]][section[0]];}

    void Schedule()
    {
        foreach(var term in Students.GroupBy(v=>v[1]))
        {
            // A shared section meets once, even if several visitors take it.
            var roster=term.SelectMany(v=>Classes(v).Select(s=>new {Section=s,Name=v[0]}))
                .ToLookup(entry=>entry.Section,entry=>entry.Name);
            var slots=new Dictionary<string,int>();
            periods.Add(term.Key,slots);
            foreach(var section in Offerings(int.Parse(term.Key)).OrderByDescending(c=>roster[c].Count()))
            {
                var group=roster[section];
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
    readonly string[][] lessons={
        new[]{"Charlene","1","sky","","","","",""},
        new[]{"Charlene","2","ch_F","shape","","","",""},
        new[]{"Charlene","3","stars","home","","","B10-1","On loan - {book}. Borrowed from school for this term only."}
    };
    public int Lesson {get;private set;}
    public bool Practicing {get{return Lesson!=0;}}
    string[] PracticeSections()
    {
        if(Lesson==1) return new[]{"sky"};
        if(Lesson==2) return new[]{"ch_B","ch_F","shape"};
        return new[]{"stars","home","stars_D"};
    }
    public void BeginPractice(int number=1)
    {
        if(Served!=0 || number<1 || number>lessons.Length || HasList || Bag.Count!=0) return;
        Lesson=number;
        owned["Charlene"]=new HashSet<string>(lessons.Take(number-1).SelectMany(Classes).SelectMany(Reading));
    }
    public void EndPractice(bool skipAll=true)
    {
        if(!Practicing) return;
        ClearOrder();
        owned.Remove("Charlene");
        int next=Lesson+1;
        Lesson=0;
        if(!skipAll && next<=lessons.Length) BeginPractice(next);
    }
    public string[] Student {get{return Practicing?lessons[Lesson-1]:Students[Served];}}
    public string SchoolYear {
        get {
            int term=int.Parse(Student[1]);
            if(Practicing) return "Briarwick Academy    /    Practice "+Lesson+" of 3";
            return "Briarwick Academy    /    Year "+((term+1)/2)+"    /    "+(term%2==1?"Fall":"Spring")+"    /    Semester "+term+" of 6";
        }
    }
    public IEnumerable<string[]> Classes(string[] student)
    {
        return student.Skip(2).Take(4).Where(id=>id!="").Select(id=>sections[id]);
    }
    public string Course(string[] section){return courses[section[1]][2];}
    public IEnumerable<string> Reading(string[] section){return section.Skip(3).Take(3).Where(id=>id!="");}
    public IEnumerable<string> Studies(string id)
    {
        return sections.Values.Where(c=>c[6]!="" && Reading(c).Contains(id)).Select(Course).Distinct();
    }
    public bool Owned(string id){return owned[Student[0]].Contains(id);}
    readonly int priorSales;
    public int Sold {get{return owned.Values.Sum(set=>set.Count)-priorSales-(Practicing?owned["Charlene"].Count:0);}}
    public string Department(string[] section){return Subjects[courses[section[1]][1][0]-'A'];}
    IEnumerable<string[]> Offerings(int term)
    {
        return sections.Values.Where(c=>c[6].Contains(((term+1)/2).ToString()))
            .OrderBy(Department).ThenBy(Course).ThenBy(c=>c[2]);
    }
    public IEnumerable<string[]> Semester()
    {
        if(Practicing) return PracticeSections().Select(id=>sections[id]).OrderBy(Department).ThenBy(Course).ThenBy(c=>c[2]);
        return Offerings(int.Parse(Student[1]));
    }
    public string[][] Catalogue(bool professor)
    {
        var all=Semester();
        return professor?all.OrderBy(c=>c[2]).ThenBy(Department).ThenBy(Course).ToArray():all.ToArray();
    }
    public string[] Checklist(HashSet<string> copied)
    {
        return Semester().Where(c=>copied.Contains(c[0])).SelectMany(Reading)
            .Where(id=>!Owned(id)).Distinct().OrderBy(id=>id).ToArray();
    }
    public string Snapshot(HashSet<string> copied,HashSet<string> crossed)
    {
        return string.Join("|",Served.ToString(),Student[0],Student[1],string.Join(",",Bag),
            string.Join(",",copied),string.Join(",",crossed),string.Join(",",carried),
            BookIndex.ToString(),ItemIndex.ToString(),ItemsActive?"1":"0",string.Join(",",Counter));
    }
    public bool Restore(string snapshot,HashSet<string> copied,HashSet<string> crossed)
    {
        if (string.IsNullOrEmpty(snapshot) || Closing) return false;
        var parts=snapshot.Split('|');
        if(Done || (parts.Length!=6 && parts.Length!=10 && parts.Length!=11) || parts[0]!=Served.ToString() || parts[1]!=Student[0] || parts[2]!=Student[1]) return false;
        var books=parts[3].Split(',').Where(id=>id!="").ToArray();
        var staged=parts.Length==11?parts[10].Split(',').Where(id=>id!="").ToArray():new string[0];
        var all=books.Concat(staged).ToArray();
        if(books.Length>Capacity || staged.Length>CounterCapacity || all.Distinct().Count()!=all.Length ||
            all.Any(id=>!Stock.ContainsKey(id) || !Unlocked(id) || SoldToday(id)>=Copies)) return false;
        var tools=parts.Length==6?new string[0]:parts[6].Split(',').Where(id=>id!="").ToArray();
        int book=0,item=0;
        if(tools.Distinct().Count()!=tools.Length || tools.Length>ItemCapacity ||
            (tools.Length==ItemCapacity && !tools.Contains(ClassList))) return false;
        if(parts.Length>=10 && ((parts[9]!="0" && parts[9]!="1") || !int.TryParse(parts[7],out book) || !int.TryParse(parts[8],out item)
            || book<0 || book>=Math.Max(1,books.Length) || item<0 || item>=Math.Max(1,tools.Length))) return false;
        if(staged.Length>0 && !tools.Contains(ClassList)) return false;
        Counter.Clear();
        Counter.AddRange(staged);
        carried.Clear();
        carried.AddRange(tools);
        BookIndex=book;
        ItemIndex=item;
        ItemsActive=parts.Length>=10 && parts[9]=="1";
        Bag.Clear();
        Bag.AddRange(books);
        copied.Clear();
        copied.UnionWith(Semester().Select(c=>c[0]).Intersect(parts[4].Split(',')));
        crossed.Clear();
        crossed.UnionWith(Checklist(copied).Intersect(parts[5].Split(',')));
        return true;
    }
    public List<string> Required(string[] student)
    {
        if(Development && TestOrder!=null && !Done && student==Student) return TestOrder.ToList();
        return Classes(student).SelectMany(Reading).Distinct().Except(owned[student[0]]).Where(id=>id!=student[6]).ToList();
    }
    readonly Dictionary<string,Dictionary<string,string>> gifts=new Dictionary<string,Dictionary<string,string>>();
    public string Gift(string id)
    {
        Dictionary<string,string> entries;
        string note;
        return gifts.TryGetValue(Student[0],out entries) && entries.TryGetValue(id,out note)?note:"";
    }
    public string SupplyNote(string[] section)
    {
        return Reading(section).Contains(Student[6]) ? Student[7].Replace("{book}",Stock[Student[6]][1]) : "";
    }
    public ShopData(string folder,int resume=0,bool report=false)
    {
        foreach(var row in Rows(folder,"Catalogue.psv","id|title|subject|volumes",'|'))
        {
            int bay=row[0][0]-'A', volumes;
            if (row[0].Length!=3 || bay<0 || bay>Bays.Count || bay>=15 || !int.TryParse(row[3],out volumes) ||
                string.IsNullOrWhiteSpace(row[1]) || string.IsNullOrWhiteSpace(row[2]))
                throw new InvalidDataException("Catalogue.psv: invalid title or bay "+row[0]);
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
        courses=Rows(folder,"Courses.csv","id,department,course").ToDictionary(r=>r[0]);
        sections=Rows(folder,"Sections.csv","section,course,teacher,primary,supplement1,supplement2,years").ToDictionary(r=>r[0]);
        ValidateDirectory();
        foreach(var s in sections.Values)
            if(!courses.ContainsKey(s[1]) || s[2]=="" || s[3]=="" || Reading(s).Any(id=>!Stock.ContainsKey(id)))
                throw new InvalidDataException("Sections.csv: invalid course, teacher or reading list for "+s[0]);
        var visits=Rows(folder,"Visits.csv","name,term,language,class2,class3,class4,borrowed,note");
        ValidateRoster(visits);
        Students=visits;
        foreach(var section in sections.Values)
            foreach(char year in section[6])
                foreach(string id in Reading(section))
                    if(!access.ContainsKey(id) || access[id]>year-'0') access[id]=year-'0';
        // Workshop additions are browsing stock when their department first opens.
        int[] firstNew={99,99,99,15,16,18,13,12,14,14,99,99,99,99,99};
        foreach(string id in Books){
            int family=int.Parse(id.Substring(1,2));
            int bay=id[0]-'A';
            if(family>=firstNew[bay] && !access.ContainsKey(id))
                access[id]=access.Where(k=>k.Key[0]==id[0]).Select(k=>k.Value).DefaultIfEmpty(3).Min();
        }
        var demand = new Dictionary<string,int>();
        int visitIndex = 0;
        foreach(var visit in visits)
        {
            int term=int.Parse(visit[1]);
            if((Classes(visit).Except(Offerings(term)).Any()) || Classes(visit).Select(s=>s[1]).Distinct().Count()!=4)
                throw new InvalidDataException(string.Join(",",visit));
            if(!owned.ContainsKey(visit[0])) owned.Add(visit[0],new HashSet<string>());
            // A family copy is part of the opening collection. It never counts as a sale.
            if(visit[7].StartsWith("Gift|"))
            {
                var gift=visit[7].Split('|');
                if(term!=3 || gift.Length!=3 || string.IsNullOrWhiteSpace(gift[2]) || visit[6]!="" || !Classes(visit).SelectMany(Reading).Contains(gift[1]))
                    throw new InvalidDataException("Invalid family copy for "+visit[0]);
                gifts.Add(visit[0],new Dictionary<string,string>{{gift[1],gift[2]}});

                owned[visit[0]].Add(gift[1]);
                visit[7]="";
            }
            if((visit[6]=="")!=(visit[7]=="") || (visit[6]!="" &&
                (!Classes(visit).SelectMany(Reading).Contains(visit[6]) || owned[visit[0]].Contains(visit[6]))))
                throw new InvalidDataException("Invalid loan for "+visit[0]+" term "+term);
            var order=Required(visit);
            if(order.Count<1 || order.Count>CounterCapacity) throw new InvalidDataException("Order size: "+visit[0]+" term "+term);
            if (term >= 1)
            {
                if (visitIndex++ % PerDay == 0) demand.Clear();
                foreach (string id in order)
                {
                    int year;
                    if(!access.TryGetValue(id,out year) || year>(term+1)/2)
                        throw new InvalidDataException("Locked reading for "+visit[0]+" term "+term+" / "+id);
                    int count;
                    demand.TryGetValue(id, out count);
                    if (count >= Copies) throw new InvalidDataException("Visits.csv: stock exceeded for " + id);
                    demand[id] = count + 1;
                }
            }
            owned[visit[0]].UnionWith(order);

        }
        Schedule();
        foreach(var set in owned.Values) set.Clear();
        foreach(var pair in gifts) owned[pair.Key].UnionWith(pair.Value.Keys);
        priorSales=owned.Values.Sum(set=>set.Count);
        if(resume>=0 && resume<=Students.Count)
            while(Served<resume)
            {
                Advance();
                if(Closing && (Served<resume || !report)) OpenDay();
            }
    }
    public readonly List<string[]> Distributed=new List<string[]>();
    void Advance()
    {
        var order=Required(Student);
        Distributed.Add(order.ToArray());
        TestOrder=null;
        foreach(string id in order) sales[id]=SoldToday(id)+1;
        owned[Student[0]].UnionWith(order);
        Served++;
        Closing=Served%PerDay==0;
        ClearOrder();
    }
    void ClearOrder()
    {
        Counter.Clear();
        carried.Remove(ClassList);
        BookIndex=ItemIndex=0;
        ItemsActive=false;
        Bag.Clear();
    }
    public bool Take(string id)
    {
        if(string.IsNullOrEmpty(id) || Done || Closing || Bag.Count>=Capacity || Packed(id) || !Unlocked(id) || !Stock.ContainsKey(id) || Available(id)<=0) return false;
        Bag.Add(id);
        BookIndex=Bag.Count-1;
        ItemsActive=false;
        return true;
    }
    public string Submit()
    {
        if(Done || Closing) return "The shop is closed.";
        if(!HasList) return "Collect the class list from the counter first.";
        var list=Required(Student);
        if(Counter.Contains(Student[6])) return "I have a loan this term. Could you check the list?";
        if(Counter.Any(Owned)) return "I already owned one of these. Could you check again?";
        if(Counter.Count!=list.Count) return "I need exactly "+list.Count+" books. Could you check the stack?";
        if(!list.All(Counter.Contains)) return "Those titles don't quite match my schedule.";
        if(Bag.Count>0) return "Return the books still in your hands before submitting.";
        if(Practicing)
        {
            EndPractice(false);
            return Practicing?"Order complete. Collect Charlene's next list.":"Practice complete";
        }
        Advance();
        return Closing?"Day complete": "Thank you! Order complete    /    "+Student[0]+"    /    Pick up the new class list";
    }
}
