using UnityEngine;
using System.Linq;

public partial class Shop
{
    string search="";
    int catPage;
    void Edge(Vector3 a,Vector3 b,string color,float scale,float width=2){
        var p=eyes.WorldToScreenPoint(a);var q=eyes.WorldToScreenPoint(b);
        if(p.z<=0 || q.z<=0)return;
        var first=new Vector2(p.x,Screen.height-p.y)/scale;
        var d=new Vector2(q.x-p.x,p.y-q.y)/scale;
        var original=GUI.matrix;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,first);
        Fill(first.x,first.y,d.magnitude,width,color);
        GUI.matrix=original;
    }
    void Outline(Piece p,float scale){
        var b=p.Box;
        var points=new Vector3[8];
        for(int i=0;i<8;i++)points[i]=b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));
        for(int j=0;j<3;j++){
            for(int i=0;i<8;i++)if((i&(1<<j))==0)Edge(points[i],points[i|(1<<j)],p.locked?"BAC4BF":gold,scale);
            Edge(b.center,b.center+axes[j]*1.3f,new[]{"F48176","89E1AF","88C8FF"}[j],scale,j==axis?6:3);
        }
        for(int i=0;i<32;i++){
            float a=i*Mathf.PI/16,c=a+Mathf.PI/16;
            Edge(b.center+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*.73f,b.center+new Vector3(Mathf.Cos(c),0,Mathf.Sin(c))*.73f,amber,scale,1);
        }
    }
    void Handles(float scale,float right){
        if(!CanEdit || drawer!=1)return;
        Vector3 center=pick.Box.center;
        for(int j=0;j<4;j++){
            Vector3 pt=eyes.WorldToScreenPoint(center+(j==3?Vector3.left*.73f:axes[j]*1.3f));
            float x=pt.x/scale-18,y=(Screen.height-pt.y)/scale-18;
            if(pt.z<=0 || x>right-42 || y<75)continue;
            if(Button(x,y,36,36,"XYZR"[j].ToString(),j==axis)){
                if(j==3)RotateSelection(1);else ChangeAxis(j);
            }
        }
    }
    void ArchitectGUI(float mid,float bottom){
        float scale=Screen.width/(2*mid);
        if(pick!=null && Event.current.type==EventType.Repaint)Outline(pick,scale);
        Fill(18,17,mid*2-36,54,ink);Fill(18,17,5,54,gold);
        Text(36,17,285,54,"ARCHITECT    /    "+viewNames[view],19,amber,true,true);
        Text(320,17,mid*2-630,54,floorNames[currentFloor]+(isolated?" only":"")+"      /      "+(grid?"Grid  0.25":"Free")+"      /      "+(axis<0?"All axes":"XYZ"[axis]+" axis"),16,cream,true);
        Text(mid*2-301,17,282,54,"F2    Playtest     /     Tab    Tools",16,cream,true);
        Fill(mid-7,bottom/2-1,14,2,cream);Fill(mid-1,bottom/2-7,2,14,cream);
        if(drawer==0){
            Fill(18,bottom-105,mid*2-36,87,ink);
            var hover=Aim();
            string label=pick!=null?pick.root.name+(pick.locked?"   /   Locked":"")+"    "+pick.root.position.ToString("F2"):hover==null?"Point at an object":"Select   /   "+hover.root.name;
            Text(35,bottom-102,mid*2-70,39,label,18,amber,true,true);
            Text(35,bottom-64,mid*2-70,39,"Drag   Move    /    Wheel   Depth    /    R   Rotate    /    X Y Z   Axis    /    G   Grid    /    V   View    /    1–3   Floor    /    I   Isolate",15,cream,false,true);
            if(statusLine!=""){Fill(18,81,630,40,ink);Text(30,81,606,40,statusLine,14,amber,false,true);}
            return;
        }
        float x=mid*2-487,y=bottom/2-272;
        Handles(scale,x-15);
        Fill(x-17,y-3,472,554,gold);Fill(x-15,y-1,468,550,ink);
        string[] tabs={"Object","Catalogue","Layouts","Camera"};
        for(int i=0;i<4;i++)if(Button(x+i*110,y+12,106,41,tabs[i],drawer==i+1))OpenDrawer(i+1);
        bool B(int col,int row,string label,bool active=false){return Button(x+col*221,y+72+row*46,215,39,label,active);}
        void Label(int row,string msg){Text(x,y+72+row*46,435,40,msg,16,amber,true,true);}
        if(drawer==1){
            if(pick==null){
                Label(0,"Select in the world or choose a fixture.");
                if(B(0,1,"Previous"))objectIndex=(objectIndex+props.Count-1)%props.Count;
                if(B(1,1,"Next"))objectIndex=(objectIndex+1)%props.Count;
                if(B(0,2,props[objectIndex].name))pick=pieces.Values.First(p=>p.root==props[objectIndex]);
                Label(4,"Ctrl+D   Duplicate     /     Delete   Remove");
                Label(5,"Ctrl+Z   Undo     /     Ctrl+Y   Redo");
                Label(6,"Shift+R   Reverse     /     + or -   Resize");
            }else{
                Label(0,pick.root.name+"    /    "+pick.id.Substring(0,Mathf.Min(18,pick.id.Length)));
                var t=pick.root;
                for(int j=0;j<3;j++){
                    float row=y+118+46*j;
                    if(Button(x,row,55,39,"XYZ"[j].ToString(),axis==j))ChangeAxis(j);
                    foreach(int s in new[]{-1,1}){
                        float cell=x+60+(s+1)*53;
                        if(Button(cell,row,101,39,(s>0?"+ ":"- ")+(grid?"0.25":"0.05")) && CanEdit){
                            Remember();t.position+=axes[j]*s*(grid?.25f:.05f);
                        }
                    }
                    Text(x+280,row,139,39,t.position[j].ToString("F2"),17,cream,true);
                }
                if(B(0,4,"Rotate -"))RotateSelection(-1);
                if(B(1,4,"Rotate +"))RotateSelection(1);
                if(B(0,5,"Smaller"))ResizeSelection(-.1f);
                if(B(1,5,"Larger"))ResizeSelection(.1f);
                if(B(0,6,finishesList[pick.finish]) && CanEdit){Remember();Finish(pick,(pick.finish+1)%tints.Length);}
                if(B(1,6,pick.locked?"Unlock":"Lock")){Remember();pick.locked=!pick.locked;}
                if(B(0,7,"Duplicate")){Duplicate();return;}
                if(B(1,7,pick.BuiltIn?"Reset fixture":"Delete") && CanEdit){
                    if(pick.BuiltIn){Remember();originals[props.IndexOf(t)].Apply(t);Finish(pick,0);}
                    else DeleteSelection();
                    return;
                }
                Text(20,86,450,42,"Rotation "+t.eulerAngles.ToString("F0")+"   Size "+t.localScale.ToString("F1"),16,cream,true);
                if(pick.id.StartsWith("subject/")){
                    if(B(0,8,"To "+shelfRoots[subjectSwap].name)){
                        do { subjectSwap=(subjectSwap+1)%shelfRoots.Length; }while(RoundBay(subjectSwap));
                    }
                    if(B(1,8,"Swap subject bays") && CanEdit){
                        var other=pieces["subject/"+subjectSwap];
                        if(other.locked || other==pick){statusLine="Choose a different unlocked bay.";return;}
                        Remember();
                        var a=new PoseData(t);new PoseData(other.root).Apply(t);a.Apply(other.root);
                        RefreshCut();statusLine="Swapped shelves with their stock. Check routes before approval.";
                    }
                }else Label(8,"X Y Z   Choose an axis     /     R   Rotate");
            }
        }else if(drawer==2){
            Text(x,y+66,102,43,"Search",16,amber,true,true);
            string filter=GUI.TextField(new Rect(x+99,y+71,335,36),search,30,new GUIStyle(GUI.skin.textField){fontSize=19});
            if(filter!=search){search=filter;catPage=0;}
            var choices=catalogue.Where(n=>n.ToLowerInvariant().Contains(search.ToLowerInvariant())).ToArray();
            for(int i=0;i<14 && i+catPage*14<choices.Length;i++){
                string key=choices[i+catPage*14];
                if(B(i%2,1+i/2,key)){AddObject(key);return;}
            }
            if(B(0,8,"Previous") && catPage>0)catPage--;
            if(B(1,8,"More") && (catPage+1)*14<choices.Length)catPage++;
        }else if(drawer==3){
            Text(x,y+66,98,43,"Name",16,amber,true,true);
            designName=GUI.TextField(new Rect(x+85,y+71,349,36),designName,32,new GUIStyle(GUI.skin.textField){fontSize=19});
            if(B(0,1,"Save / Export"))PlanFile("Save");
            if(B(1,1,"Load named"))PlanFile("Load");
            for(int i=0;i<6 && i+planPage*6<planNames.Length;i++){
                string n=planNames[i+planPage*6];if(B(i%2,2+i/2,n,n==designName))designName=n;
            }
            if(B(0,5,"Previous") && planPage>0)planPage--;
            if(B(1,5,"Next") && (planPage+1)*6<planNames.Length)planPage++;
            if(B(0,6,"Restore original"))PlanFile("Original");
            if(B(1,6,"Load default"))PlanFile("Default");
            if(B(0,7,"Check routes"))PlanFile("Check");
            if(B(1,7,"Set as default",true))PlanFile("Approve");
            Label(8,"Default applies on the next mode load.");
        }else{
            for(int i=0;i<4;i++)if(B(i%2,i/2,viewNames[i],i==view))SetView(i);
            for(int i=0;i<3;i++)if(B(0,i+3,floorNames[i],i==currentFloor))SwitchFloor(i);
            if(B(1,3,"Isolate floor",isolated)){isolated=!isolated;RefreshCut();}
            if(B(1,4,"Snap to grid",grid))grid=!grid;
            if(B(1,5,"Playtest")){ToggleArchitect();return;}
            Label(6,"WASD   Move    /    Shift   Faster");
            Label(7,"Fly   Q down, E up    /    Plan   Wheel zoom");
            Label(8,"Tab returns to the crosshair.");
        }
        Text(x,y+485,433,54,statusLine,15,cream,false,true);
    }
}
