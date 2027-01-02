using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public partial class Shop
{
    // Local shelf fronts face +Z. The directory projects these same floor coordinates.
    Transform buildingBay;
    readonly Transform[] shelfRoots=new Transform[16];
    Vector3 ShelfCenter(int i){return shelfRoots[i].position;}
    static readonly Vector2[] bays={
        new Vector2(3.35f,-5.6f), new Vector2(-10.05f,1.85f), new Vector2(-10.05f,-4.1f),
        new Vector2(3.35f,-13.3f), new Vector2(-10.05f,-10.05f), new Vector2(10.05f,-9),
        new Vector2(10.05f,-15), new Vector2(-10.05f,-9),
        new Vector2(10.05f,-8.65f), new Vector2(10.05f,-14.5f), new Vector2(10.05f,-20.35f),
        new Vector2(-5.85f,-24.7f), new Vector2(0,-24.7f), new Vector2(5.85f,-24.7f),
        new Vector2(-3.35f,-5.6f), new Vector2(-3.35f,-13.3f)
    };
    static int Subject(int bay){return Mathf.Min(bay,14);}
    static bool Upstairs(int i){return i>=7 && i<=13;}
    static bool RoundBay(int i){return i==0 || i==3 || i>=14;}
    static int Facing(int i){return bays[i].x>8?-90:bays[i].x< -8?90:0;}
    static readonly string[] cloth={"336F90","A44150","A75731","497650","7A5899","3B8184",
        "92543A","53659B","773E78","3F735E","FFF1CD","394B81","B45F38","597275","7251A1"};
    GameObject focused;
    readonly Dictionary<string,Material> bindings=new Dictionary<string,Material>();

    void LoadBindings()
    {
        var shader=Resources.Load<Shader>("BookCloth");
        string file=System.IO.Path.Combine(Application.dataPath,"Bindings.bytes");
        var pack=System.IO.File.Exists(file)?null:Resources.Load<TextAsset>("Bindings");
        using(var reader=new System.IO.BinaryReader(new System.IO.MemoryStream(pack==null?System.IO.File.ReadAllBytes(file):pack.bytes)))
        {
            while(reader.BaseStream.Position<reader.BaseStream.Length)
            {
                string id=reader.ReadString();
                var png=reader.ReadBytes(reader.ReadInt32());
                if(!data.Stock.ContainsKey(id)) continue;
                var atlas=new Texture2D(2,2,TextureFormat.RGB24,true){name=id,wrapMode=TextureWrapMode.Clamp,anisoLevel=4};
                if(!atlas.LoadImage(png,false)) throw new System.IO.InvalidDataException(id);
                if(SystemInfo.SupportsTextureFormat(TextureFormat.DXT5)) atlas.Compress(false);
                atlas.Apply(true,true);
                bindings.Add(id,new Material(shader){name=id,mainTexture=atlas});
            }
        }
        if(pack!=null)Resources.UnloadAsset(pack);
        Debug.Log("Illustrated bindings loaded: "+bindings.Count);
    }
    void OnDestroy()
    {
        foreach(var binding in bindings.Values)
        {
            if(binding.mainTexture!=null) Destroy(binding.mainTexture);
            Destroy(binding);
        }
    }
    static string CopyKey(string id,int copy){return id+"#"+copy;}
    static string TitleId(string key){return key.Substring(0,5);}
    void PlaceBook(int subject,string id,int copy,Vector3 center,float width,float yaw)
    {
        int series=int.Parse(id.Substring(1,2));
        float height=.335f+.022f*(series%5);
        string key=CopyKey(id,copy);
        var book=Part(center.x,center.y+.035f+height/2,center.z,width,height,.29f,cloth[subject],key);
        book.transform.rotation=Quaternion.Euler(0,yaw,0);
        if(!bindings.ContainsKey(id))
        {
            // Retain a playable plain binding when testing a new catalogue entry.
            bindings.Add(id,new Material(finishes[cloth[subject]]));
        }
        book.GetComponent<Renderer>().sharedMaterial=bindings[id];
        items.Add(key,book);
    }

    void Pillar(int bay,float level)
    {
        int i=Subject(bay);
        float z=bays[bay].y;
        // The two language pillars each hold two complete language collections.
        var titles=data.Bays[i].Where(id=>i!=14 || (bay==14)==(int.Parse(id.Substring(1,2))<=6)).ToList();
        Part(0,level+1.2f,z,2.22f,1.2f,2.22f,trim,"Shelf",tube);
        Part(0,level+.14f,z,2.98f,.14f,2.98f,oak,"",tube);
        Part(0,level+.25f,z,3.02f,.019f,3.02f,gold,"",tube);
        Part(0,level+2.48f,z,3.02f,.118f,3.02f,cloth[i],"",tube);
        Part(0,level+2.61f,z,3.08f,.022f,3.08f,gold,"",tube);
        Part(0,level+2.7f,z,2.72f,.07f,2.72f,oak,"",tube);
        int offset=0;
        for(int row=0;row<4;row++)
        {
            float y=level+1.84f-row*.5f;
            Part(0,y,z,2.98f,.033f,2.98f,oak,"",tube);
            Part(0,y-.012f,z,3,.008f,3,gold,"",tube);
            int n=Mathf.CeilToInt((titles.Count-offset)/(4f-row));
            while(offset+n<titles.Count && n>0 && titles[offset+n].Substring(0,3)==titles[offset+n-1].Substring(0,3)) n++;
            for(int t=0;t<n;t++)
            {
                string id=titles[offset++];
                float angle=-360f*t/n;
                for(int c=0;c<ShopData.Copies;c++)
                {
                    float yaw=angle+(2-c)*10.5f;
                    Vector3 radial=Quaternion.Euler(0,yaw,0)*Vector3.forward;
                    PlaceBook(i,id,c,new Vector3(0,y,z)+radial*1.285f,.192f,yaw);
                }
                foreach(int side in new[]{-1,1})
                {
                    var rot=Quaternion.Euler(0,angle+side*27,0);
                    var p=rot*Vector3.forward*1.28f;
                    Part(p.x,y+.19f,z+p.z,.064f,.32f,.3f,oak).transform.rotation=rot;
                    Part(p.x,y+.355f,z+p.z,.075f,.016f,.31f,gold).transform.rotation=rot;
                }
            }
        }
    }

    void Library()
    {
        LoadBindings();
        for(int i=0;i<bays.Length;i++)
        {
            float x=bays[i].x, z=bays[i].y, level=Upstairs(i)?Loft:0;
            if(RoundBay(i))
            {
                buildingBay=shelfRoots[i]=new GameObject(data.Subjects[Subject(i)]).transform;
                Pillar(i,level);
                buildingBay.position=Vector3.right*x;
                buildingBay=null;
                continue;
            }
            buildingBay=shelfRoots[i]=new GameObject(data.Subjects[i]).transform;
            buildingBay.position=new Vector3(x,level,z);
            int offset=0;
            Part(x,level+1.25f,z,5.64f,2.5f,.27f,trim,"Shelf");
            Part(x,level+2.47f,z+.14f,5.68f,.25f,.43f,cloth[i],"Shelf");
            Part(x,level+2.615f,z+.14f,5.73f,.035f,.47f,gold);
            foreach(int side in new[]{-1,1})
                Part(x+side*2.77f,level+1.22f,z+.19f,.12f,2.44f,.53f,oak,"Shelf");
            for(int row=0;row<4;row++)
            {
                float y=level+1.84f-row*.5f;
                Part(x,y,z+.21f,5.48f,.065f,.49f,oak,"Shelf");
                Part(x,y,z+.46f,5.48f,.015f,.012f,gold);
                var titles=data.Bays[i];
                int count=Mathf.CeilToInt((titles.Count-offset)/(4f-row));
                while(offset+count<titles.Count && count>0 &&
                    titles[offset+count].Substring(0,3)==titles[offset+count-1].Substring(0,3)) count++;
                if(count==0) continue;
                float span=Mathf.Min(1.32f,5.22f/count);
                for(int col=0;col<count;col++)
                {
                    string id=titles[offset++];
                    float center=x+((count-1)*.5f-col)*span;
                    for(int c=0;c<ShopData.Copies;c++)
                        PlaceBook(i,id,c,new Vector3(center+(2-c)*span*.177f,y,z+.295f),span*.163f,0);
                    foreach(int side in new[]{-1,1})
                        Part(center+side*span*.464f,y+.175f,z+.29f,.037f,.28f,.31f,oak);
                }
            }
            buildingBay.rotation=Quaternion.Euler(0,Facing(i),0);
            buildingBay=null;
        }
    }
    void FocusBook()
    {
        GameObject next;
        if(!items.TryGetValue(target,out next)) next=null;
        if(next==focused) return;
        if(focused!=null) focused.transform.position-=focused.transform.forward*.055f;
        focused=next;
        if(focused!=null) focused.transform.position+=focused.transform.forward*.055f;
    }

    void Signs(float scale)
    {
        for(int i=0;i<bays.Length;i++)
        {
            float level=ShelfCenter(i).y>=Loft?Loft:0;
            if(Mathf.Abs(eyes.transform.position.y-level-1.55f)>1.2f) continue;
            var sign=ShelfCenter(i)+Vector3.up*(RoundBay(i)?2.46f:1.2f)*shelfRoots[i].localScale.y;
            bool pillar=RoundBay(i);
            var front=pillar?Vector3.ProjectOnPlane(eyes.transform.position-sign,Vector3.up).normalized:
                shelfRoots[i].forward;
            sign+=front*(pillar?1.52f:.38f);
            Vector3 delta=eyes.transform.position-sign;
            if(Vector3.Dot(delta,front)<.1f || delta.magnitude>6 || Physics.Linecast(eyes.transform.position,sign)) continue;
            Vector3 p=eyes.WorldToScreenPoint(sign);
            if(p.z<=0 || p.y<Screen.height*.54f || p.y>Screen.height*.96f) continue;
            float x=p.x/scale-136,y=(Screen.height-p.y)/scale-19;
            Fill(x,y,272,38,ink);
            Text(x,y,272,38,(char)('A'+Subject(i))+"     "+data.Subjects[Subject(i)],16,amber,true);
        }
    }
    void SortTab(float left,float top,bool professor)
    {
        bool active=professorSort==professor;
        Fill(left,top,153,35,active?cream:"401124");
        Text(left,top,153,35,professor?"P   Professor":"S   Subject",17,active?ink:cream,true);
        if(GUI.Button(new Rect(left,top,153,35),"",GUIStyle.none)) SortCatalogue(professor);
    }
    void Reference(float mid,float bottom)
    {
        float x=mid-534,y=bottom/2-312;
        Fill(0,0,mid*2,bottom,"08121EBB");
        const string wine="662139";
        Fill(x-4,y-4,1076,632,gold);
        Fill(x,y,1068,624,wine);
        Fill(x+14,y+50,1040,506,"C49B65");
        Text(x,y+3,730,44,data.Practicing?"BRIARWICK    /    PRACTICE CATALOGUE":
            "BRIARWICK ACADEMY     /     ACADEMIC GUIDE     /     YEAR "+((int.Parse(data.Student[1])+1)/2),20,cream,true);
        SortTab(x+730,y+8,false);
        SortTab(x+893,y+8,true);
        for(int side=0;side<2;side++)
        {
            float left=x+18+side*519;
            Fill(left,y+50,513,500,side==0?"FFF2D4":"FBEAC9");
            Fill(left+(side==0?501:0),y+50,12,500,"EAD4AD");
            Fill(left+452,y+45,38,38,wine);
            Text(left+452,y+46,38,34,(referencePage*2+side+1).ToString(),17,cream,true);
            for(int row=0;row<3;row++)
            {
                int key=side*3+row, index=referencePage*PageSize+key;
                if(index>=semester.Length) break;
                var c=semester[index];
                float line=y+64+row*158;
                bool marked=copied.Contains(c[0]);
                Fill(left+22,line+7,36,39,marked?teal:wine);
                Text(left+22,line+7,36,39,(key+1).ToString(),20,cream,true);
                if(marked) Fill(left+22,line+53,36,4,teal);
                Text(left+68,line,375,28,professorSort?"PROFESSOR "+c[2].ToUpperInvariant():data.Department(c).ToUpperInvariant(),14,marked?teal:wine,true,true);
                if(marked) Text(left+13,line+59,55,22,"Copied",12,teal,true);
                Text(left+68,line+25,426,34,data.Course(c),20,ink,true,true);
                Text(left+68,line+58,426,24,(professorSort?data.Department(c):"Prof. "+c[2])+"     /     Period "+data.Period(c),15,"784331",true,true);
                int j=0;
                foreach(string id in data.Reading(c))
                    Text(left+68,line+83+22*j++,426,23,data.Stock[id][1],data.Stock[id][1].Length>45?13:15,ink,false,true);
                if(row<2) Fill(left+22,line+154,460,1,"CBA56F");
            }
        }
        if(data.Practicing)
            Guide(x+566,y+158,450,220);
        Text(x,y+557,1068,65,"A / D    Spread "+(referencePage+1)+" of "+((semester.Length+PageSize-1)/PageSize)+"       1-6   Copy or erase      Q   Class list      Tab   Clipboard      E   Close",18,cream,true);
    }

    void StairIcon(float x,float y)
    {
        Fill(x,y,21,46,ink);
        for(int step=0;step<6;step++) Fill(x+3,y+5+6*step,15,3,cream);
    }
    const int ClipboardSize=6;
    void Directory(float mid,float bottom)
    {
        float x=mid-480,y=bottom/2-315;
        Fill(0,0,2*mid,bottom,"071C24C0");
        Fill(x-3,y-3,966,636,gold);
        Fill(x,y,960,630,cream);
        Fill(x,y,960,68,ink);
        Text(x,y,960,68,"Shop directory     /     "+data.Student[0],25,amber,true);
        for(int floor=0;floor<2;floor++)
        {
            float top=y+78+floor*238;
            Fill(x+24,top,148,226,"E4CFA8");
            Text(x+183,top,380,28,floor==0?"GROUND FLOOR":"UPPER FLOOR",17,teal,true,true);
            if(floor==1)
            {
                Fill(x+24,top,148,76,"BCA783");
                Fill(x+77,top+76,42,54,"BCA783");
                Text(x+63,top+12,101,40,"Open hall",14,ink,true);
            }
            StairIcon(x+29,top+10);
            StairIcon(x+146,top+140);
            if(floor==0){
                var pos=CounterPoint(new Vector3(0,1,2.5f));
                Text(x+56-pos.x*6.25f,top+24-pos.z*7.05f,84,25,"Counter",13,ink,true);
            }
            int index=0;
            for(int i=0;i<bays.Length;i++)
            {
                if((ShelfCenter(i).y>=Loft)!=(floor==1)) continue;
                float a=x+98-ShelfCenter(i).x*6.25f,b=top+37-ShelfCenter(i).z*7.05f;
                if(!RoundBay(i))
                {

                    var matrix=GUI.matrix; GUIUtility.RotateAroundPivot(shelfRoots[i].eulerAngles.y,new Vector2(a,b));
                    Fill(a-16,b-9,32,18,cloth[i]);GUI.matrix=matrix;
                }
                else for(int dy=-10;dy<=10;dy++)
                {
                    float dx=Mathf.Sqrt(115-dy*dy);
                    Fill(a-dx,b+dy,2*dx,1.2f,cloth[Subject(i)]);
                }
                string letter=((char)('A'+Subject(i))).ToString();
                Text(a-12,b-12,24,24,letter,14,i==10?ink:cream,true);
                if(i==15) continue;
                float line=top+29+index++*24;
                Fill(x+186,line,24,22,cloth[i]);
                Text(x+186,line,24,22,letter,14,cream,true);
                Text(x+219,line,350,23,i==14?"Magical Languages  /  2 pillars":data.Subjects[i],16,ink,true,true);
            }
        }
        Text(x+20,y+540,540,26,"Striped steps = stairs    /    Both plans face away from the counter",14,ink,true);
        Text(x+580,y+80,360,40,"CLIPBOARD  /  "+notes.Count(id=>!crossed.Contains(id) && !data.Packed(id))+" to collect",19,ink,true);
        if(notes.Length==0) Text(x+593,y+145,336,150,"Use F to copy reading lists. Owned books are left out. Check Q for loans and cross off borrowed titles here.",18,ink);
        else
        {
            int i=0;
            foreach(var id in notes.Skip(clipboardPage*ClipboardSize).Take(ClipboardSize))
            {
                var b=data.Stock[id];
                float line=y+127+i++*70;
                bool packed=data.Packed(id);
                bool skip=crossed.Contains(id);
                if(packed || skip) Fill(x+579,line,369,68,packed && skip?"F5CFB8":skip?"E8DECA":"D5E8CD");
                Text(x+583,line,363,39,i+".  "+b[1],b[1].Length>39?14:16,skip?"756452":ink,true,true);
                if(skip) Fill(x+579,line,4,68,"875943");
                Text(x+583,line+38,363,29,b[2]+(packed?(skip?"   Return":"   Packed"):skip?(id==data.Student[6]?"   On loan":"   Skipped"):"   To collect"),14,packed&&!skip?teal:"81432D",false,true);
            }
        }
        if(data.Practicing) Guide(x+575,y+405,372,152);
        Fill(x,y+566,960,64,ink);
        Text(x,y+566,960,64,"1-6   Cross off or restore      Q   Class list      F   Catalogue      "+(notes.Length>ClipboardSize?"A / D   Pages    /    ":"")+"Tab   Close",17,cream,true);
    }
}
