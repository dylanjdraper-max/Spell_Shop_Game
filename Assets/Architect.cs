using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public partial class Shop
{
    bool architect,grid=true,dragging,isolated,startedFlying;
    int drawer,view,currentFloor,axis=-1,subjectSwap=1;
    float azimuth,tilt,distance,dragX,dragY;
    Vector3 grabOffset,dragOrigin;
    string dragBefore;
    readonly string[] viewNames={"Walk","Fly","Overhead","Plan"};
    readonly string[] floorNames={"Ground","Gallery","Quarters"};
    readonly Vector3[] axes={Vector3.right,Vector3.up,Vector3.forward};
    readonly List<Renderer> cut=new List<Renderer>();
    readonly HashSet<Transform> hidden=new HashSet<Transform>();
    Vector3 lastView;
    Quaternion lastRotation;
    static float LevelHeight(int level){return level==0?0:level==1?Loft:Home;}
    static int FloorAt(float h){return h>=Home-.1f?2:h>=Loft-.1f?1:0;}
    bool CanEdit {get{return pick!=null && !pick.locked;}}
    Ray ViewRay(){return eyes.ViewportPointToRay(new Vector3(.5f,.5f,0));}
    Vector3 Snap(Vector3 p){
        if(!grid)return p;
        p.x=Mathf.Round(p.x*4)/4;p.z=Mathf.Round(p.z*4)/4;return p;
    }
    void ClearCut(){
        foreach(var r in cut)if(r!=null)r.enabled=true;
        cut.Clear();hidden.Clear();
    }
    void RefreshCut(){
        ClearCut();
        if(!architect || !isolated)return;
        foreach(var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None)){
            if(!r.enabled)continue;
            var b=r.bounds;
            float y=b.center.y;
            var root=r.transform.root;
            if(props.Contains(root))y=root.position.y;
            else if(r.name=="Floor")y=b.max.y;
            else if(b.size.y>2.8f && b.min.y>LevelHeight(currentFloor)+2.9f)y=Home+5;
            if(r.name!="Ceiling" && FloorAt(y)==currentFloor && y<LevelHeight(currentFloor)+(currentFloor==0?6.1f:3.65f))continue;
            r.enabled=false;cut.Add(r);hidden.Add(r.transform);
        }
    }
    void SetView(int next){
        var cam=eyes.transform;
        if(view<2 && next>=2){lastView=cam.position;lastRotation=cam.rotation;}
        if(view>=2 && next<2){cam.position=lastView;cam.rotation=lastRotation;}
        view=next;eyes.orthographic=view==3;
        if(view>=2){
            cam.position=new Vector3(0,LevelHeight(currentFloor)+23,-10);
            cam.rotation=Quaternion.Euler(90,0,0);
            eyes.orthographicSize=16;isolated=true;
        }else{
            isolated=false;
            if(view==0){cam.position=transform.position+Vector3.up*.65f;cam.rotation=Quaternion.Euler(pitch,yaw,0);}
            azimuth=cam.eulerAngles.y;tilt=Mathf.DeltaAngle(0,cam.eulerAngles.x);
        }
        player.enabled=view==0;
        RefreshCut();
    }
    void ToggleArchitect(){
        if(!architect){
            architect=true;startedFlying=flying;flying=false;target="";FocusBook();
            eyes.transform.SetParent(null,true);
            currentFloor=FloorAt(transform.position.y);
            drawer=0;axis=-1;Pointer(false);SetView(startedFlying?1:0);
            statusLine="Click an object to select. Tab opens the design desk.";
        }else{
            EndDrag();ClearCut();architect=false;drawer=0;isolated=false;view=0;
            eyes.orthographic=false;eyes.transform.SetParent(transform,false);
            eyes.transform.localPosition=Vector3.up*.65f;
            MoveTo(transform.position,yaw,pitch);
            Pointer(false);flying=startedFlying;player.enabled=!flying;
            Physics.SyncTransforms();
            if(!flying && Physics.OverlapSphere(transform.position,.24f).Any(c=>c!=player))ReturnToFloor(new Vector3(0,1,0),0);
        }
    }
    Piece Aim(){
        var ray=ViewRay();
        Piece closest=null;float reach=80;
        foreach(var hit in Physics.RaycastAll(ray,80).OrderBy(h=>h.distance)){
            if(hit.collider==player || hidden.Contains(hit.transform))continue;
            var root=hit.transform.root;
            var found=pieces.Values.FirstOrDefault(o=>o.root==root);
            if(found!=null || !isolated || FloorAt(hit.point.y)==currentFloor){closest=found;reach=hit.distance;break;}
        }
        // Visible trim and wall art have no gameplay collider. Intersect their local geometry bounds.
        foreach(var piece in pieces.Values){
            if(!piece.BuiltIn || piece.id.StartsWith("subject/"))continue;
            foreach(var r in piece.surfaces){
                if(!r.enabled || !r.gameObject.activeInHierarchy)continue;
                float d;
                if(!r.bounds.IntersectRay(ray,out d) || d>=reach)continue;
                var t=r.transform;
                var local=new Ray(t.InverseTransformPoint(ray.origin),t.InverseTransformVector(ray.direction));
                if(!r.localBounds.IntersectRay(local,out d)) continue;
                float depth=Vector3.Distance(ray.origin,t.TransformPoint(local.GetPoint(d)));
                if(depth<reach){reach=depth;closest=piece;}
            }
        }
        if(!dragging)distance=reach;
        return closest;
    }
    void BeginDrag(Piece obj){
        pick=obj;if(!CanEdit)return;
        statusLine="Drag across the floor. Choose Y to lift. Esc cancels.";
        dragging=true;dragOrigin=pick.root.position;dragBefore=CapturePlan();
        grabOffset=dragOrigin-ViewRay().GetPoint(distance);dragX=dragY=0;
    }
    void EndDrag(bool cancel=false){
        if(!dragging)return;
        if(cancel)pick.root.position=dragOrigin;
        else if((pick.root.position-dragOrigin).sqrMagnitude>.000001f)Remember(dragBefore);
        dragging=false;dragBefore=null;
        Physics.SyncTransforms();
    }
    void ChangeAxis(int index){axis=axis==index?-1:index;}
    void RotateSelection(int signum){
        if(!CanEdit)return;
        Remember();pick.root.Rotate(axes[axis<0?1:axis],signum*(grid?15:5),Space.World);
    }
    void ResizeSelection(float amount){
        if(!CanEdit)return;
        Remember();var t=pick.root;
        t.localScale=Vector3.Max(Vector3.one*.2f,Vector3.Min(Vector3.one*8,t.localScale+(axis<0?Vector3.one:axes[axis])*amount));
    }
    void Duplicate(){
        if(!CanEdit)return;
        if(!pick.BuiltIn){AddObject(pick.kind,pick);return;}
        string kind=pick.root.name.Contains("lamp")?"Lantern":pick.root.name.Contains("chandelier")?"Chandelier":
            pick.root.name.Contains("rug") || pick.root.name.Contains("runner")?"Rug":
            pick.root.name.Contains("art") || pick.root.name.Contains("tapestry") || pick.root.name.Contains("pennant")?"Painting":
            pick.root==counterRoot?"Counter":pick.root.name=="Writing desk"?"Desk":pick.root.name=="Bedstead"?"Bed":pick.root.name=="Entrance clock"?"Clock":pick.root.name=="Entrance"?"Archway":"Bookcase";
        AddObject(kind,pick);statusLine="Made a decorative copy. Stock and actions stay on the original.";
    }
    void DeleteSelection(){
        if(!CanEdit)return;
        if(pick.BuiltIn){statusLine="Required fixture. Move it or reset its position.";return;}
        Remember();RemovePiece(pick);
    }
    void OpenDrawer(int tab){
        EndDrag();drawer=tab;Pointer(tab!=0);if(tab==3)ListPlans();
    }
    bool ArchitectInput(){
        if(!development || choosing || paused || confirmNew || data==null || data.Practicing || page!=null)return false;
        bool ctrl=Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl);
        bool shift=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
        if(Input.GetKeyDown(KeyCode.F2)){panel=false;ToggleArchitect();return true;}
        if(!architect)return false;
        bool esc=Input.GetKeyDown(KeyCode.Escape);
        if(Input.GetKeyDown(KeyCode.Tab) || (esc && drawer!=0)){OpenDrawer(drawer==0?1:0);return true;}
        if(ctrl && Input.GetKeyDown(KeyCode.S)){EndDrag();PlanFile("Save");return true;}
        if(drawer!=0)return true;
        if(esc){if(dragging)EndDrag(true);else if(pick!=null)pick=null;else ToggleArchitect();return true;}
        if(Input.GetMouseButtonDown(1)){OpenDrawer(1);return true;}
        if(Cursor.lockState!=CursorLockMode.Locked){if(Input.GetMouseButtonDown(0))Pointer(false);return true;}
        float mx=Input.GetAxis("Mouse X"),my=Input.GetAxis("Mouse Y"),wheel=Input.mouseScrollDelta.y;
        if(Input.GetMouseButtonDown(0)){
            var obj=Aim();
            if(obj!=null)BeginDrag(obj);else pick=null;
        }
        if(dragging){
            if(!Input.GetMouseButton(0)){EndDrag();return true;}
            dragX+=mx;dragY+=my;
            float rate=(shift?.012f:.045f)*Mathf.Clamp(distance/4,.6f,3);
            var cam=eyes.transform;
            var delta=(cam.right*dragX+cam.up*dragY)*rate;
            if(axis<0 && view<2){
                Vector3 flat=Vector3.ProjectOnPlane(cam.forward,Vector3.up).normalized;
                delta=(cam.right*dragX+flat*dragY)*rate;
            }
            if(axis>=0){
                var a=axes[axis];
                float dx=Vector3.Dot(cam.right,a),dy=Vector3.Dot(cam.up,a);
                delta=a*((Mathf.Abs(dx)+Mathf.Abs(dy)<.2f?dragY:dx*dragX+dy*dragY)*rate);
            }
            grabOffset+=wheel*(axis<0?Vector3.ProjectOnPlane(cam.forward,Vector3.up).normalized:axes[axis])*.25f;
            var dest=ViewRay().GetPoint(distance)+grabOffset+delta;
            if(grid){dest=dragOrigin+Snap(dest-dragOrigin);dest.y=dragOrigin.y+Mathf.Round((dest.y-dragOrigin.y)*4)*.25f;}
            pick.root.position=dest;
            return true;
        }
        if(ctrl){
            if(Input.GetKeyDown(KeyCode.Z))Rewind(shift);
            if(Input.GetKeyDown(KeyCode.Y))Rewind(true);
            if(Input.GetKeyDown(KeyCode.D))Duplicate();
            return true;
        }
        if(Input.GetKeyDown(KeyCode.X))ChangeAxis(0);
        if(Input.GetKeyDown(KeyCode.Y))ChangeAxis(1);
        if(Input.GetKeyDown(KeyCode.Z))ChangeAxis(2);
        if(Input.GetKeyDown(KeyCode.G))grid=!grid;
        if(Input.GetKeyDown(KeyCode.R))RotateSelection(shift?-1:1);
        if(Input.GetKeyDown(KeyCode.Equals))ResizeSelection(.1f);
        if(Input.GetKeyDown(KeyCode.Minus))ResizeSelection(-.1f);
        if(Input.GetKeyDown(KeyCode.Delete))DeleteSelection();
        if(Input.GetKeyDown(KeyCode.V))SetView((view+1)%4);
        if(Input.GetKeyDown(KeyCode.I)){isolated=!isolated;RefreshCut();}
        for(int i=0;i<3;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))SwitchFloor(i);
        var eye=eyes.transform;
        float speed=(shift?10:4)*Mathf.Min(.05f,Time.deltaTime);
        float h=Input.GetAxisRaw("Horizontal"),v=Input.GetAxisRaw("Vertical");
        if(view<2){
            azimuth+=mx*2;tilt=Mathf.Clamp(tilt-my*2,-89,89);
            eye.rotation=Quaternion.Euler(tilt,azimuth,0);
            if(view==0){
                yaw=azimuth;pitch=tilt;transform.rotation=Quaternion.Euler(0,yaw,0);
                Walk(transform.TransformDirection(Vector3.ClampMagnitude(new Vector3(h,0,v),1))*(shift?5.7f:3.4f));
                eye.position=transform.position+Vector3.up*.65f;
                currentFloor=FloorAt(transform.position.y);
            }else eye.position+=(eye.right*h+eye.forward*v+Vector3.up*((Input.GetKey(KeyCode.E)?1:0)-(Input.GetKey(KeyCode.Q)?1:0)))*speed;
        }else{
            eye.position+=new Vector3(h,0,v)*speed;
            if(view==3)eyes.orthographicSize=Mathf.Clamp(eyes.orthographicSize-wheel,2,32);
            else {var pos=eye.position;pos.y=LevelHeight(currentFloor)+Mathf.Clamp(pos.y-LevelHeight(currentFloor)-wheel,4,42);eye.position=pos;}
        }

        if(wheel!=0 && view<2 && CanEdit){Remember();pick.root.position+=(axis<0?eye.forward:axes[axis])*wheel*.25f;}

        return true;
    }
    void SwitchFloor(int level){
        currentFloor=level;isolated=true;
        if(view<2){
            if(view==0)SetView(1);
            isolated=true;eyes.transform.position=level==0?new Vector3(0,2,0):level==1?new Vector3(0,Loft+2,-15):bedside+Vector3.up*.65f;
        }else SetView(view);
        RefreshCut();
    }
}
