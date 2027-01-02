using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public partial class Shop
{
    bool flying, inspect;
    int toolTab,term,studentIndex,quantity,subjectIndex,slot,objectIndex;
    string feedback="F1 returns to play. Press F2 there to design the shop.";
    readonly List<Transform> props=new List<Transform>();
    PoseData[] originals;
    [System.Serializable] class PoseData {
        public Vector3 pos,angle,size;
        public PoseData(Transform t){pos=t.position;angle=t.eulerAngles;size=t.localScale;}
        public void Apply(Transform t){t.position=pos;t.eulerAngles=angle;t.localScale=size;}
    }
    [System.Serializable] class Scenario {
        public int version=1,served,amount,pennant;
        public bool closing,prep,flight;
        public string draft;
        public string[] locked,order,sold;
        public Vector3 location;
        public float yaw,pitch;
        public PoseData[] layout;
        public string design;
    }

    void IndexObjects(){
        foreach(var root in gameObject.scene.GetRootGameObjects()){
            var bay=System.Array.IndexOf(shelfRoots,root.transform);
            if(bay>=0 && RoundBay(bay))continue;
            if(decor.Contains(root.transform) || root.name=="Entrance" || root.name=="Library" || root.name=="Writing desk" ||
               root.name=="Bedstead" || root.name=="Entrance clock" || data.Subjects.Contains(root.name)){
                var t=root.transform;
                var children=t.Cast<Transform>().ToArray();
                if(children.Length==0) continue;
                var bounds=new Bounds(children[0].position,Vector3.zero);
                foreach(var child in children) bounds.Encapsulate(child.position);
                foreach(var child in children) child.SetParent(null,true);
                t.position=bounds.center;
                foreach(var child in children) child.SetParent(t,true);
                if(t==counterRoot)counterPivot=t.position;
                props.Add(t);
            }
        }
        originals=Layout();
    }
    PoseData[] Layout(){return props.Select(t=>new PoseData(t)).ToArray();}
    void ReturnToFloor(Vector3 p,float heading,float tilt=0){
        flying=false; MoveTo(p,heading,tilt);
    }
    void Fly(bool on){
        flying=on; player.enabled=false; vertical=0; walking=Vector3.zero;
        if(!on && (transform.position.y<0 || Physics.CheckSphere(transform.position,.23f) || !Physics.Raycast(transform.position,Vector3.down,20)))
            ReturnToFloor(new Vector3(0,1,0),0);
        player.enabled=!on;
    }
    ShopData TestData(int visit,bool closing,IEnumerable<string> locked){
        var d=new ShopData(Application.streamingAssetsPath,visit,closing){Development=true};
        d.LockedSubjects.UnionWith(locked);
        return d;
    }
    void ReplaceVisit(ShopData next,bool prep){
        data=next; morning=prep;
        copied.Clear();crossed.Clear();notes=new string[0];referencePage=clipboardPage=selected=0;
        record=volume=0;page=null;
        SyncStock();ShowStudent();until=0;
    }
    void Spawn(bool random){
        if(random) studentIndex=Random.Range(0,9);
        var next=TestData(term*9+studentIndex,false,data.LockedSubjects);
        var required=next.Required(next.Student);
        if(quantity>0){
            var extra=next.Books.Where(id=>!next.Owned(id) && id!=next.Student[6]);
            next.TestOrder=required.Concat(extra).Distinct().Where(next.Unlocked).Take(quantity).ToArray();
            if(next.TestOrder.Length!=quantity){feedback="Unlock more subjects for that many books.";return;}
        }
        ReplaceVisit(next,false);
        ReturnToFloor(CounterStart,CounterYaw,14);
        feedback="Generated "+data.Student[0]+"   /   "+data.Required(data.Student).Count+" books. F1 to play.";
    }
    void AdvancePhase(){
        if(Preparing){morning=false;ShowStudent();ReturnToFloor(CounterStart,CounterYaw,14);}
        else if(data.Closing || data.Done){
            ReplaceVisit(TestData(data.Done?0:data.Served,false,data.LockedSubjects),true);
            ReturnToFloor(bedside,-64,11);
        }else{
            ReplaceVisit(TestData(data.Served+3-data.Served%3,true,data.LockedSubjects),false);
            ReturnToFloor(bedside,-64,11);
        }
        feedback="Now "+(Preparing?"morning":data.Closing?"evening":"open")+"   /   Day "+data.Day;
    }
    readonly string probePath=Path.Combine(Path.GetTempPath(),"Shop-"+System.Guid.NewGuid()+".json");
    string ScenarioPath {get{return preview?probePath:Path.Combine(Application.isEditor?Application.persistentDataPath:Path.GetDirectoryName(Application.dataPath),"Scenarios","Test-"+(slot+1)+".json");}}
    void ScenarioFile(bool write){
        try{
            string path=ScenarioPath;
            if(write){
                var file=new Scenario{pennant=save.Pennant,served=data.Served,closing=data.Closing,prep=morning,amount=quantity,
                    sold=data.TodayCopies(),order=data.TestOrder,locked=data.LockedSubjects.ToArray(),location=transform.position,yaw=yaw,pitch=pitch,
                    design=CapturePlan(),layout=Layout(),flight=flying,draft=data.Closing || data.Done?"":data.Snapshot(copied,crossed)};
                System.IO.Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path+".tmp",JsonUtility.ToJson(file,true));
                if(File.Exists(path)) File.Replace(path+".tmp",path,path+".bak");
                else File.Move(path+".tmp",path);
            }else{
                if(!File.Exists(path)){feedback="That scenario slot is empty.";return;}
                var file=JsonUtility.FromJson<Scenario>(File.ReadAllText(path));
                if(file.pennant<0 || file.pennant>6 || file.version!=1 || (file.layout.Length!=props.Count && string.IsNullOrEmpty(file.design)) || file.served<0 || file.served>ShopData.VisitCount ||
                   file.layout.Any(p=>p==null) || file.amount<0 || file.amount>12) throw new InvalidDataException();
                var next=TestData(file.served,file.closing,file.locked);
                if(file.sold!=null) next.RestoreCopies(file.sold);
                if(file.order!=null && file.order.Length>0) next.TestOrder=file.order;
                var c=new HashSet<string>();var x=new HashSet<string>();
                if(!string.IsNullOrEmpty(file.draft) && !next.Restore(file.draft,c,x)) throw new InvalidDataException();
                save.Pennant=file.pennant; DisplayAward();
                ReplaceVisit(next,file.prep);
                copied.UnionWith(c);crossed.UnionWith(x);
                if(!data.Done) notes=data.Checklist(copied);
                if(!string.IsNullOrEmpty(file.design)) ApplyPlan(file.design);
                else {ApplyPlan(originalPlan);for(int i=0;i<props.Count;i++) file.layout[i].Apply(props[i]);}
                ForgetHistory();
                ReturnToFloor(file.location,file.yaw,file.pitch);
                if(file.flight) Fly(true);
                quantity=file.amount;term=Mathf.Min(5,data.Served/9);studentIndex=data.Served%9;
            }
            feedback="Scenario "+(slot+1)+(write?" saved.":" loaded.");
        }catch(System.Exception e){feedback="Scenario unavailable. "+e.Message;Debug.LogWarning(feedback);}
    }
    void DevHud(float mid,float bottom){
        Fill(14,bottom-205,240,34,ink);
        Text(14,bottom-205,240,34,"F1 Tools    F2 Architect"+(flying?"   /   FLY":""),14,amber,true);
        if(!inspect) return;
        RaycastHit hit;
        string info="Player   "+transform.position.ToString("F2");
        if(Physics.Raycast(eyes.transform.position,eyes.transform.forward,out hit,100)){
            var t=hit.transform;int idx=props.IndexOf(t.root);
            info+="\n"+t.name+"   #"+t.GetInstanceID()+"   "+t.position.ToString("F2");
            if(idx>=0){objectIndex=idx;info+="\nEdit   "+t.root.name;}
        }
        Fill(14,125,407,110,ink);Text(26,125,382,110,info,15,cream,true,true);
    }
    void TestList(float mid,float bottom){
        Fill(mid-385,bottom/2-273,770,546,ink);
        Text(mid-370,bottom/2-255,740,50,"Test requisition    /    "+data.Student[0],24,amber,true);
        Text(mid-345,bottom/2-192,690,396,string.Join("\n",data.TestOrder.Select(id=>data.Stock[id][1])),18,cream,false,true);
        Text(mid-370,bottom/2+208,740,41,"E   Close     /     Q   Test list",16,amber,true);
    }
    void DevPanel(float mid,float bottom){
        float left=mid-502,top=bottom/2-315;
        Fill(left-2,top-2,1008,634,gold);Fill(left,top,1004,630,ink);
        Text(left+30,top+12,944,44,"DEVELOPMENT     /     Day "+data.Day+"    /    "+(Preparing?"Morning":data.Closing?"Evening":data.Done?"Complete":data.Student[0]),20,amber,true,true);
        string[] tabs={"Students","Shop","Travel","Objects","Scenarios"};
        for(int i=0;i<tabs.Length;i++) if(Button(left+30+i*190,top+64,184,44,tabs[i],toolTab==i)) toolTab=i;
        float x=left+30,y=top+129;
        int Pick(int v,int n,string label,int row){
            float line=y+row*59;
            if(Button(x,line,56,46,"<")) v=(v+n-1)%n;
            Text(x+60,line,338,46,label,16,cream,true);
            if(Button(x+400,line,56,46,">")) v=(v+1)%n;
            return v;
        }
        bool Action(int row,string label,bool active=false){return Button(x,y+row*59,456,46,label,active);}
        if(toolTab==0){
            term=Pick(term,6,"Year "+(term/2+1)+(term%2==0?"   /   Fall":"   /   Spring"),0);
            studentIndex=Pick(studentIndex,9,data.Students[term*9+studentIndex][0],1);
            quantity=Pick(quantity,13,quantity==0?"Authored difficulty":"Test order   /   "+quantity+" books",2);
            if(Action(3,"Generate selected student",true)) Spawn(false);
            if(Action(4,"Generate random student")) Spawn(true);
            Text(x,y+300,456,86,"Generating replaces the active visit. A fixed size creates a direct test list. Authored orders use the regular academic guide.",15);
            Text(x+490,y,450,42,"CURRENT ANSWER KEY",16,amber,true,true);
            if(!data.Done && !AtDesk){
                int row=0;
                foreach(var id in data.Required(data.Student))
                    Text(x+490,y+47+row++*28,450,28,(data.Unlocked(id)?"":"LOCKED   ")+id+"   "+data.Stock[id][1],14,data.Unlocked(id)?cream:amber,false,true);
            }else Text(x+490,y+55,444,50,"Generate a student to see the order.",16);
        }else if(toolTab==1){
            subjectIndex=Pick(subjectIndex,data.Subjects.Count,data.Subjects[subjectIndex],0);
            var subject=data.Subjects[subjectIndex];
            bool locked=data.LockedSubjects.Contains(subject);
            if(Action(1,locked?"Unlock subject":"Lock subject",locked)){
                if(locked) data.LockedSubjects.Remove(subject);
                else if(data.Bag.Concat(data.Counter).Any(id=>data.Stock[id][2]==subject)) feedback="Return carried or staged copies before locking.";
                else data.LockedSubjects.Add(subject);
                SyncStock();
            }
            if(Action(2,"Unlock every subject")){data.LockedSubjects.Clear();SyncStock();}
            if(Action(3,"Replenish shelves and return all books")){data.EmptyHands();data.Restock();SyncStock();ShowStudent();feedback="Stock restored. Collect the list again.";}
            if(Action(4,"Clear inventory and counter")){data.EmptyHands();SyncStock();ShowStudent();feedback="Hands and counter cleared.";}
            if(Action(5,"Advance phase   /   skip remaining visits")) AdvancePhase();
            Text(x+492,y,442,390,"Unlocked   /   "+data.Books.Count(data.Unlocked)+" of "+data.Books.Count+" volumes\n\nLocked subjects\n"+string.Join("\n",data.LockedSubjects)+"\n\nLocked books can block an order. Check the answer key before testing.",16,cream,false,true);
        }else if(toolTab==2){
            if(Action(0,"Ground floor   /   counter")) ReturnToFloor(CounterStart,CounterYaw,14);
            if(Action(1,"Ground floor   /   entrance")) ReturnToFloor(sign.transform.position+sign.transform.parent.forward*1.9f-Vector3.up*.64f,sign.transform.parent.eulerAngles.y+180);
            if(Action(2,"Upper gallery   /   spiral stairs")) ReturnToFloor(new Vector3(-2.7f,Loft+1,Well+1.4f),90);
            if(Action(3,"Merchant's quarters")) ReturnToFloor(bedside,-64,11);
            if(Action(4,flying?"Land and restore collision":"Fly through walls",flying)) Fly(!flying);
            if(Action(5,"Inspect object IDs and coordinates",inspect)) inspect=!inspect;
            Text(x+505,y,412,340,"Flight controls\n\nWASD   Move\nSpace   Rise\nCtrl   Descend\nShift   Accelerate\n\nWith inspection on, aim at a furnishing and open Objects to edit it.",18,cream,false,true);
        }else if(toolTab==3){
            if(props.Count>0){
                objectIndex=Pick(objectIndex,props.Count,(objectIndex+1)+"   /   "+props[objectIndex].name,0);
                var t=props[objectIndex];
                for(int j=0;j<3;j++){
                    float row=y+65+j*82;
                    Vector3 axis=j==0?Vector3.right:j==1?Vector3.up:Vector3.forward;
                    Text(x,row,44,46,"XYZ"[j].ToString(),18,amber,true);
                    for(int k=0;k<3;k++) foreach(int side in new[]{-1,1}){
                        string action=new[]{"Move","Rotate","Size"}[k];
                        if(Button(x+55+k*295+(side+1)*70,row,134,46,action+(side>0?" +":" -"))){
                            Remember();
                            if(k==0)t.position+=axis*side*.2f;
                            if(k==1)t.Rotate(axis,side*15,Space.World);
                            if(k==2)t.localScale=Vector3.Max(Vector3.one*.2f,Vector3.Min(Vector3.one*4,t.localScale+axis*side*.1f));
                        }
                    }
                }
                Text(x+477,y,460,50,"Position   "+t.position.ToString("F2"),16);
                if(Action(6,"Reset selected object")){Remember(); originals[objectIndex].Apply(t);}
                Text(x,y+297,943,49,"Rotation  "+t.eulerAngles.ToString("F0")+"     /     Scale  "+t.localScale.ToString("F1"),16);
            }
        }else{
            slot=Pick(slot,5,"Scenario "+(slot+1),0);
            if(Action(1,"Save current scenario",true)) ScenarioFile(true);
            if(Action(2,"Load scenario")) ScenarioFile(false);
            Text(x+490,y,434,270,(File.Exists(ScenarioPath)?"Saved   /   "+File.GetLastWriteTime(ScenarioPath).ToString():"Empty slot")+"\n\nSaves the active visit, inventory, subject locks, location and layout. Saving replaces this slot. Loading replaces the current session. Campaign progress stays separate.",17,cream,false,true);
        }
        Fill(x,top+550,944,1,gold);
        Text(x,top+559,724,56,feedback,16,amber,true,true);
        if(Button(x+734,top+566,210,43,"F1   Return to play",true)){panel=false;Pointer(false);}
    }
}
