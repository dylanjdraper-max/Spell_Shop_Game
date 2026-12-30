using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public partial class Shop
{
    // Walk away from the counter down the runner. Each pair opens towards the counter.
    const float Centre=4.03f, Gap=2.65f;
    static float BayZ(int i) { return -3.2f-Gap*(i/2); }
    static float BayX(int i) { return i%2==0?Centre:-Centre; }
    static readonly string[] cloth={"336F90","A44150","A75731","497650","7A5899","3B8184",
        "92543A","53659B","773E78","3F735E","78822F","394B81","B45F38","597275","7251A1"};
    GameObject focused;
    readonly Dictionary<string,Material> bindings=new Dictionary<string,Material>();

    void Library()
    {
        for(int i=0;i<data.Subjects.Count;i++)
        {
            float x=BayX(i), z=BayZ(i);
            Part(x,1.25f,z,5.64f,2.5f,.27f,trim,"Shelf");
            Part(x,2.47f,z+.14f,5.68f,.25f,.43f,cloth[i],"Shelf");
            Part(x,2.595f,z+.14f,5.73f,.035f,.47f,gold);
            foreach(int side in new[]{-1,1})
                Part(x+side*2.77f,1.22f,z+.19f,.12f,2.44f,.53f,oak,"Shelf");
            for(int row=0;row<4;row++)
            {
                float y=1.84f-row*.5f;
                Part(x,y,z+.21f,5.48f,.065f,.49f,oak,"Shelf");
                Part(x,y,z+.46f,5.48f,.015f,.012f,gold);
                int count=(data.Bays[i].Count+3-row)/4;
                float center=x+((i+row)%3-1)*1.32f;
                foreach(int side in new[]{-1,1})
                {
                    float edge=center+side*(count*.136f+.055f);
                    Part(edge,y+.17f,z+.29f,.085f,.28f,.33f,oak);
                    Part(edge,y+.314f,z+.29f,.095f,.018f,.34f,gold);
                }
                for(int col=0;col<count;col++)
                {
                    string id=data.Bays[i][col*4+row];
                    int series=int.Parse(id.Split('-')[0].Substring(1));
                    int volume=id[id.Length-1]-'0';
                    float height=.335f+.022f*(series%5);
                    float bx=center+(count*.5f-.5f-col)*.272f;
                    var book=Part(bx,y+.033f+height/2,z+.295f,.254f,height,.302f,cloth[i],id);
                    string key=id;
                    Material m;
                    if(!bindings.TryGetValue(key,out m))
                    {
                        m=new Material(finishes[cloth[i]]);
                        m.color=Color.Lerp(Paint(cloth[i]),Paint(series%2==0?"271932":"FFE0A1"),
                            series%4==0?.44f:series%4==1?.04f:.24f);
                        m.SetFloat("_Spine",(series%5+1)*10+volume);
                        bindings.Add(key,m);
                    }
                    book.GetComponent<Renderer>().sharedMaterial=m;
                    items.Add(id,book);
                }
            }
        }
    }
    void FocusBook()
    {
        GameObject next;
        if(!items.TryGetValue(target,out next)) next=null;
        if(next==focused) return;
        if(focused!=null) focused.transform.position-=Vector3.forward*.055f;
        focused=next;
        if(focused!=null) focused.transform.position+=Vector3.forward*.055f;
    }

    void Signs(float scale)
    {
        for(int i=0;i<data.Subjects.Count;i++)
        {
            float z=BayZ(i);
            float distance=eyes.transform.position.z-z;
            if(distance<.6f || distance>5.9f) continue;
            Vector3 p=eyes.WorldToScreenPoint(new Vector3(BayX(i),2.46f,z+.38f));
            if(p.z<=0 || p.y<Screen.height*.54f || p.y>Screen.height*.96f) continue;
            float x=p.x/scale-136,y=(Screen.height-p.y)/scale-19;
            Fill(x,y,272,38,ink);
            Text(x,y,272,38,(char)('A'+i)+"     "+data.Subjects[i],16,amber,true);
        }
    }
    void Reference(float mid,float bottom)
    {
        float x=mid-534,y=bottom/2-312;
        Fill(0,0,mid*2,bottom,"08121EBB");
        Fill(x-4,y-4,1076,632,gold);
        Fill(x,y,1068,624,cream);
        Fill(x,y,1068,74,"692038");
        Text(x+16,y,360,74,data.Alpha?"Faculty directory":"Semester reference",27,cream,true,true);
        Text(x+380,y,672,74,data.SchoolYear,19,amber,true);
        Fill(x,y+74,314,486,"F3DEB6");
        Text(x+14,y+76,290,48,data.Student[0]+"   /   Schedule",18,ink,true,true);
        Text(x+336,y+76,500,48,"Match each course and professor",19,ink,true,true);
        Text(x+835,y+76,220,48,"Page "+(referencePage+1)+" of "+((semester.Length+PageSize-1)/PageSize),18,"85402A",true);
        int i=0;
        foreach(var c in data.Classes(data.Student))
        {
            float line=y+124+i++*109;
            Fill(x+15,line,284,2,"D5BB91");
            Text(x+15,line+5,284,54,data.Course(c),18,ink,true,true);
            Text(x+15,line+59,284,37,"P"+data.Period(c)+"   Prof. "+c[2],18,"85402A",false,true);
        }
        i=0;
        foreach(var c in semester.Skip(referencePage*PageSize).Take(PageSize))
        {
            bool marked=copied.Contains(c[0]);
            float line=y+124+i++*109;
            if(marked) Fill(x+314,line,754,109,"D5E8CD");
            Fill(x+314,line,754,2,"D5BB91");
            Fill(x+333,line+11,36,36,marked?teal:ink);
            Text(x+333,line+11,36,36,i.ToString(),21,cream,true);
            Text(x+382,line+5,660,46,data.Course(c)+(data.Alpha?"   /   Prof. ":"   /   P"+data.Period(c)+"   Prof. ")+c[2],18,ink,true,true);
            Text(x+323,line+49,100,54,marked?"Copied":"Copy",17,marked?teal:"85402A",true);
            int j=0;
            foreach(string id in data.Reading(c))
            {
                var b=data.Stock[id];
                float top=line+44+21*j++;
                Text(x+426,top,535,23,b[1],15,ink,false,true);
                if(data.Owned(id)) Text(x+962,top,98,23,"Owned",15,teal,true);
            }
        }
        Fill(x,y+560,1068,64,ink);
        if(data.Alpha)
        {
            Text(x,y+560,1068,64,"Arrows   Pages     1–4   Copy / erase     F1–F4   Course details     Q   Schedule     E   Close",17,amber,true);
            if(detail>=0 && detail<semester.Length)
            {
                var c=semester[detail];
                Fill(x+12,y+120,295,426,cream);
                Text(x+24,y+125,270,100,data.Course(c),21,ink,true);
                Text(x+24,y+230,270,300,data.Description(c),18,ink);
            }
            return;
        }
        Text(x,y+560,1068,64,"Left / Right   Pages      1–4   Copy or erase      Q   Supply notes      Tab   Clipboard      E   Close",18,amber,true);
    }

    void Directory(float mid,float bottom)
    {
        float x=mid-480,y=bottom/2-315;
        Fill(0,0,2*mid,bottom,"071C24C0");
        Fill(x-3,y-3,966,636,gold);
        Fill(x,y,960,630,cream);
        Fill(x,y,960,68,ink);
        Text(x,y,960,68,"Shop directory     /     "+data.Student[0],25,amber,true);
        Text(x+15,y+68,545,36,"Facing the stacks   /   Counter behind you",18,ink,true);
        for(int i=0;i<data.Subjects.Count;i++)
        {
            float a=x+24+i%2*280,b=y+112+i/2*55;
            Fill(a,b,248,50,ink);
            Fill(a,b,43,50,cloth[i]);
            Text(a,b,43,50,((char)('A'+i)).ToString(),22,cream,true);
            Text(a+43,b,205,50,data.Subjects[i],16,cream,true);
        }
        if(data.Alpha)
        {
            Text(x+590,y+96,320,300,"Match the letters and colors above each shelf. Aim at a spine to read the title.",21,ink);
            Fill(x,y+566,960,64,ink);
            Text(x,y+566,960,64,"Q   Schedule      F   Faculty      Tab   Close",18,cream,true);
            return;
        }
        Text(x+580,y+80,360,40,"CLIPBOARD  /  "+notes.Count(id=>!crossed.Contains(id) && !data.Bag.Contains(id))+" to collect",19,ink,true);
        if(notes.Length==0) Text(x+593,y+145,336,135,"Press F to copy sections from the semester reference. Check Q for personal notes and cross off borrowed books here.",20,ink);
        else
        {
            int i=0;
            foreach(var id in notes.Skip(clipboardPage*ShopData.Capacity).Take(ShopData.Capacity))
            {
                var b=data.Stock[id];
                float line=y+127+i++*70;
                bool packed=data.Bag.Contains(id);
                bool skip=crossed.Contains(id);
                if(packed || skip) Fill(x+579,line,369,68,packed && skip?"F5CFB8":skip?"E8DECA":"D5E8CD");
                Text(x+583,line,363,39,i+".  "+b[1],16,skip?"756452":ink,true,true);
                if(skip) Fill(x+586,line+20,350,2,"875943");
                Text(x+583,line+38,363,29,b[2]+(packed?(skip?"   Return":"   Packed"):skip?"   Skipped":""),15,packed&&!skip?teal:"81432D",false,true);
            }
        }
        Fill(x,y+566,960,64,ink);
        Text(x,y+566,960,64,"1–6   Cross off or restore      Q   Supply list      F   Reference      "+(notes.Length>ShopData.Capacity?"Left / Right   Pages    /    ":"")+"Tab   Close",17,cream,true);
    }
}
