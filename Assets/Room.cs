using UnityEngine;
using System.Collections.Generic;
public partial class Shop
{
    const string oak="914F36", trim="492B2A", gold="EAB35B", teal="216765", paper="FFF1C9";
    const PrimitiveType ball=PrimitiveType.Sphere, tube=PrimitiveType.Cylinder;
    readonly Dictionary<string,Material> finishes=new Dictionary<string,Material>();
    Shader surface;
    GameObject glasses,ribbons,brooch;
    GameObject sheet;
    Transform counterRoot;
    readonly List<Transform> decor=new List<Transform>();
    Transform Furnishing(string label){
        var t=Group(label);decor.Add(t);return t;
    }
    Vector3 CounterPoint(Vector3 world){return counterRoot.TransformPoint(world-counterPivot);}
    Vector3 counterPivot;
    Vector3 CounterStart {get{return CounterPoint(new Vector3(0,1,0));}}
    float CounterYaw {get{return counterRoot.eulerAngles.y;}}
    static Color Paint(string hex)
    {
        Color c;
        ColorUtility.TryParseHtmlString("#"+hex,out c);
        return c;
    }
    GameObject Part(float x,float y,float z,float w,float h,float d,string tint,
        string label="",PrimitiveType type=PrimitiveType.Cube,Transform parent=null)
    {
        var obj=GameObject.CreatePrimitive(type);
        obj.name=label;
        obj.transform.position=new Vector3(x,y,z);
        obj.transform.localScale=new Vector3(w,h,d);
        if (!finishes.ContainsKey(tint)) finishes[tint]=new Material(surface){color=Paint(tint)};
        obj.GetComponent<Renderer>().sharedMaterial=finishes[tint];
        if(parent==null) parent=buildingBay;
        if(parent!=null) obj.transform.SetParent(parent,true);
        if(label=="") obj.GetComponent<Collider>().enabled=false;
        return obj;
    }
    void Room()
    {
        surface=Resources.Load<Shader>("ShopSurface");
        Part(0,-.11f,-10,21,.2f,30,trim,"Floor");
        for(int i=0;i<75;i++)
            Part(0,-.01f,-24.8f+i*.4f,21,.02f,.39f,i%2==0?"945941":"885039");
        UpperFloor();
        Furnishing("Aisle runner");
        Part(0,.006f,-12,2.6f,.012f,26,"862E40");
        foreach(int side in new[]{-1,1}) Part(side*1.35f,.006f,-12,.09f,.012f,26,gold);
        for(int j=0;j<12;j++)
        {
            Part(0,.016f,-1-j*2,.44f,.006f,.44f,gold).transform.Rotate(0,45,0);
            Part(0,.021f,-1-j*2,.35f,.005f,.35f,"862E40").transform.Rotate(0,45,0);
        }
        buildingBay=null;
        Part(0,Loft/2,-25,21,Loft,.2f,teal,"Wall");
        Part(0,Loft/2,5,21,Loft,.2f,teal,"Wall");
        var palette=new[]{"843949","D38945","26666C","768449","594069","B15438"};
        foreach(int s in new[]{-1,1})
        {
            Part(s*10.5f,Loft/2,-10,.2f,Loft,30,teal,"Wall");
            for(int i=-8;i<=8;i++) Part(i,2,s==1?4.88f:-24.88f,.055f,4,.04f,"367777");
            Part(0,.53f,s==1?4.8f:-24.8f,18,1.06f,.14f,oak);
            Part(0,1.05f,s==1?4.74f:-24.74f,18,.07f,.16f,gold);
            Furnishing(s<0?"Left bookcase":"Right bookcase");
            float x=s*3.13f;
            Part(x,1.9f,4.67f,3.19f,3.8f,.4f,"291F2A","Bookcase");
            for(int j=0;j<5;j++)
            {
                float y=.58f+j*.65f;
                Part(x,y,4.4f,3.3f,.095f,.48f,oak);
                Part(x,y+.02f,4.149f,3.25f,.018f,.02f,gold);
                for(int i=0;i<18;i++)
                {
                    float h=.29f+((i*13+j*7)%9)*.033f;
                    float bx=x-1.41f+i*.165f;
                    Part(bx,y+.05f+h/2,4.33f,.15f,h,.28f,palette[(i*5+j+i/3)%6]);
                    Part(bx,y+.14f,4.18f,.142f,.027f,.016f,gold);
                }
            }
            foreach(int e in new[]{-1,1}) Part(x+e*1.57f,1.95f,4.31f,.15f,3.9f,.42f,oak);
            Part(x,3.85f,4.28f,3.38f,.16f,.56f,gold);
            buildingBay=null;
        }
        var moonArt=Furnishing("Moon art");
        Part(0,2.49f,4.68f,2.78f,.08f,2.78f,gold,"",tube).transform.Rotate(90,0,0);
        counterRoot=Furnishing("Service counter");
        foreach(int s in new[]{-1,1}){
            Part(s*1.77f,1.31f,2.42f,.055f,.32f,.055f,gold,"",tube);
            Part(s*1.77f,1.64f,2.42f,.36f,.46f,.36f,"FFDA8500","",ball);
            foreach(float y in new[]{1.11f,1.46f,1.82f})
                Part(s*1.77f,y,2.42f,.32f,.04f,.32f,gold,"",tube);
        }
        buildingBay=moonArt;
        Part(0,2.49f,4.57f,2.63f,.055f,2.63f,"43799500","",tube).transform.Rotate(90,0,0);
        for(int i=0;i<8;i++) Part(0,2.49f,4.5f,.034f,2.63f,.03f,gold).transform.Rotate(0,0,i*22.5f);
        Part(0,2.49f,4.43f,1.34f,.05f,1.34f,gold,"",tube).transform.Rotate(90,0,0);
        Part(0,2.49f,4.37f,1.22f,.04f,1.22f,"23456300","",tube).transform.Rotate(90,0,0);
        Part(0,2.49f,4.29f,.78f,.78f,.05f,"FFDF8A00","",ball);
        Part(.13f,2.58f,4.24f,.68f,.68f,.05f,"23456300","",ball);
        buildingBay=counterRoot;
        Part(0,.49f,2.5f,4,.98f,1,trim,"Counter");
        Part(0,1,2.5f,4.18f,.1f,1.13f,oak,"Counter");
        Part(0,.961f,1.924f,4.18f,.032f,.025f,gold);
        for(int i=-1;i<=1;i++)
        {
            Part(i*1.29f,.5f,1.99f,1.2f,.78f,.04f,oak);
            Part(i*1.29f,.5f,1.96f,1.1f,.68f,.04f,teal);
            Part(i*1.29f,.5f,1.92f,.26f,.26f,.03f,gold).transform.Rotate(0,0,45);
            Part(i*1.29f,.5f,1.9f,.19f,.19f,.03f,trim).transform.Rotate(0,0,45);
        }
        sheet=Part(0,1.069f,2.26f,.65f,.032f,.54f,paper,ShopData.ClassList);
        var hitbox=sheet.GetComponent<BoxCollider>();
        hitbox.size=new Vector3(1.18f,3f,1.12f);
        hitbox.center=Vector3.up;
        for(int i=0;i<5;i++) Part(-.03f,1.088f,2.16f+.05f*i,.33f,.003f,.012f,"89624F","",PrimitiveType.Cube,sheet.transform);
        Part(.17f,1.09f,2.1f,.095f,.01f,.095f,"AA3030","",tube,sheet.transform);
        Part(-1.12f,1.15f,2.31f,.65f,.2f,.53f,"7B2438","Course register");
        Part(-1.11f,1.15f,2.04f,.59f,.126f,.015f,paper);
        Part(-1.12f,1.255f,2.31f,.21f,.012f,.21f,gold).transform.Rotate(0,45,0);
        Part(1.12f,1.12f,2.31f,.54f,.075f,.54f,gold,"Ledger",tube);
        Part(1.12f,1.31f,2.31f,.39f,.39f,.39f,"65DACC","Ledger",ball);
        buildingBay=null;
        pupil=Part(0,1.02f,3.4f,.66f,.94f,.5f,"343157","Student",ball);
        var root=pupil.transform;
        brooch=new GameObject("Moss leaf pin");
        brooch.transform.SetParent(root,true);
        Part(-.17f,1.94f,3.14f,.13f,.067f,.04f,"9CC95C","",ball,brooch.transform).transform.Rotate(0,0,-30);
        Part(-.09f,1.94f,3.13f,.12f,.067f,.04f,"61914F","",ball,brooch.transform).transform.Rotate(0,0,35);
        Part(-.13f,1.9f,3.12f,.06f,.06f,.05f,gold,"",ball,brooch.transform);
        glasses=new GameObject("Brass spectacles");
        ribbons=new GameObject("Hair ribbons");
        glasses.transform.SetParent(root,true);
        ribbons.transform.SetParent(root,true);
        Part(0,1.58f,3.056f,.065f,.012f,.01f,gold,"",PrimitiveType.Cube,glasses.transform);
        foreach(int side in new[]{-1,1})
        {
            for(int j=0;j<16;j++)
            {
                float angle=j*Mathf.PI/8;
                Part(side*.096f+.072f*Mathf.Cos(angle),1.57f+.072f*Mathf.Sin(angle),3.055f,
                    .013f,.031f,.012f,gold,"",PrimitiveType.Cube,glasses.transform).transform.Rotate(0,0,j*22.5f);
            }
            Part(side*.267f,1.4f,3.25f,.105f,.036f,.15f,gold,"",tube,ribbons.transform);
            Part(side*.29f,1.29f,3.25f,.13f,.21f,.15f,"592D29","",ball,ribbons.transform);
            Part(side*.27f,1.41f,3.16f,.104f,.104f,.04f,"CD4855","",PrimitiveType.Cube,ribbons.transform).transform.Rotate(0,0,45);
        }
        Part(0,1.62f,3.4f,.59f,.57f,.55f,"592D29","",ball,root);
        Part(0,1.58f,3.29f,.49f,.49f,.42f,"FFC495","Student",ball,root);
        Part(0,1.34f,3.35f,.55f,.06f,.52f,"CB4F39","",tube,root);
        foreach(int s in new[]{-1,1})
        {
            Part(s*.096f,1.57f,3.09f,.046f,.071f,.045f,"311E2A","",ball,root);
            Part(s*.252f,1.52f,3.25f,.085f,.31f,.14f,"592D29","",ball,root);
        }
        Part(0,1.8f,3.4f,.94f,.032f,.91f,"24233C","",tube,root);
        for(int i=0;i<14;i++)
            Part(.0009f*i*i,1.84f+.035f*i,3.4f,.62f-.042f*i,.024f,.62f-.042f*i,i==2||i==3?gold:"393459","",tube,root);
    }
    const float Loft=6.5f, Roof=11f, StairX=8.35f, Run=9f;
    void Deck(float left,float right,float back,float front)
    {
        float x=(left+right)/2,z=(back+front)/2,w=right-left,d=front-back;
        Part(x,Loft-.16f,z,w,.32f,d,trim,"Floor");
        Part(x,Loft-.012f,z,w,.024f,d,"805039").transform.position+=Vector3.up*.012f;
    }
    void Rail(float x,float z,float length,bool alongZ,float baseY)
    {
        float dx=alongZ?0:1,dz=alongZ?1:0;
        var barrier=Part(x,baseY+.48f,z,alongZ?.12f:length,.96f,alongZ?length:.12f,oak,"Rail");
        barrier.GetComponent<Renderer>().enabled=false;
        foreach(float y in new[]{.12f,.89f,.965f})
            Part(x,baseY+y,z,alongZ?.16f:length,y==.965f?.04f:.1f,alongZ?length:.16f,y==.965f?gold:oak);
        int n=Mathf.CeilToInt(length/.48f);
        for(int j=0;j<=n;j++)
        {
            float p=length*(j/(float)n-.5f);
            Part(x+dx*p,baseY+.48f,z+dz*p,.08f,.84f,.08f,trim);
            Part(x+dx*p,baseY+.48f,z+dz*p,.13f,.13f,.13f,gold,"",ball);
        }
    }

