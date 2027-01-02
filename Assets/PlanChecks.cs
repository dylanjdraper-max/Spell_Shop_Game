using UnityEngine;
using System.Linq;
using System.IO;
using System.Collections.Generic;

public partial class Shop
{
    string ValidatePlan(){
        bool enabled=player.enabled;
        player.enabled=false;
        var inactive=items.Values.Where(b=>!b.activeSelf).ToArray();
        try{
            foreach(var book in inactive)book.SetActive(true);
            Physics.SyncTransforms();
            if(Physics.CheckCapsule(bedside-Vector3.up*.55f,bedside+Vector3.up*.55f,.28f) ||
               Physics.CheckCapsule(Vector3.up*.35f,Vector3.up*1.54f,.29f))return "A starting position is blocked.";
            var cells=new[]{Walkable(0),Walkable(1),Walkable(2)};
            foreach(var p in pieces.Values){
                if(p.root.position.y<-.3f || p.root.position.y>16 || Mathf.Abs(p.root.position.x)>10.6f ||
                   p.root.position.z< -25.2f || p.root.position.z>5.2f)return "Outside the shop: "+p.root.name;
            }
            var checkout=CounterStart;
            var checkoutCell=new Vector2Int(Mathf.RoundToInt(4*checkout.x),Mathf.RoundToInt(4*checkout.z));
            if(!cells[0].Contains(checkoutCell) || Mathf.Abs(checkout.y-1)>.35f ||
                Vector3.Angle(counterRoot.up,Vector3.up)>1 ||
                Vector3.Distance(checkout+Vector3.up*.65f,sheet.transform.position)>3.15f ||
                Physics.RaycastAll(checkout+Vector3.up*.65f,sheet.transform.position-checkout-Vector3.up*.65f,Vector3.Distance(checkout+Vector3.up*.65f,sheet.transform.position)).Any(h=>h.transform!=sheet.transform && !pile.Contains(h.collider.gameObject)))
                return "Keep the counter upright with a clear approach on the sales floor.";
            foreach(int side in new[]{-1,1}){
                float z=side<0?-13.3f:3.4f;
                if(!cells[0].Contains(new Vector2Int(side*33,Mathf.RoundToInt((z+.65f)*4))) ||
                   !cells[1].Contains(new Vector2Int(side*33,Mathf.RoundToInt((z-Run-.65f)*4))))return "Keep both staircase landings clear.";
            }
            if(!cells[1].Contains(new Vector2Int(-9,-66)) || !cells[2].Contains(new Vector2Int(7,-66)))return "Keep the spiral staircase accessible.";
            foreach(string key in new[]{"Bed","Compendium","Register","Letter","Calendar","Shop sign"}){
                int level=key=="Shop sign"?0:2;
                var obj=GameObject.Find(key);
                if(obj==null)return "Missing "+key;
                bool ok=false;
                foreach(var c in cells[level]){
                    Vector3 origin=new Vector3(c.x*.25f,LevelHeight(level)+1.6f,c.y*.25f);
                    var delta=obj.transform.position-origin;
                    if(delta.sqrMagnitude>10)continue;
                    RaycastHit hit;
                    if(Physics.Raycast(origin,delta,out hit,3.2f) && hit.collider.name==key){ok=true;break;}
                }
                if(!ok)return "No route to "+key+".";
            }
            foreach(var pair in items){
                var book=pair.Value.transform;
                int floor=FloorAt(book.position.y);
                if(floor==2)return "Keep subject shelves on the two sales floors.";
                bool ok=false;
                foreach(float d in new[]{1.65f,1.35f,1.95f,1.1f,2.25f}){
                    var stand=book.position+book.forward*d;
                    var c=new Vector2Int(Mathf.RoundToInt(stand.x*4),Mathf.RoundToInt(stand.z*4));
                    if(!cells[floor].Contains(c))continue;
                    Vector3 origin=new Vector3(c.x*.25f,LevelHeight(floor)+1.55f,c.y*.25f);
                    RaycastHit hit;
                    if(Physics.Raycast(origin,book.position-origin,out hit,3.2f) && hit.collider.name==pair.Key){ok=true;break;}
                }
                if(!ok)return "Blocked shelf: "+book.root.name+"   /   "+pair.Key;
            }
            return null;
        }finally{
            foreach(var book in inactive)book.SetActive(false);
            player.enabled=enabled;
        }
    }
    void CheckArchitect(){
        ApplyPlan(originalPlan);ForgetHistory();
        MoveTo(new Vector3(0,1,0),0,0);
        ToggleArchitect();
        SetView(3);SwitchFloor(2);
        var desk=pieces["shop/Writing desk"];
        var center=desk.root.position;
        eyes.transform.position=center+Vector3.up*21;
        Physics.SyncTransforms();
        bool hit=Aim()==desk;
        BeginDrag(desk);desk.root.position+=Vector3.right;EndDrag();
        Rewind(false);
        Debug.Log("Architect selection: "+(hit && desk.root.position==center && eyes.orthographic));
        ToggleArchitect();
        Debug.Log("Architect playtest: "+(!architect && !eyes.orthographic && eyes.transform.parent==transform && player.enabled));
        Debug.Log("Fixed pillars: "+(Enumerable.Range(0,16).All(i=>props.Contains(shelfRoots[i])!=RoundBay(i))));
        bool selected=true;
        foreach(string name in new[]{"Entrance clock","Left tapestry","Right pennant","Moon art","Service counter","Entrance","Left bookcase"}){
            var item=pieces["shop/"+name];
            var pos=item.root.position;
            var direction=pos.z< -10?Vector3.back:Vector3.forward;
            if(name=="Service counter")pos=CounterPoint(new Vector3(0,.65f,2.5f));
            MoveTo(pos-direction*2-Vector3.up*.65f,direction.z<0?180:0,0);
            Physics.SyncTransforms();
            if(Aim()!=item){Debug.LogWarning("Missed "+name);selected=false;}
        }
        Debug.Log("Decor selection: "+selected);
        var pose=new PoseData(counterRoot);
        morning=false;ShowStudent();
        var paperAt=sheet.transform.localPosition;
        var studentAt=pupil.transform.localPosition;
        counterRoot.position+=Vector3.back*7;
        counterRoot.Rotate(0,90,0);
        MoveTo(Vector3.up,0,0);
        bool moved=!NearCounter;
        MoveTo(CounterStart,CounterYaw,0);
        Physics.SyncTransforms();
        var ray=sheet.transform.position-eyes.transform.position;
        bool listReady=Physics.Raycast(eyes.transform.position,ray,out RaycastHit orderHit,3.2f) && orderHit.transform==sheet.transform;
        data.Collect(ShopData.ClassList);
        foreach(var id in data.Required(data.Student))data.Take(id);
        data.Deposit();RefreshPile();
        bool staged=pile.Count>0 && pile.All(p=>p.transform.parent==counterRoot);
        Debug.Log("Counter relocation: "+(moved && NearCounter && listReady && staged && sheet.transform.parent==counterRoot && pupil.transform.parent==counterRoot &&
            sheet.transform.localPosition==paperAt && pupil.transform.localPosition==studentAt));
        data.EmptyHands();RefreshPile();morning=true;ShowStudent();
        pose.Apply(counterRoot);
        MoveTo(Vector3.up,0,0);
        string issue=ValidatePlan();
        Debug.Log("Architect original route: "+(issue==null));
        if(issue!=null)Debug.LogWarning(issue);
        try{
            foreach(var kind in catalogue){
                var p=Construct(kind,"add/test");
                if(p.surfaces.Length==0)throw new InvalidDataException(kind);
                RemovePiece(p);
            }
            Debug.Log("Architect catalogue: True");
            var wall=Construct("Wall","add/test");
            wall.root.position=Vector3.zero;
            Debug.Log("Architect obstruction rejected: "+(ValidatePlan()!=null));
            wall.root.position=new Vector3(5,0,-18);
            pick=wall;Finish(pick,2);
            RotateSelection(1);ResizeSelection(.1f);
            Rewind(false);bool ok=pick.root.localScale==Vector3.one;
            Rewind(true);
            Debug.Log("Architect history: "+(ok && pick.root.localScale.x>1));
            StorePlan(DefaultFile);
            ApplyPlan(originalPlan);
            ApplyPlan(File.ReadAllText(DefaultFile));
            Debug.Log("Architect layout round trip: "+(pieces["add/test"].finish==2 && pieces["add/test"].root.localScale.x>1 && pieces.Count==props.Count+1));
        }finally{
            if(File.Exists(DefaultFile))File.Delete(DefaultFile);
            if(System.IO.Directory.Exists(planRoot))System.IO.Directory.Delete(planRoot);
        }
    }
}
