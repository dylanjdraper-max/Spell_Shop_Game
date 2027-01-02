using UnityEngine;
using System.Linq;

public partial class Shop
{
    const float Home=Roof+.2f, Well=-18f;
    readonly Vector3 bedside=new Vector3(4.25f,Home+1,-15.75f);
    readonly Vector3 doorway=new Vector3(0,1,-22.25f);
    Transform Group(string id){
        var g=new GameObject(id).transform;
        buildingBay=g;
        return g;
    }
    void Slab(float x1,float x2,float z1,float z2){
        float x=(x1+x2)/2,z=(z1+z2)/2;
        Part(x,Home-.1f,z,x2-x1,.2f,z2-z1,"503239","Floor");
        Part(x,Home,z,x2-x1,.015f,z2-z1,"985C40");
    }
    Vector3 SpiralPoint(float t,float radius){
        float a=t*2*Mathf.PI;
        return new Vector3(radius*Mathf.Sin(a),Loft+(Home-Loft)*t,Well+radius*Mathf.Cos(a));
    }
    void Spiral(){
        Slab(-10.5f,10.5f,-25,Well-2.35f);
        Slab(-10.5f,10.5f,Well+2.35f,5);
        Slab(-10.5f,-2.35f,Well-2.35f,Well+2.35f);
        Slab(2.35f,10.5f,Well-2.35f,Well+2.35f);
        Slab(0,2.35f,Well,Well+2.35f);
        for(int j=0;j<8;j++){
            float z=4-j*4;
            if(Mathf.Abs(z-Well)>2.5f) Part(0,Roof-.18f,z,21,.36f,.22f,trim);
            else foreach(int side in new[]{-1,1}) Part(side*6.5f,Roof-.18f,z,8,.36f,.22f,trim);
        }
        Part(0,(Home+Loft)/2+.5f,Well,1.12f,(Home-Loft+1)/2,1.12f,trim,"Newel",tube);
        Part(0,Home+1.1f,Well,.52f,.52f,.52f,gold,"",ball);
        const int count=36;
        for(int i=0;i<count;i++){
            float t=(i+.5f)/count;
            var p=SpiralPoint(t,1.34f);
            var rot=Quaternion.Euler(0,360*t,0);
            var step=Part(p.x,p.y-.072f,p.z,.42f,.14f,1.72f,i%2==0?oak:"A86340");
            step.transform.rotation=rot;
            Part(p.x,p.y+.005f,p.z,.31f,.018f,.87f,"893A48").transform.rotation=rot;
            var lip=SpiralPoint((float)i/count,1.35f);
            Part(lip.x,p.y+.01f,lip.z,.028f,.022f,1.64f,gold).transform.rotation=Quaternion.Euler(0,360f*i/count,0);
            var a=SpiralPoint((float)i/count,2.16f);
            var b=SpiralPoint((i+1f)/count,2.16f);
            var c=(a+b)/2;
            Part(a.x,a.y+.42f,a.z,.08f,.99f,.08f,trim);
            Part(a.x,a.y+.91f,a.z,.14f,.14f,.14f,gold,"",ball);
            Part(c.x,c.y+.91f,c.z,.115f,.12f,(a-b).magnitude+.02f,oak).transform.rotation=Quaternion.LookRotation(b-a);
            var guard=Part(c.x,c.y+.42f,c.z,.1f,1.05f,.43f,oak,"Banister");
            guard.transform.rotation=Quaternion.LookRotation(b-a);
            guard.GetComponent<Renderer>().enabled=false;
            // Sloping segments keep the capsule moving smoothly over the visible treads.
            var ramp=Part(p.x,p.y-.07f,p.z,1.73f,.12f,.47f,oak,"Spiral");
            ramp.transform.rotation=Quaternion.LookRotation(SpiralPoint(t+.01f,1.34f)-SpiralPoint(t-.01f,1.34f));
            ramp.GetComponent<Renderer>().enabled=false;
        }
        Rail(-2.35f,Well,4.7f,true,Home);
        Rail(0,Well-2.35f,4.7f,false,Home);
        Rail(-1.175f,Well+2.35f,2.35f,false,Home);
        Rail(2.35f,Well-1.175f,2.35f,true,Home);
        Rail(1.175f,Well,2.35f,false,Home);
    }
    GameObject pennant;
    void DisplayAward(){
        if(pennant!=null) Destroy(pennant);
        if(save.Pennant==0) return;
        var banner=Group("Term pennant");
        pennant=banner.gameObject;
        string tint=cloth[save.Pennant-1];
        Part(0,Home+1.95f,-23.54f,1.4f,1.81f,.05f,tint);
        Part(0,Home+1.06f,-23.54f,1,.99f,.05f,tint).transform.Rotate(0,0,45);
        Part(0,Home+2.89f,-23.54f,1.8f,.075f,.07f,gold);
        Part(0,Home+2.07f,-23.49f,.61f,.61f,.04f,gold).transform.Rotate(0,0,45);
        for(int i=0;i<save.Pennant;i++)
            Part((i-(save.Pennant-1)*.5f)*.17f,Home+1.38f,-23.47f,.095f,.095f,.04f,paper,"",ball);
        buildingBay=null;
    }
    void Residence(){
        DisplayAward();
        Spiral();
        // Octagonal attic with a ring of inward sloping rafters.
        for(int i=0;i<8;i++){
            var r=Quaternion.Euler(0,45*i,0);
            var p=new Vector3(0,Home,Well);
            void Beam(float dx,float y,float dz,float w,float h,float d,string color,string label="",float slope=0){
                var q=p+r*new Vector3(dx,y,dz);
                Part(q.x,q.y,q.z,w,h,d,color,label).transform.rotation=r*Quaternion.Euler(slope,0,0);
            }
            Beam(0,1.6f,6,5.04f,3.2f,.18f,"295053","Wall");
            Beam(0,.55f,5.87f,5,1.1f,.12f,trim);
            Beam(0,1.1f,5.79f,5,.055f,.09f,gold);
            Beam(2.42f,1.65f,5.8f,.21f,3.3f,.24f,oak);
            Beam(0,3.14f,5.8f,5,.19f,.28f,trim);
            Beam(0,4.17f,3.04f,5.1f,.21f,6.48f,"432C31","Ceiling",19);
            Beam(0,4,3,.19f,.24f,6.4f,oak,"",19);
            if(i%2==0 || i==7){
                Beam(0,2.08f,5.81f,2.44f,1.87f,.11f,trim);
                Beam(0,2.08f,5.73f,2.26f,1.72f,.06f,"568AA300");
                for(int j=-1;j<=1;j++) Beam(j*.57f,2.08f,5.66f,.05f,1.76f,.06f,gold);
                Beam(0,2.35f,5.65f,2.33f,.054f,.05f,gold);
                Beam(0,1.18f,5.58f,2.55f,.12f,.36f,oak);
            }
        }
        Group("Library");
        for(int i=0;i<5;i++){
            float y=Home+.25f+i*.49f;
            Part(-5.44f,y,Well,.67f,.085f,4,oak,"Bookcase");
            for(int j=0;j<22;j++){
                float z=Well-1.85f+j*.174f,h=.25f+.028f*((j*7+i)%7);
                Part(-5.42f,y+.04f+h*.5f,z,.49f,h,.164f,cloth[(i*7+j*3+j/4)%cloth.Length]);
                Part(-5.16f,y+.12f,z,.02f,.022f,.154f,gold);
            }
        }
        Part(-5.49f,Home+1.25f,Well,.34f,2.5f,4,trim,"Bookcase");
        buildingBay=null;
        Group("Bedstead");
        Part(4.41f,Home+.29f,-18.45f,1.85f,.58f,2.72f,trim,"Bed");
        Part(4.41f,Home+.64f,-18.45f,1.88f,.24f,2.75f,cream,"Bed");
        Part(4.41f,Home+.76f,-18.13f,1.91f,.18f,2.17f,"843348","Bed");
        Part(4.41f,Home+.86f,-19.43f,1.46f,.32f,.63f,paper,"Bed",ball);
        Part(4.41f,Home+.76f,-19.9f,1.98f,1.53f,.14f,oak,"Bed");
        foreach(int side in new[]{-1,1}){
            Part(4.41f+side*.87f,Home+.82f,-19.9f,.12f,1.64f,.19f,trim,"Bed");
            Part(4.41f+side*.87f,Home+1.68f,-19.9f,.19f,.19f,.19f,gold,"",ball);
            Part(4.41f,Home+.86f,-17.37f+side*.06f,1.92f,.022f,.04f,gold);
        }
        Group("Writing desk");
        foreach(int side in new[]{-1,1})
            Part(side*1.59f,Home+.5f,-13.22f,.55f,1,1.1f,trim,"Desk");
        Part(0,Home+1,-13.22f,4,.12f,1.24f,oak,"Desk");
        Part(0,Home+.97f,-13.85f,4,.036f,.05f,gold);
        string[] labels={"Compendium","Letter","Register","Calendar"};
        for(int i=0;i<4;i++){
            float x=(i-1.5f)*.93f;
            string color=new[]{teal,paper,"962E46","355987"}[i];
            Part(x,Home+1.15f,-13.4f,.71f,.16f,.69f,color,labels[i]);
            Part(x,Home+1.15f,-13.75f,.64f,.083f,.015f,paper);
            Part(x,Home+1.24f,-13.4f,.26f,.016f,.26f,i==1?"922F3C":gold).transform.Rotate(0,45,0);
        }
        buildingBay=null;
        Furnishing("Study rug");
        for(int i=0;i<3;i++) Part(0,Home+.017f+i*.005f,-14.64f,4.55f-i*.15f,.005f,1.78f-i*.15f,i==1?gold:"7C3341");
        foreach(int side in new[]{-1,1}){
            Furnishing(side<0?"Left desk lamp":"Right desk lamp");
            float x=side*1.73f;
            Part(x,Home+1.46f,-12.83f,.07f,.85f,.07f,gold);
            Part(x,Home+1.86f,-12.83f,.38f,.48f,.38f,"FFE19900","",ball);
            Part(x,Home+2.12f,-12.83f,.41f,.043f,.41f,trim,"",tube);
        }
        buildingBay=null;
    }
}
