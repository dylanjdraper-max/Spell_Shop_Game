using UnityEngine;
using System.Linq;

public partial class Shop
{
    void CheckDevelopment(){
        development=true;
        IndexObjects();
        Debug.Log("Editable groups: "+props.Count);
        term=5;studentIndex=8;quantity=9;Spawn(false);
        bool ok=data.Served==53 && data.TestOrder.Length==9 && data.Books.All(data.Unlocked);
        string id=data.TestOrder[0];
        data.Collect(ShopData.ClassList);
        data.Take(id);
        props[0].position+=Vector3.right;
        var expected=props[0].position;
        ScenarioFile(true);
        try{
            props[0].position+=Vector3.right;
            Spawn(true);
            ScenarioFile(false);
            Debug.Log("Scenario restored: "+(ok && data.Served==53 && data.HasList && data.Bag.Contains(id) && props[0].position==expected));
            data.EmptyHands();data.Restock();SyncStock();
            data.LockedSubjects.Add(data.Stock[id][2]);SyncStock();
            Debug.Log("Subject lock: "+(!data.Take(id) && !items[CopyKey(id,0)].activeSelf));
            data.LockedSubjects.Clear();
            Fly(true);
            bool flew=!player.enabled;
            AdvancePhase();
            bool evening=data.Closing && player.enabled;
            AdvancePhase();
            Debug.Log("Phase and flight: "+(flew && evening && Preparing && data.Day==1));
        }finally{System.IO.File.Delete(ScenarioPath);}
    }
    void CheckResidence(){
        Physics.SyncTransforms();
        foreach(string item in new[]{"Compendium","Register","Calendar","Letter","Bed"}){
            var obj=GameObject.Find(item).transform;
            Vector3 start=item=="Bed"?bedside+Vector3.up*.6f:new Vector3(obj.position.x,Home+1.6f,-14.85f);
            RaycastHit ray;
            Debug.Log("Home "+item+": "+(Physics.Raycast(start,obj.position-start,out ray,3.2f) && ray.collider.name==item));
        }
        for(int leg=0;leg<2;leg++){
            float dir=leg==0?1:-1;
            MoveTo(new Vector3(-dir*1.15f,(leg==0?Loft:Home)+1,Well+1.4f),90*dir,0);
            for(int i=0;i<320;i++){
                float t=(i-30)/240f;
                var goal=SpiralPoint(leg==0?Mathf.Clamp01(t):1-Mathf.Clamp01(t),1.4f);
                if(t<0 || t>1) goal.x=dir*(t<0?t:t-1)*10;
                var delta=goal-transform.position;
                delta.y=0;
                Walk(Vector3.ClampMagnitude(delta*22,3.4f));
            }
            Debug.Log("Spiral leg "+leg+": "+(Mathf.Abs(transform.position.y-(leg==0?Home:Loft)-.92f)<.25f && dir*transform.position.x>1)+" at "+transform.position);
        }
    }
}