    void Pendant(float x,float y,float z)
    {
        Part(x,(Roof+y)/2,z,.045f,Roof-y,.045f,gold);
        Part(x,y,z,.56f,.82f,.56f,"FFDF9200","",ball);
        foreach(int side in new[]{-1,1})
            Part(x,y+side*.32f,z,.52f,.055f,.52f,gold,"",tube);
    }

    void UpperFloor()
    {
        // Open counter hall, side galleries and a broad rear mezzanine.
        Deck(-10.5f,-3.35f,-13.3f,-5.6f);
        Deck(3.35f,10.5f,-13.3f,-5.6f);
        Deck(-10.5f,-9.85f,-22.3f,-13.3f);
        Deck(-6.85f,10.5f,-22.3f,-13.3f);
        Deck(-10.5f,10.5f,-25,-22.3f);
        Rail(0,-13.3f,6.7f,false,Loft);
        Rail(-6.925f,-5.6f,7.15f,false,Loft);
        Rail(5.1f,-5.6f,3.5f,false,Loft);
        Rail(10.175f,-5.6f,.65f,false,Loft);
        Rail(-StairX,-13.3f,3,false,Loft);
        Rail(-6.85f,-17.8f,9,true,Loft);
        Rail(-9.85f,-17.8f,9,true,Loft);
        Residence();
        foreach(int s in new[]{-1,1})
        {
            float end=s==1?5:-25;
            Part(s*10.5f,Loft+2.25f,-10,.2f,4.5f,30,"433652","Wall");
            Part(0,Loft+2.25f,end,21,4.5f,.2f,"433652","Wall");
            Rail(s*3.35f,-9.45f,7.7f,true,Loft);
            Part(s*6.925f,Loft-.18f,-5.56f,7.15f,.36f,.08f,oak);
            Part(s*6.925f,Loft-.31f,-5.51f,7.15f,.05f,.04f,gold);
            Part(s*3.31f,Loft-.23f,-9.45f,.12f,.13f,7.7f,gold);
            // Timber columns continue through the gallery to the roof.
            foreach(float z in new[]{-5.6f,-13.3f})
            {
                float x=s*3.35f;
                Part(x,6.8f,z,1.02f,4.2f,1.02f,oak,"Column",tube);
                for(int k=0;k<12;k++)
                {
                    float a=k*Mathf.PI/6;
                    Part(x+.51f*Mathf.Cos(a),6.8f,z+.51f*Mathf.Sin(a),.056f,8.1f,.056f,trim);
                }
                foreach(float y in new[]{2.86f,3.06f,5.94f,6.15f,6.62f,10.48f,10.73f})
                    Part(x,y,z,1.36f,.065f,1.36f,gold,"",tube);
                Part(x,6.04f,z,1.63f,.08f,1.63f,trim,"",tube);
                Part(x,10.86f,z,1.9f,.14f,1.9f,oak);
            }
            foreach(float z in new[]{-9f,-17f,-22f}){
                Furnishing((s<0?"West":"East")+" lamp "+(int)-z);
                Pendant(s*6.7f,9.2f,z);
                buildingBay=null;
            }
            for(int j=0;j<8;j++)
                Part(s*10.34f,4.35f,3-j*3.8f,.09f,3.98f,.19f,oak);
            // Tall inset windows above the old counter and rear gallery.
            for(int j=-2;j<=2;j++)
            {
                float x=j*4.45f, z=end-s*.17f;
                Part(x,8.7f,z,2.32f,3.3f,.12f,trim);
                Part(x,8.7f,z-s*.09f,2.08f,3.08f,.09f,"41789000");
                Part(x,8.7f,z-s*.16f,.09f,3.1f,.07f,gold);
                Part(x,9.2f,z-s*.16f,2.09f,.08f,.07f,gold);
                Part(x,8.35f,z-s*.18f,.61f,.61f,.05f,"F9D58000").transform.Rotate(0,0,45);
            }
        }
        Part(0,Loft-.25f,-13.24f,6.7f,.09f,.08f,gold);
        Furnishing("Hall chandelier");
        Part(0,8.55f,-9.5f,3,.055f,3,gold,"",tube);
        Part(0,8.62f,-9.5f,2.87f,.048f,2.87f,trim,"",tube);
        for(int i=0;i<8;i++) Pendant(1.4f*Mathf.Cos(i*Mathf.PI/4),8.3f,-9.5f+1.4f*Mathf.Sin(i*Mathf.PI/4));
        var clock=Group("Entrance clock");
        // A clock on the rear wall gives the central aisle a landmark.
        Part(0,3.5f,-24.68f,4.6f,.095f,4.6f,trim,"",tube).transform.Rotate(90,0,0);
        Part(0,3.5f,-24.53f,4.36f,.08f,4.36f,gold,"",tube).transform.Rotate(90,0,0);
        Part(0,3.5f,-24.41f,4.10f,.065f,4.10f,"162F49","",tube).transform.Rotate(90,0,0);
        for(int j=0;j<12;j++)
        {
            float a=j*Mathf.PI/6;
            Part(1.74f*Mathf.Sin(a),3.5f+1.74f*Mathf.Cos(a),-24.32f,.12f,j%3==0?.48f:.25f,.05f,"FFE29B00").transform.Rotate(0,0,-30*j);
        }
        Part(.55f,3.82f,-24.25f,.09f,1.55f,.05f,gold).transform.Rotate(0,0,-60);
        Part(-.39f,3.74f,-24.2f,.14f,1.08f,.05f,gold).transform.Rotate(0,0,60);
        Part(0,3.5f,-24.14f,.35f,.35f,.12f,"FFDF9B00","",ball);
        clock.position=Vector3.up*1.74f;
        buildingBay=null;
        foreach(int side in new[]{-1,1})
        {
            Furnishing(side<0?"Left tapestry":"Right tapestry");
            Part(side*4.6f,3.62f,-24.57f,1.48f,4.55f,.09f,"852F43");
            Part(side*4.6f,5.91f,-24.56f,1.93f,.12f,.16f,gold);
            Part(side*4.6f,3.6f,-24.49f,.86f,.86f,.05f,gold).transform.Rotate(0,0,45);
            Part(side*4.6f,3.6f,-24.44f,.61f,.61f,.05f,"852F43").transform.Rotate(0,0,45);
            foreach(int edge in new[]{-1,1})
                Part(side*4.6f+edge*.65f,3.62f,-24.5f,.036f,4.55f,.04f,gold);
            // Merchant's pennants hang from the gallery fascia.
            Furnishing(side<0?"Left pennant":"Right pennant");
            float px=side*2.25f;
            Part(px,5.11f,-13.15f,1.24f,2.55f,.06f,"77243F");
            Part(px,3.84f,-13.15f,.875f,.875f,.06f,"77243F").transform.Rotate(0,0,45);
            Part(px,6.37f,-13.09f,1.48f,.1f,.08f,gold);
            Part(px,5.06f,-13.09f,.66f,.66f,.035f,gold).transform.Rotate(0,0,45);
            Part(px,5.06f,-13.05f,.44f,.44f,.035f,"77243F").transform.Rotate(0,0,45);
        }
        buildingBay=null;
        Staircase(StairX,3.4f);
        Staircase(-StairX,-13.3f);
        // Staggered low displays leave a through route on either side.
        foreach(int side in new[]{-1,1})
        {
            Furnishing(side<0?"Left display":"Right display");
            float x=side*3.6f,z=-19+side*1.6f;
            Part(x,.45f,z,3.25f,.9f,1.26f,trim,"Display");
            Part(x,.92f,z,3.36f,.11f,1.35f,oak,"Display");
            Part(x,.84f,z,3.32f,.05f,1.3f,gold);
            for(int j=-1;j<=1;j++)
            {
                Part(x+j,1.12f,z,.39f,.32f,.39f,teal,"",ball);
                Part(x+j,1.34f,z,.55f,.49f,.55f,"558054","",ball);
            }
        }
        buildingBay=null;
    }

