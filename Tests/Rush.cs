using System;
using System.Linq;

class Rush
{
    static void Check(bool ok,string reason) { if(!ok) throw new Exception(reason); }
    static void Main()
    {
        const string root="Assets/StreamingAssets";
        for(int seed=1;seed<=20;seed++)
        {
            var game=new ShopData(root,0,seed,4);
            Check(game.Books.Count==178 && game.Students.Count==43,"content");
            while(!game.Done)
            {
                int i=game.Served;
                var visit=game.Student;
                var order=game.Required(visit);
                Check(order.Count>0 && order.Count<=6 && !order.Contains(visit[6]),"order");
                Check(game.Tutorial==(i<3),"tutorial boundary");
                Check(game.Classes(visit).Count()==(i<2?1:4),"class load");
                if(i==0) Check(order.SequenceEqual(new[]{"A01-1"}),"direct title");
                if(i==1)
                {
                    Check(order.SequenceEqual(new[]{"B01-1","B10-1"}),"Bell");
                    game.Take("B01-1");
                    game.Take("B09-1");
                    game.Submit();
                    Check(game.Served==1 && game.Bag.Count==2,"Fox should fail");
                    game.Bag.Clear();
                }
                if(i==2)
                {
                    Check(game.Owned("A01-1") && game.Owned("B10-1"),"ownership");
                    Check(order.SequenceEqual(new[]{"O01-1","O02-1","C01-1"}),"return");
                }
                var day=game.Students.Where(v=>v[1]==visit[1]).SelectMany(game.Classes).Distinct();
                Check(day.GroupBy(s=>new {teacher=s[2],period=game.Period(s)}).All(g=>g.Count()==1),"faculty");
                var restored=new ShopData(root,i,seed,4);
                Check(restored.Required(restored.Student).SequenceEqual(order),"resume");
                Check(game.Books.All(id=>game.Copies(id)==restored.Copies(id)),"stock");
                game.Submit();
                Check(game.Served==i,"empty checkout");
                foreach(string id in order) Check(game.Take(id),"pickup");
                game.Submit();
                Check(game.Served==i+1,"checkout");
                if(!game.Done && game.Student[1]!=visit[1])
                    Check(game.Books.All(id=>game.Copies(id)==5),"delivery");
            }
        }
        Console.WriteLine("School rush checks passed.");
    }
}
