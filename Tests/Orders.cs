using System;
using System.Linq;

class Orders
{
    static void Check(bool ok){if(!ok) throw new Exception("Order test failed");}
    static string HandOver(ShopData shop)
    {
        shop.Deposit();
        return shop.Submit();
    }
    static void Main()
    {
        string folder="Assets/StreamingAssets";
        Integrity.Run(folder);
        var shop=new ShopData(folder);
        Check(shop.Books.Count==264 && shop.Subjects.Count==15);
        Check(shop.Books.Select(id=>id.Substring(0,3)).Distinct().Count()==250);
        Check(shop.Books.All(id=>id.Length==5) && shop.Books.Count(id=>!id.EndsWith("-1"))==14);
        var duplicates=new ShopData(folder);
        Check(duplicates.Collect(ShopData.ClassList));
        Check(duplicates.Take("A01-1") && !duplicates.Take("A01-1"));
        Check(duplicates.Deposit() && !duplicates.Take("A01-1") && duplicates.Available("A01-1")==4);
        Check(duplicates.Retrieve(0) && !duplicates.Retrieve(0));
        duplicates.ReturnBook();
        Check(duplicates.Available("A01-1")==5 && duplicates.Take("A01-1"));
        Check(ShopData.LegacyIndex(1)==1 && ShopData.LegacyIndex(2)==3 && ShopData.LegacyIndex(20)==30);
        var lesson=new ShopData(folder);
        lesson.BeginPractice();
        Check(lesson.Practicing && lesson.Student[6]=="" && lesson.Required(lesson.Student).Single()=="A01-1");
        Check(lesson.Collect(ShopData.ClassList) && lesson.Take("A01-1"));
        HandOver(lesson);
        Check(lesson.Lesson==2 && !lesson.HasList && lesson.Bag.Count==0);
        Check(lesson.Student[0]=="Charlene" && lesson.Classes(lesson.Student).Count()==2);
        Check(lesson.Required(lesson.Student).SequenceEqual(new[]{"B01-1","B09-1","G01-2"}));
        Check(lesson.Collect(ShopData.ClassList) && lesson.Take("B10-1") && lesson.Take("B01-1") && lesson.Take("G01-2"));
        Check(HandOver(lesson).Contains("titles"));
        Check(lesson.Retrieve(0));
        if(lesson.Bag.Count==0) Check(lesson.Retrieve(0));
        lesson.ReturnBook();
        Check(lesson.Take("B09-1"));
        HandOver(lesson);
        Check(lesson.Lesson==3 && lesson.Owned("A01-1") && !lesson.Owned("B10-1"));
        Check(lesson.Collect(ShopData.ClassList) && lesson.Take("B10-1") && HandOver(lesson).Contains("loan"));
        if(lesson.Bag.Count==0) Check(lesson.Retrieve(0));
        lesson.ReturnBook();
        Check(lesson.Take("A01-1") && HandOver(lesson).Contains("owned"));
        if(lesson.Bag.Count==0) Check(lesson.Retrieve(0));
        lesson.ReturnBook();
        Check(lesson.Take("A03-1") && lesson.Take("B02-1"));
        Check(HandOver(lesson).Contains("Practice complete") && lesson.Served==0 && lesson.Sold==0);
        Check(lesson.Books.All(id=>lesson.Available(id)==5));
        Check(lesson.Gift("D04-1").Contains("sister") && lesson.Owned("D04-1"));
        for(int number=1;number<=3;number++)
        {
            var practice=new ShopData(folder);
            practice.BeginPractice(number);
            practice.Collect(ShopData.ClassList);
            practice.Take(practice.Required(practice.Student).First());
            var selected=new System.Collections.Generic.HashSet<string>(practice.Classes(practice.Student).Select(c=>c[0]));
            var strikes=new System.Collections.Generic.HashSet<string>();
            if(number==3) strikes.Add("B10-1");
            var snapshot=practice.Snapshot(selected,strikes);
            var again=new ShopData(folder);
            again.BeginPractice(number);
            Check(again.Restore(snapshot,selected,strikes) && again.Snapshot(selected,strikes)==snapshot);
            again.EndPractice(false);
            Check(again.Lesson==(number==3?0:number+1) && !again.HasList && again.Bag.Count==0);
            practice.EndPractice();
            Check(!practice.Practicing && practice.Sold==0 && practice.DailySold==0);
        }
        Console.WriteLine("Charlene, family ownership, wrong edition, loan, replay, resume and skip checks passed.");
        Check(!lesson.HasList && lesson.Required(lesson.Student).Count==6 && !lesson.Owned("A01-1"));
        var trial=new ShopData(folder);
        for(int n=0;n<6;n++) Check(trial.Take(trial.Books.Where(trial.Unlocked).ElementAt(n)));
        Check(!trial.Take(trial.Books.Where(trial.Unlocked).ElementAt(6)) && trial.Collect(ShopData.ClassList));
        for(int n=1;n<10;n++) Check(trial.Collect("Tool"+n));
        Check(!trial.Collect("Overflow") && trial.Bag.Count==6 && trial.ItemCount==10);
        trial.Select(false,1);
        Check(trial.BookIndex==0);
        trial.Select(true,1);
        Check(trial.CurrentItem==ShopData.ClassList);
        trial.ReturnBook();
        Check(trial.Bag.Count==5 && trial.HasList);
        var copies=new ShopData(folder);
        var set=new System.Collections.Generic.HashSet<string>();
        Check(copies.Restore(duplicates.Snapshot(set,set),set,set));
        Check(copies.Bag.Count==1 && copies.Available("A01-1")==4 && !copies.Take("A01-1"));
        var oren=new ShopData(folder,19);
        Check(oren.Collect(ShopData.ClassList));
        foreach(string id in oren.Required(oren.Student).Where(id=>id!="O04-2")) Check(oren.Take(id));
        var partial=oren.Snapshot(set,set);
        oren=new ShopData(folder,19);
        Check(oren.Restore(partial,set,set));
        Check(HandOver(oren).Contains("exactly") && oren.Served==19 && oren.Student[6]=="N04-1");
        Check(oren.Take("O04-2") && HandOver(oren).Contains("complete") && oren.Served==20);
        Console.WriteLine("Oren checkout reproduced and completed.");
        var legacy=new ShopData(folder);
        var blank=new System.Collections.Generic.HashSet<string>();
        var marks=new System.Collections.Generic.HashSet<string>();
        Check(legacy.Restore("0|Mira Finch|1|A01-1|sky|",blank,marks));
        Check(!legacy.HasList && legacy.Bag.Single()=="A01-1" && blank.Contains("sky"));
        Check(!legacy.Restore("0|Mira Finch|1|A01-1|sky||Class list|99|0|1",blank,marks));
        Check(legacy.Collect(ShopData.ClassList) && legacy.Take("B01-1"));
        legacy.Select(false,-1);
        var reload=new ShopData(folder);
        Check(reload.Restore(legacy.Snapshot(blank,marks),blank,marks));
        Check(reload.HasList && !reload.ItemsActive && reload.BookIndex==0 && reload.Bag.Count==2);
        var purchases=new System.Collections.Generic.HashSet<string>();
        var incoming="E13 E14 E15 F15 F16 F17 G11 G12 J11 J12 J13 K12 K13 L14".Split(' ');
        Check(shop.Students.GroupBy(v=>v[0]).Count()==9);
        Check(shop.Students.GroupBy(v=>v[0]).All(g=>g.Select(v=>v[1]).SequenceEqual(new[]{"1","2","3","4","5","6"})));
        int sold=0;
        while(!shop.Done)
        {
            int i=shop.Served;
            var list=shop.Required(shop.Student);
            Check(list.All(id=>shop.Unlocked(id) && shop.Available(id)>0 && shop.Studies(id).Any()));
            Check(shop.Distributed.Count==i);
            purchases.UnionWith(list);
            sold+=list.Count;
            Check(shop.Day==i/3+1 && int.Parse(shop.Student[1])==1+i/9);
            Check(shop.Semester().Count()==(i<18?11:i<36?23:36));
            var restored=new ShopData(folder,i);
            Check(restored.Required(restored.Student).SequenceEqual(list));
            var schedule=shop.Classes(shop.Student).ToArray();
            var copied=new System.Collections.Generic.HashSet<string>(schedule.Select(c=>c[0]));
            var crossed=new System.Collections.Generic.HashSet<string>();
            if(shop.Student[6]!="") crossed.Add(shop.Student[6]);
            Check(shop.Checklist(copied).Except(crossed).OrderBy(id=>id).SequenceEqual(list.OrderBy(id=>id)));
            Check(!shop.HasList && HandOver(shop).Contains("class list"));
            Check(shop.Collect(ShopData.ClassList) && !shop.Collect(ShopData.ClassList));
            Check(restored.Take(list[0]) && restored.Collect(ShopData.ClassList));
            Check(restored.Collect("Tool"));
            restored.Select(true,-1);
            var draft=restored.Snapshot(copied,crossed);
            var resumed=new ShopData(folder,i);
            copied.Clear();
            crossed.Clear();
            Check(resumed.Restore(draft,copied,crossed) && resumed.Bag.SequenceEqual(restored.Bag));
            Check(resumed.HasList && resumed.ItemsActive && resumed.CurrentItem==ShopData.ClassList && resumed.ItemCount==2);
            Check(copied.Count==4 && crossed.Count==(shop.Student[6]==""?0:1));
            Check(!new ShopData(folder,i+1).Restore(draft,copied,crossed));
            Check(schedule.Select(shop.Period).Distinct().Count()==4);
            Check(schedule.Select(shop.Period).SequenceEqual(restored.Classes(restored.Student).Select(restored.Period)));
            var semester=shop.Semester();
            Check(shop.Catalogue(true).Select(c=>c[2]).SequenceEqual(semester.Select(c=>c[2]).OrderBy(t=>t)));
            Check(shop.Catalogue(false).SequenceEqual(semester) && !semester.Except(shop.Catalogue(true)).Any());
            Check(semester.Count()>4 && schedule.All(semester.Contains));
            Check(semester.GroupBy(s=>new {Teacher=s[2],Slot=shop.Period(s)}).All(g=>g.Count()==1));
            Check(HandOver(shop).Contains("exactly") && shop.Served==i);
            var borrowed=shop.Student[6];
            if(borrowed!=""){
                Check(!list.Contains(borrowed) && shop.Classes(shop.Student).Any(c=>shop.SupplyNote(c).Contains(shop.Stock[borrowed][1])));
                Check(shop.Take(borrowed) && HandOver(shop).Contains("loan") && shop.Served==i);
                shop.Counter.Clear();
            }
            if(i==18){
                Check(!list.Contains("D04-1") && list.Contains("A03-1"));
                foreach(var id in list.Skip(1)) Check(shop.Take(id));
                Check(shop.Take("B01-1"));
                Check(HandOver(shop).Contains("owned") && shop.Counter.Count==list.Count);
                shop.Counter.Clear();
            }
            if(i==27){
                Check(shop.Owned("O01-1") && !list.Contains("O01-1"));
                shop.Take("O01-1");
                Check(HandOver(shop).Contains("owned"));
                shop.Counter.Clear();
            }
            foreach(var id in list) {
                if(shop.Bag.Count==6) Check(shop.Deposit());
                Check(shop.Take(id));
            }
            HandOver(shop);
            Check(shop.Served==i+1 && !shop.HasList && shop.Bag.Count==0);
            var saved=new ShopData(folder,i+1,shop.Closing);
            Check(saved.DailySold==shop.DailySold && saved.Closing==shop.Closing);
            Check(shop.Books.All(id=>shop.Available(id)==saved.Available(id)));
            if(i==20) Check(shop.Available("A03-1")==2 && shop.LowStock.Contains("A03-1"));
            if(shop.Closing)
            {
                Check(shop.Served%3==0 && !shop.Take("A01-1"));
                shop.OpenDay();
                if(!shop.Done) Check(shop.Books.All(id=>shop.Available(id)==5));
            }
        }
        Check(shop.Served==54 && shop.Day==18 && new ShopData(folder,54).Done);
        Check(incoming.All(code=>purchases.Contains(code+"-1")));
        Check(shop.Sold==sold);
        Console.WriteLine("Shop order checks passed. {0} books sold, {1} distinct volumes, all 14 acquisitions sold.",sold,purchases.Count);
    }
}