    void Staircase(float x,float start)
    {
        float middle=start-Run/2;
        float angle=Mathf.Atan(Loft/Run)*Mathf.Rad2Deg;
        float length=Mathf.Sqrt(Run*Run+Loft*Loft);
        var ramp=Part(x,Loft/2-.062f,middle,3,.1f,length,oak,"Stairs");
        ramp.GetComponent<Renderer>().enabled=false;
        ramp.transform.Rotate(angle,0,0);
        foreach(int side in new[]{-1,1})
        {
            float edge=x+side*1.5f;
            var guard=Part(edge,Loft/2+.46f,middle,.12f,.78f,length,oak,"Rail");
            guard.transform.Rotate(angle,0,0);
            guard.GetComponent<Renderer>().enabled=false;
            Part(edge,Loft/2+.92f,middle,.16f,.12f,length,oak).transform.Rotate(angle,0,0);
            Part(edge,Loft/2+.999f,middle,.17f,.034f,length,gold).transform.Rotate(angle,0,0);
        }
        for(int i=0;i<36;i++)
        {
            float y=Loft*(i+1)/36,z=start-.125f-i*.25f;
            Part(x,y/2-.05f,z,3,y-.1f,.25f,trim,"Riser");
            Part(x,y-.047f,z,3,.094f,.25f,oak);
            Part(x,y+.009f,z,1.92f,.018f,.23f,"953B45");
            Part(x,y,z+.128f,3,.02f,.018f,gold);
            if(i%2==0) foreach(int side in new[]{-1,1})
                Part(x+side*1.5f,y+.4f,z,.09f,.93f,.09f,oak);
        }
    }
}
