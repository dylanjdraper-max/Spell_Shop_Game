using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public partial class Shop
{
    [System.Serializable] class Placement {
        public string id,kind;
        public int finish;
        public bool locked;
        public PoseData pose;
    }
    [System.Serializable] class FloorPlan {
        public int version=2;
        public Placement[] pieces;
    }
    class Piece {
        public Transform root;
        public string id,kind;
        public bool locked;
        public int finish;
        public Material[] original;
        public Renderer[] surfaces;
        public bool BuiltIn {get{return kind=="Fixture";}}
        public Bounds Box {
            get {
                var box=new Bounds(root.position,Vector3.zero);
                foreach(var r in surfaces) if(r!=null) box.Encapsulate(r.bounds);
                return box;
            }
        }
    }
    readonly Dictionary<string,Piece> pieces=new Dictionary<string,Piece>();
    readonly List<string> history=new List<string>(), future=new List<string>();
    readonly string[] finishesList={"Original","Walnut","Honey oak","Verdigris","Oxblood","Limestone","Midnight","Brass"};
    readonly string[] tints={"",trim,oak,teal,"89374A","D0BB94","263950",gold};
    string originalPlan, designName="Workshop", statusLine="Aim at furniture and click to select.";
    string planRoot;
    Piece pick;
    Piece Track(Transform t,string id,string kind){
        var surfaces=t.GetComponentsInChildren<Renderer>(true).Where(r=>!items.ContainsKey(r.name) && r.name!="Sealed").ToArray();
        var piece=new Piece{root=t,id=id,kind=kind,surfaces=surfaces,original=surfaces.Select(r=>r.sharedMaterial).ToArray()};
        pieces.Add(id,piece);
        return piece;
    }
    Material Surface(string tint){
        if(!finishes.ContainsKey(tint)) finishes[tint]=new Material(surface){color=Paint(tint)};
        return finishes[tint];
    }
    void Finish(Piece obj,int index){
        obj.finish=index;
        for(int i=0;i<obj.surfaces.Length;i++){
            var before=obj.original[i];
            if(before==null || before.color.a<.5f || before==Surface(gold)) continue;
            obj.surfaces[i].sharedMaterial=index==0?before:Surface(tints[index]);
        }
    }
    void InitPlan(){
        foreach(var t in props){
            int bay=System.Array.IndexOf(shelfRoots,t);
            Track(t,bay<0?"shop/"+t.name:"subject/"+bay,"Fixture");
        }
        originalPlan=CapturePlan();
        planRoot=preview?probePath+".plans":Path.Combine(Application.isEditor?Application.persistentDataPath:Path.GetDirectoryName(Application.dataPath),"Layouts");
        if(!preview && File.Exists(DefaultFile)){
            try{ApplyPlan(File.ReadAllText(DefaultFile));statusLine="Loaded approved layout.";}
            catch(System.Exception e){ApplyPlan(originalPlan);statusLine="Default unavailable. Using original.";Debug.LogWarning(e.Message);}
        }
    }
    string DefaultFile {get{return Path.Combine(planRoot,"_Default.json");}}
    string CapturePlan(){
        return JsonUtility.ToJson(new FloorPlan{pieces=pieces.Values.OrderBy(p=>p.id).Select(p=>new Placement{
            id=p.id,kind=p.kind,finish=p.finish,locked=p.locked,pose=new PoseData(p.root)}).ToArray()},true);
    }
    void RemovePiece(Piece obj){
        if(obj.BuiltIn) return;
        pieces.Remove(obj.id);obj.root.gameObject.SetActive(false);Destroy(obj.root.gameObject);
        if(pick==obj)pick=null;
    }
    void ApplyPlan(string json){
        var plan=JsonUtility.FromJson<FloorPlan>(json);
        var ids=new HashSet<string>();
        if(plan!=null && plan.version==1 && plan.pieces!=null){
            var legacy=plan.pieces.Where(p=>p!=null && (p.kind!="Fixture" || pieces.ContainsKey(p.id))).ToList();
            var defaults=JsonUtility.FromJson<FloorPlan>(originalPlan);
            legacy.AddRange(defaults.pieces.Where(p=>!legacy.Any(old=>old.id==p.id)));
            plan.pieces=legacy.ToArray();plan.version=2;
        }
        if(plan==null || plan.version!=2 || plan.pieces==null || plan.pieces.Length>props.Count+500) throw new InvalidDataException("Wrong layout version or size.");
        foreach(var part in plan.pieces){
            if(part==null || part.pose==null || string.IsNullOrEmpty(part.id) || !ids.Add(part.id) ||
              part.finish<0 || part.finish>=tints.Length || !(part.pose.pos.magnitude<200 && part.pose.angle.magnitude<1000 &&
              part.pose.size.magnitude<40 && Mathf.Min(part.pose.size.x,part.pose.size.y,part.pose.size.z)>=.05f) ||
              (part.kind=="Fixture"? !pieces.ContainsKey(part.id) || !pieces[part.id].BuiltIn :
              !part.id.StartsWith("add/") || !catalogue.Contains(part.kind)))throw new InvalidDataException("Invalid layout object.");
        }
        if(pieces.Values.Any(p=>p.BuiltIn && !ids.Contains(p.id)))throw new InvalidDataException("Missing shop fixture.");
        string selectedId=pick==null?null:pick.id;
        foreach(var p in pieces.Values.Where(p=>!p.BuiltIn).ToArray())RemovePiece(p);
        foreach(var part in plan.pieces){
            var p=part.kind=="Fixture"?pieces[part.id]:Construct(part.kind,part.id);
            part.pose.Apply(p.root);p.locked=part.locked;Finish(p,part.finish);
        }
        pick=null;
        if(selectedId!=null)pieces.TryGetValue(selectedId,out pick);
        Physics.SyncTransforms();
        RefreshCut();
    }
    void Remember(string before=null){
        history.Add(before??CapturePlan());if(history.Count>48)history.RemoveAt(0);
        future.Clear();
    }
    void ForgetHistory(){history.Clear();future.Clear();pick=null;}
    void Rewind(bool redo){
        var src=redo?future:history;
        if(src.Count==0){statusLine="No more changes.";return;}
        var dst=redo?history:future;
        dst.Add(CapturePlan());ApplyPlan(src[src.Count-1]);src.RemoveAt(src.Count-1);
        statusLine=redo?"Redone.":"Undone.";
    }
    string CleanName(){
        var name=new string(designName.Where(c=>char.IsLetterOrDigit(c)||c=='-'||c==' ').ToArray()).Trim();
        if(name.Length==0)throw new InvalidDataException("Give your layout a name.");
        return name;
    }
    void StorePlan(string path){
        System.IO.Directory.CreateDirectory(planRoot);
        File.WriteAllText(path+".tmp",CapturePlan());
        if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
        else File.Move(path+".tmp",path);
    }
    void PlanFile(string action){
        try{
            if(action=="Save"){
                designName=CleanName();StorePlan(Path.Combine(planRoot,designName+".json"));
                statusLine="Saved "+designName+".json in Layouts.";ListPlans();return;
            }
            if(action=="Check" || action=="Approve"){
                var reason=ValidatePlan();
                if(reason!=null){statusLine=reason;return;}
                if(action=="Check"){statusLine="Routes and shelf access passed.";return;}
                StorePlan(DefaultFile);statusLine="Approved for Campaign and Development on next load.";return;
            }
            string json=action=="Original"?originalPlan:File.ReadAllText(action=="Default"?DefaultFile:Path.Combine(planRoot,CleanName()+".json"));
            string before=CapturePlan();ApplyPlan(json);Remember(before);
            statusLine="Loaded "+(action=="Load"?designName:action)+".";
        }catch(System.Exception e){statusLine="Layout unavailable. "+e.Message;}
    }
    string[] planNames=new string[0];
    int planPage;
    void ListPlans(){
        planNames=System.IO.Directory.Exists(planRoot)?System.IO.Directory.GetFiles(planRoot,"*.json").Select(Path.GetFileNameWithoutExtension)
            .Where(n=>n!="_Default").OrderBy(n=>n).ToArray():new string[0];
        planPage=0;
    }
}
