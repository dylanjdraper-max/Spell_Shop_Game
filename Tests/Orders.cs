using System;
using System.IO;
using System.Linq;

class Orders
{
    static void Check(bool ok) { if (!ok) throw new Exception("Order test failed"); }
    static void Main()
    {
        var shop = new ShopData("Assets/StreamingAssets");
        foreach (string id in shop.Stock.Keys.Take(6)) Check(shop.Take(id));
        Check(!shop.Take("B"));
        shop.Bag.Clear();
        Check(shop.Take("T1") && !shop.Take("T1"));
        shop.Take("W1");
        shop.Take("B");
        Check(shop.Submit().Contains("edition") && shop.Bag.Count == 3);
        shop.Bag.Remove("T1");
        shop.Take("T2");
        shop.Bag.Remove("B");
        shop.Submit();
        Check(shop.Served == 0);
        shop.Take("C");
        Check(shop.Submit().Contains("Return") && shop.Served == 0);
        shop.Bag.Remove("C");
        shop.Take("A");
        Check(shop.Submit().Contains("83%") && shop.Served == 1);
        Check(!shop.Take("A") && shop.Bag.Count == 0);
        shop.Take("W3");
        shop.Submit();
        Check(shop.Done && shop.Sold.Count == 4 && shop.Score("B","B") == 100);
        Console.WriteLine("Shop order checks passed.");
    }
}
