using System;
using System.Linq;

class Orders
{
    static void Check(bool ok){if(!ok) throw new Exception("Order test failed");}
    static void Main()
    {
        string folder="Assets/StreamingAssets";
        var shop=new ShopData(folder);
        Check(shop.Books.Count==1536 && shop.Subjects.Count==15);
        Check(shop.Books.Select(id=>id.Substring(0,3)).Distinct().Count()==172);
        Check(shop.Books.Select(id=>id.Substring(0,5)).Distinct().Count()==279);
        while(!shop.Done)
        {
            int i=shop.Served;
            var list=shop.Required(shop.Student);
            Console.WriteLine(i+" "+string.Join(" ",list));
            var restored=new ShopData(folder,i);
            Check(restored.Required(restored.Student).SequenceEqual(list));
            var schedule=shop.Classes(shop.Student).ToArray();
            Check(schedule.Select(shop.Period).Distinct().Count()==4);
            Check(schedule.Select(shop.Period).SequenceEqual(restored.Classes(restored.Student).Select(restored.Period)));
            var semester=shop.Students.Where(v=>v[1]==shop.Student[1]).SelectMany(shop.Classes).Distinct();
            Check(semester.GroupBy(s=>new {Teacher=s[2],Slot=shop.Period(s)}).All(g=>g.Count()==1));
            Check(shop.Submit().Contains("exactly") && shop.Served==i);
            if(i==0){
                foreach(var id in list) Check(shop.Take(id));
                Check(!shop.Take("A01-1-1"));
                shop.Bag.Remove("A01-1-2");
                Check(shop.Take("A01-1-1") && !shop.Take("A01-1-1"));
                Check(shop.Submit().Contains("edition") && shop.Bag.Count==6);
                shop.Bag.Clear();
            }
            if(i==1) Check(list.Contains("B01-1-1") && !list.Contains("B01-1-2"));
            if(i==2){
                Check(shop.Owned("O01-1-1") && !list.Contains("O01-1-1"));
                shop.Take("O01-1-1");
                Check(shop.Submit().Contains("owned"));
                shop.Bag.Clear();
            }
            foreach(var id in list) Check(shop.Take(id));
            shop.Submit();
            Check(shop.Served==i+1);
        }
        Check(shop.Served==20 && new ShopData(folder,20).Done);
        Console.WriteLine("Shop order checks passed.");
    }
}
