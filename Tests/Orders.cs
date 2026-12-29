using System;
using System.Linq;

class Orders
{
    static void Check(bool ok){if(!ok) throw new Exception("Order test failed");}
    static void Main()
    {
        string folder="Assets/StreamingAssets";
        var shop=new ShopData(folder);
        Check(shop.Books.Count==186 && shop.Subjects.Count==15);
        Check(shop.Books.Select(id=>id.Substring(0,3)).Distinct().Count()==172);
        Check(shop.Books.All(id=>id.Length==5) && shop.Books.Count(id=>!id.EndsWith("-1"))==14);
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
            var borrowed=shop.Student[6];
            if(borrowed!=""){
                Check(!list.Contains(borrowed) && shop.Classes(shop.Student).Any(c=>shop.SupplyNote(c).Contains(shop.Stock[borrowed][1])));
                Check(shop.Take(borrowed) && shop.Submit().Contains("loan") && shop.Served==i);
                shop.Bag.Clear();
            }
            if(i==0){
                Check(!list.Contains("B10-1") && list.Contains("B01-1"));
                foreach(var id in list.Skip(1)) Check(shop.Take(id));
                Check(shop.Take("A02-1") && !shop.Take("A02-1"));
                Check(shop.Submit().Contains("titles") && shop.Bag.Count==list.Count);
                shop.Bag.Clear();
            }
            if(i==1) Check(list.Contains("B09-1"));
            if(i==4) Check(list.Contains("B10-1"));
            if(i==2){
                Check(shop.Owned("O01-1") && !list.Contains("O01-1"));
                shop.Take("O01-1");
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
