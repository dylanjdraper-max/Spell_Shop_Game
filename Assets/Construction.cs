using UnityEngine;
using System.Linq;

public partial class Shop
{
    readonly string[] catalogue={"Wall","Floor","Staircase","Archway","Window","Column","Table","Chair","Desk","Bed","Bookcase","Counter","Display case","Book stack","Wand rack","Potion rack","Painting","Rug","Planter","Candle","Lantern","Chandelier","Clock"};
    Piece Construct(string kind,string id){
        var root=Group(kind);
        GameObject Block(float x,float y,float z,float w,float h,float d,string color,bool solid=false,PrimitiveType type=PrimitiveType.Cube){
            return Part(x,y,z,w,h,d,color,solid?kind:"",type);
        }
        void Globe(float x,float y,float z,float r,string color){
            Block(x,y,z,r,r,r,color,false,ball);
        }
        void Bulb(float x,float y,float z){
            Globe(x,y,z,.29f,"FFDF9500");
            var lamp=new GameObject("Amber light").AddComponent<Light>();
            lamp.transform.SetParent(root,false);lamp.transform.localPosition=new Vector3(x,y,z);
            lamp.type=LightType.Point;lamp.color=Paint("FFD58A");lamp.range=4;lamp.intensity=1.6f;
        }
        void Boards(float w,float h){
            Block(0,h/2,0,w,h,.16f,trim,true);
            foreach(int side in new[]{-1,1}){
                Block(side*(w/2-.055f),h/2,.105f,.11f,h,.09f,oak);
                Block(0,h/2+side*(h/2-.055f),.11f,w,.11f,.11f,gold);
            }
        }
        switch(kind){
        case "Wall":
            Block(0,1.6f,0,3,3.2f,.21f,teal,true);
            Block(0,.47f,0,3,.94f,.25f,trim);
            foreach(float y in new[]{.1f,.95f,3.1f})Block(0,y,0,3,.094f,.3f,gold);
            break;
        case "Floor":
            Block(0,-.08f,0,3,.16f,3,trim,true).name="Floor";
            for(int i=0;i<10;i++)Block(0,.01f,-1.35f+i*.3f,3,.02f,.294f,i%2==0?oak:"995C42");
            break;
        case "Staircase":
            float angle=Mathf.Atan(Loft/Run)*Mathf.Rad2Deg;
            var ramp=Block(0,Loft/2-.06f,0,2,.1f,Mathf.Sqrt(Loft*Loft+Run*Run),oak,true);
            ramp.transform.Rotate(angle,0,0);ramp.GetComponent<Renderer>().enabled=false;
            for(int i=0;i<36;i++){
                float y=Loft*(i+1)/36,z=Run*.5f-.125f-i*.25f;
                Block(0,y-.12f,z,2,.235f,.25f,oak);
                Block(0,y,z+.1f,2,.025f,.05f,gold);
                if(i%3==0)foreach(int s in new[]{-1,1})Block(s*.97f,y+.39f,z,.07f,.85f,.07f,trim);
            }
            foreach(int s in new[]{-1,1})Block(s*.97f,Loft/2+.9f,0,.11f,.13f,11.1f,trim,true).transform.Rotate(angle,0,0);
            break;
        case "Archway":
            foreach(int side in new[]{-1,1}){
                Block(side*1.1f,1.6f,0,.35f,3.2f,.38f,oak,true);
                Block(side*.91f,2.68f,0,.21f,.92f,.36f,trim).transform.Rotate(0,0,side*45);
            }
            Block(0,3,0,2.55f,.4f,.38f,trim,true);break;
        case "Painting":case "Window":
            Boards(1.85f,2.1f);
            Block(0,1.05f,.1f,1.62f,1.82f,.05f,kind=="Window"?"6194A400":"203854");
            Globe(.25f,1.39f,.15f,.56f,"FFDA8500");
            if(kind=="Window"){
                Block(0,1,.22f,.06f,1.9f,.07f,gold);
                Block(0,1.1f,.22f,1.65f,.06f,.07f,gold);
            }else for(int j=0;j<3;j++)Block(-.46f+j*.46f,.67f,.17f,.54f,.54f,.06f,cloth[3+j]).transform.Rotate(0,0,45);
            break;
        case "Column":
            Block(0,1.6f,0,.54f,1.6f,.54f,trim,true,tube);
            foreach(float y in new[]{.16f,3.04f})Block(0,y,0,.77f,.16f,.77f,gold,false,tube);break;
        case "Desk":case "Table":case "Chair":case "Counter":case "Display case":
            bool chair=kind=="Chair";float width=chair?.62f:2,height=chair?.5f:.95f,depth=chair?.64f:1;
            foreach(int s in new[]{-1,1})foreach(int v in new[]{-1,1})
                Block(s*(width/2-.07f),height*.5f,v*(depth/2-.07f),.11f,height,.11f,trim,true);
            Block(0,height,0,width,.12f,depth,oak,true);
            if(chair)Block(0,.91f,-.29f,.6f,.86f,.09f,trim,true);
            if(kind=="Counter" || kind=="Desk")Block(0,.49f,-.42f,1.94f,.93f,.13f,teal,true);
            if(kind=="Desk")Block(0,1.03f,0,.85f,.04f,.49f,paper);
            if(kind=="Display case"){
                for(int j=-1;j<=1;j++)Globe(j*.57f,1.24f,0,.38f,cloth[4+j]);
                foreach(int s in new[]{-1,1})foreach(int v in new[]{-1,1})Block(s*.93f,1.36f,v*.43f,.05f,.85f,.05f,gold);
                Block(0,1.79f,0,2,.08f,1,trim,true);
            }
            break;
        case "Bed":
            Block(0,.31f,0,1.7f,.62f,2.4f,trim,true);Block(0,.67f,0,1.72f,.19f,2.39f,"894154");
            Block(0,.81f,-.86f,1.32f,.25f,.57f,paper,false,ball);break;
        case "Wand rack":case "Potion rack":case "Bookcase":
            Boards(2.5f,2.4f);
            for(int i=0;i<4;i++){
                float y=.24f+i*.55f;
                Block(0,y,.24f,2.4f,.09f,.48f,oak,true);
                for(int j=-4;j<=4;j++){
                    float x=j*.24f;
                    if(kind=="Bookcase")Block(x,y+.24f,.24f,.21f,.39f,.33f,cloth[(j+4+i)%cloth.Length]);
                    if(kind=="Wand rack")Block(x,y+.25f,.23f,.04f,.45f,.04f,gold).transform.Rotate(0,0,14);
                    if(kind=="Potion rack"){
                        Globe(x,y+.16f,.24f,.21f,cloth[4+j]);
                        Block(x,y+.29f,.24f,.07f,.17f,.07f,gold);
                    }
                }
            }break;
        case "Book stack":
            for(int i=0;i<4;i++)Block(0,.055f+i*.11f,0,.52f,.105f,.37f,cloth[i],true).transform.Rotate(0,i*12,0);
            break;
        case "Clock":
            Block(0,.8f,0,1.52f,1.52f,.16f,trim,true);
            Block(0,.8f,.1f,1.38f,.04f,1.38f,paper,false,tube).transform.Rotate(90,0,0);
            Block(0,1.06f,.17f,.05f,.55f,.05f,trim);Block(.19f,.8f,.17f,.41f,.05f,.05f,trim);break;
        case "Rug":
            for(int i=0;i<3;i++)Block(0,.025f+i*.008f,0,2.6f-i*.13f,.01f,4-i*.13f,i==1?gold:"863847",i==0);
            break;
        case "Planter":
            Block(0,.27f,0,.55f,.27f,.55f,oak,true,tube);
            for(int i=0;i<7;i++)Block(0,.83f,0,.27f,.88f,.27f,i%2==0?"407852":"609039",false,ball).transform.rotation=Quaternion.Euler(0,i*51,40);
            break;
        case "Candle":case "Lantern":case "Chandelier":
            bool hanging=kind=="Chandelier";
            Block(0,.28f,0,.16f,.28f,.16f,kind=="Candle"?paper:gold,true,tube);
            if(hanging)for(int i=0;i<6;i++){
                float a=i*Mathf.PI/3;
                Block(0,.1f,0,1.7f,.06f,.06f,gold).transform.Rotate(0,-i*60,0);
                Globe(.8f*Mathf.Cos(a),.25f,.8f*Mathf.Sin(a),.25f,"FFDE9200");
            }
            Bulb(0,.59f,0);break;
        }
        buildingBay=null;
        return Track(root,id,kind);
    }
    void AddObject(string kind,Piece copy=null){
        if(pieces.Count>=props.Count+500){statusLine="500 additions per layout.";return;}
        Remember();
        var p=Construct(kind,"add/"+System.Guid.NewGuid().ToString("N"));
        if(copy!=null){
            new PoseData(copy.root).Apply(p.root);p.root.position+=Vector3.right*.6f;Finish(p,copy.finish);
        }else{
            var ray=ViewRay();
            float h=LevelHeight(currentFloor);
            float dist;
            var spot=new Plane(Vector3.up,Vector3.up*h).Raycast(ray,out dist) && dist<45?ray.GetPoint(dist):ray.GetPoint(3);
            spot.y=h;p.root.position=Snap(spot);
        }
        pick=p;drawer=0;Pointer(false);RefreshCut();statusLine="Added "+kind+". Hold left click to move.";
    }
}
