using UnityEngine;
using System.Collections.Generic;
public partial class Shop
{
    const string oak="914F36", trim="492B2A", gold="EAB35B", teal="216765", paper="FFF1C9";
    const PrimitiveType ball=PrimitiveType.Sphere, tube=PrimitiveType.Cylinder;
    readonly Dictionary<string,Material> finishes=new Dictionary<string,Material>();
    Shader surface;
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
        if(parent!=null) obj.transform.SetParent(parent,true);
        if(label=="") obj.GetComponent<Collider>().enabled=false;
        return obj;
    }
    void Room()
    {
        surface=Resources.Load<Shader>("ShopSurface");
        Part(0,-.11f,-9,18,.2f,28,trim,"Floor");
        for(int i=0;i<70;i++)
            Part(0,-.01f,-22.8f+i*.4f,18,.02f,.39f,i%2==0?"945941":"885039");
        Part(0,4,-9,18,.1f,28,"382633");
        Part(0,.008f,-9.6f,2.28f,.01f,23,"812B3D");
        Part(0,.016f,-9.6f,2.15f,.01f,22.84f,gold);
        Part(0,.024f,-9.6f,2.09f,.01f,22.77f,"9E3D46");
        for(int i=-8;i<=8;i++) Part(i,3.85f,-9,.14f,.25f,28,trim);
        Part(0,2,-23,18,4,.2f,teal,"Wall");
        Part(0,2,5,18,4,.2f,teal,"Wall");
        var palette=new[]{"843949","D38945","26666C","768449","594069","B15438"};
        foreach(int s in new[]{-1,1})
        {
            Part(s*9,2,-9,.2f,4,28,teal,"Wall");
            for(int i=-8;i<=8;i++) Part(i,2,s==1?4.88f:-22.88f,.055f,4,.04f,"367777");
            Part(0,.53f,s==1?4.8f:-22.8f,18,1.06f,.14f,oak);
            Part(0,1.05f,s==1?4.74f:-22.74f,18,.07f,.16f,gold);
            float x=s*3.13f;
            Part(x,1.9f,4.67f,3.19f,3.8f,.4f,"291F2A");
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
            Part(s*1.77f,1.31f,2.42f,.055f,.32f,.055f,gold,"",tube);
            Part(s*1.77f,1.64f,2.42f,.36f,.46f,.36f,"FFDA8500","",ball);
            foreach(float y in new[]{1.11f,1.46f,1.82f})
                Part(s*1.77f,y,2.42f,.32f,.04f,.32f,gold,"",tube);
        }
        Part(0,2.49f,4.68f,2.78f,.08f,2.78f,gold,"",tube).transform.Rotate(90,0,0);
        Part(0,2.49f,4.57f,2.63f,.055f,2.63f,"43799500","",tube).transform.Rotate(90,0,0);
        for(int i=0;i<8;i++) Part(0,2.49f,4.5f,.034f,2.63f,.03f,gold).transform.Rotate(0,0,i*22.5f);
        Part(0,2.49f,4.43f,1.34f,.05f,1.34f,gold,"",tube).transform.Rotate(90,0,0);
        Part(0,2.49f,4.37f,1.22f,.04f,1.22f,"23456300","",tube).transform.Rotate(90,0,0);
        Part(0,2.49f,4.29f,.78f,.78f,.05f,"FFDF8A00","",ball);
        Part(.13f,2.58f,4.24f,.68f,.68f,.05f,"23456300","",ball);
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
        Part(0,1.069f,2.26f,.57f,.032f,.49f,paper,"Supply list");
        for(int i=0;i<5;i++) Part(-.03f,1.088f,2.16f+.05f*i,.33f,.003f,.012f,"89624F");
        Part(.17f,1.09f,2.1f,.095f,.01f,.095f,"AA3030","",tube);
        Part(-1.12f,1.15f,2.31f,.65f,.2f,.53f,"7B2438","Course register");
        Part(-1.11f,1.15f,2.04f,.59f,.126f,.015f,paper);
        Part(-1.12f,1.255f,2.31f,.21f,.012f,.21f,gold).transform.Rotate(0,45,0);
        Part(1.12f,1.12f,2.31f,.54f,.075f,.54f,gold,"Ledger",tube);
        Part(1.12f,1.31f,2.31f,.39f,.39f,.39f,"65DACC","Ledger",ball);
        pupil=Part(0,1.02f,3.4f,.66f,.94f,.5f,"343157","Student",ball);
        var root=pupil.transform;
        Part(0,1.62f,3.4f,.59f,.57f,.55f,"592D29","",ball,root);
        Part(0,1.58f,3.29f,.49f,.49f,.42f,"FFC495","",ball,root);
        Part(0,1.34f,3.35f,.55f,.06f,.52f,"CB4F39","",tube,root);
        foreach(int s in new[]{-1,1})
        {
            Part(s*.096f,1.57f,3.09f,.046f,.071f,.045f,"311E2A","",ball,root);
            Part(s*.252f,1.52f,3.25f,.085f,.31f,.14f,"592D29","",ball,root);
        }
        if(data.Alpha)
        {
            curls=new GameObject("Charlene's curls");
            curls.transform.SetParent(root,false);
            foreach(int side in new[]{-1,1})
                for(int i=0;i<9;i++)
                    Part(side*(.255f+.035f*Mathf.Sin(i*1.8f)),1.765f-i*.056f,
                        3.17f+.035f*Mathf.Cos(i*1.8f),.146f,.145f,.135f,
                        i%2==0?"FFD775":"EAB354","",ball,curls.transform);
            for(int i=-3;i<=3;i++)
                Part(i*.07f,1.745f-.009f*i*i,3.125f,.115f,.12f,.12f,
                    i%2==0?"FFE396":"F7BF52","",ball,curls.transform);
        }
        Part(0,1.8f,3.4f,.94f,.032f,.91f,"24233C","",tube,root);
        for(int i=0;i<14;i++)
            Part(.0009f*i*i,1.84f+.035f*i,3.4f,.62f-.042f*i,.024f,.62f-.042f*i,i==2||i==3?gold:"393459","",tube,root);
    }
}
