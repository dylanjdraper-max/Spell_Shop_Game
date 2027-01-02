using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public partial class Shop
{
    bool morning;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || SPELLSHOP_DEV
    bool diagnostics;
    void Diagnostics(float mid)
    {
        Fill(mid-340,110,680,112,ink);
        Text(mid-330,115,660,100,"F12    DEVELOPMENT    /    Books v2    /    Read only\n"+
            data.Served+" visits    /    "+data.DailySold+" distributed today    /    "+data.Books.Count(data.Unlocked)+" authorized volumes\n"+
            data.Bag.Count+" carried    /    "+data.Counter.Count+" staged    /    "+(protectSave?"Save protected":recovered?"Backup recovered":"Local profile"),17,cream,true);
    }
#endif
    bool Preparing {get{return morning && !data.Practicing;}}
    bool AtDesk {get{return Preparing || data.Closing;}}
    GameObject sign;
    AudioSource bell;
    readonly List<GameObject> pile=new List<GameObject>();
    int record, volume, selected;
    bool NearCounter {get{
        Vector3 p=counterRoot.InverseTransformPoint(transform.position)+counterPivot;
        return Mathf.Abs(p.y-1)<1.7f && Mathf.Abs(p.x)<2.4f && Mathf.Abs(p.z-2.5f)<3.1f;
    }}

    readonly Dictionary<string,GameObject> seals=new Dictionary<string,GameObject>();
    void SyncSeals()
    {
        foreach(string id in data.Books){
            GameObject seal;
            if(!seals.TryGetValue(id,out seal)){
                var first=items[CopyKey(id,0)].transform;
                var last=items[CopyKey(id,ShopData.Copies-1)].transform;
                var pos=(first.position+last.position)*.5f;
                seal=Part(pos.x,pos.y,pos.z,Vector3.Distance(first.position,last.position)+first.localScale.x,
                    .36f,.3f,"493237","Sealed");
                seal.transform.rotation=items[CopyKey(id,2)].transform.rotation;
                seal.GetComponent<Collider>().enabled=false;
                seal.transform.SetParent(first.parent,true);
                seals.Add(id,seal);
            }
            seal.SetActive(!data.Unlocked(id));
        }
    }

    void FurnishOffice()
    {
        for(int i=0;i<2;i++){
            Furnishing(i==0?"Wand door":"Potion door");
            float x=5.18f+1.18f*i;
            Part(x,1.32f,4.65f,1.12f,2.64f,.2f,trim,i==0?"Wands":"Potion kits");
            Part(x,1.34f,4.53f,1.01f,2.42f,.04f,i==0?teal:"70344A");
            Part(x,1.35f,4.49f,1.08f,.13f,.06f,gold);
            Part(x,1.28f,4.42f,.21f,.26f,.1f,oak);
        }
        Group("Entrance");
        Part(0,1.44f,-24.64f,2.95f,2.88f,.26f,trim,"Front door");
        foreach(int side in new[]{-1,1}){
            float x=side*.67f;
            Part(x,1.38f,-24.48f,1.29f,2.72f,.14f,teal,"Front door");
            Part(x,1.93f,-24.38f,1.08f,1.28f,.07f,"6194A400");
            Part(x,1.93f,-24.32f,.045f,1.28f,.05f,gold);
            Part(x,2.06f,-24.32f,1.1f,.05f,.05f,gold);
            Part(x,.67f,-24.38f,1.08f,.91f,.07f,trim);
            Part(side*.18f,1.14f,-24.27f,.14f,.14f,.14f,gold,"",ball);
            Part(side*.28f,2.01f,-24.22f,.028f,.88f,.028f,gold).transform.Rotate(0,0,side*32);
        }
        sign=Part(0,1.64f,-24.17f,1.36f,.53f,.1f,teal,"Shop sign");
        Part(0,1.64f,-24.105f,1.32f,.49f,.025f,"993443","",PrimitiveType.Cube,sign.transform);
        foreach(int side in new[]{-1,1})
            Part(0,1.64f+side*.19f,-24.08f,1.21f,.021f,.02f,gold,"",PrimitiveType.Cube,sign.transform);
        buildingBay=null;
        if(FindFirstObjectByType<AudioListener>()==null) eyes.gameObject.AddComponent<AudioListener>();
        bell=gameObject.AddComponent<AudioSource>();
        var samples=new float[22050];
        for(int i=0;i<samples.Length;i++){
            float t=i/44100f;
            samples[i]=.23f*Mathf.Exp(-9*t)*(Mathf.Sin(5530*t)+.32f*Mathf.Sin(14745*t));
        }
        bell.clip=AudioClip.Create("Door bell",samples.Length,1,44100,false);
        bell.clip.SetData(samples,0);
    }

    void Morning()
    {
        morning=true;
        flying=false;
        MoveTo(bedside,-64,11);
        ShowStudent();
        Tell("Morning   /   E on the red sign to open. Read the letter or teal book first if you like.");
    }

    void DeskAction()
    {
        if(target=="Bed" && data.Closing){page="Report"; record=data.Served-1;return;}
        if(target=="Shop sign" && Preparing){
            morning=false;
            ShowStudent();
            SaveDraft();
            Tell("Open   /   "+data.Student[0]+" is waiting across the hall.");
            return;
        }
        if(new[]{"Letter","Register","Calendar"}.Contains(target)){
            page=target; record=Mathf.Max(0,data.Served-1); volume=0;
        }
    }

    void RefreshPile()
    {
        foreach(var obj in pile){obj.SetActive(false);Destroy(obj);}
        pile.Clear();
        for(int i=0;i<data.Counter.Count;i++){
            var obj=Part((i%3-1)*.43f,1.083f+.067f*(i/3),2.28f,.066f,.4f,.48f,oak,"Counter");
            obj.transform.rotation=Quaternion.Euler(0,0,90);
            obj.GetComponent<Renderer>().sharedMaterial=bindings[data.Counter[i]];
            obj.transform.SetParent(counterRoot,false);
            obj.transform.localPosition-=counterPivot;
            pile.Add(obj);
        }
    }

    void SubmitStack()
    {
        int lesson=data.Lesson, previous=data.Served;
        Tell(data.Submit());
        if(lesson!=data.Lesson) ResetPractice();
        else if(previous!=data.Served){
            ResetCounter();
            if(data.Closing) Tell("Thank you!   /   Evening. Return upstairs to sleep.");
        }
    }

    void FinishReview()
    {
        if(!data.Closing || page!="Report") return;
        page=null;
        data.OpenDay();
        morning=!data.Done;
        ResetCounter();
        if(morning) Morning();
    }

    string recordParent, bookParent;
    void ToggleCompendium()
    {
        if(page=="Compendium"){page=bookParent;return;}
        bookParent=page;
        page="Compendium";
        volume=Mathf.Clamp(volume,0,Mathf.Max(0,data.Books.Count(data.Unlocked)-1));
    }

    void BrowseBooks()
    {
        var ids=data.Books.Where(data.Unlocked).ToArray();
        if(ids.Length==0) return;
        Browse(ref volume,ids.Length-1);
        int step=Input.GetKeyDown(KeyCode.S)?1:Input.GetKeyDown(KeyCode.W)?-1:0;
        if(step==0) return;
        string subject=data.Stock[ids[volume]][2];
        for(int i=1;i<ids.Length;i++){
            int next=(volume+i*step+ids.Length)%ids.Length;
            if(data.Stock[ids[next]][2]==subject) continue;
            volume=System.Array.FindIndex(ids,id=>data.Stock[id][2]==data.Stock[ids[next]][2]);
            return;
        }
    }
    bool OfficeInput()
    {
        bool exit=Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E);
        if(Input.GetKeyDown(KeyCode.B)){
            if(page=="Records" && recordParent=="Compendium") page=recordParent;
            else ToggleCompendium();
            return true;
        }
        if(page=="Register" || page=="Calendar"){
            if(development && page=="Calendar" && Input.GetKeyDown(KeyCode.P)){
                save.Pennant=(save.Pennant+1)%7;
                DisplayAward(); Persist();
            }
            if(exit) page=null;
            if(page=="Register" && data.Served>0 && Input.GetKeyDown(KeyCode.L)){recordParent=page;page="Records";}
            return true;
        }
        if(page=="Stack"){
            if(exit || Input.GetKeyDown(KeyCode.C)) page=null;
            else if(data.Counter.Count>0){
                Browse(ref selected,data.Counter.Count-1);
                if(Input.GetKeyDown(KeyCode.R)){
                    page=null;
                    if(data.Retrieve(selected)){SyncStock();RefreshCarry();SaveDraft();Tell("Retrieved. Press R at its shelf to return it.");}
                    else Tell("Your hands are full.");
                }
            }
            return true;
        }
        if(page=="Report"){
            if(Input.GetKeyDown(KeyCode.L)){recordParent=page;page="Records";return true;}
            if(exit) page=null;
            if(Input.GetKeyDown(KeyCode.Return)){
                FinishReview();
            }
            return true;
        }
        if(page=="Records"){
            if(exit || Input.GetKeyDown(KeyCode.L)) page=recordParent;
            else Browse(ref record,data.Served-1);
            return true;
        }
        if(page=="Letter"){if(exit) page=null;return true;}
        if(page=="Compendium"){
            if(exit) ToggleCompendium();
            else if(data.Served>0 && bookParent!="Records" && Input.GetKeyDown(KeyCode.L)){
                record=data.Served-1;
                recordParent=page;
                page="Records";
            }else BrowseBooks();
            return true;
        }
        if(page==null && !AtDesk && !data.Done && NearCounter && data.HasList){
            if(Input.GetKeyDown(KeyCode.Return)){SubmitStack();return true;}
            if(Input.GetKeyDown(KeyCode.C)){selected=0;page="Stack";return true;}
        }
        return false;
    }

    bool DeskGUI(float mid,float bottom)
    {
        if(page=="Report"){DayReport(mid,bottom);return true;}
        if(page=="Register" || page=="Calendar" || page=="Records" || page=="Compendium" || page=="Letter" || page=="Stack"){
            float x=mid-455,y=bottom/2-300;
            Fill(0,0,mid*2,bottom,"08121EDD");
            Fill(x-4,y-4,918,608,gold);Fill(x,y,910,600,cream);Fill(x,y,910,80,ink);
            string title="",foot="E   Close";
            if(page=="Stack"){
                title="Counter   /   "+data.Counter.Count+" books";
                foot="A / D   Select      R   Take back      E   Close";
                for(int i=0;i<data.Counter.Count;i++){
                    if(i==selected) Fill(x+25,y+90+i*36,860,36,"F0D097");
                    Text(x+40,y+90+i*36,830,36,data.Stock[data.Counter[i]][1],18,ink,i==selected,true);
                }
            }else if(page=="Register"){
                title="Student register";
                int i=0;
                foreach(var group in data.Students.GroupBy(v=>v[0])){
                    int visits=data.Students.Take(data.Served).Count(v=>v[0]==group.Key);
                    Text(x+60,y+92+46*i++,790,42,group.Key+"     /     "+visits+" visits completed",20,ink,true,true);
                }
                if(data.Served>0) foot="L   Visit history      E   Close";
            }else if(page=="Calendar"){
                foot=development?"P   Choose pennant     /     "+(save.Pennant==0?"None":"Term "+save.Pennant)+"       E   Close":"Term pennants appear automatically     /     E   Close";
                title="Academic calendar    /    Day "+data.Day;
                for(int i=0;i<6;i++){
                    float row=y+110+65*i;
                    bool current=(data.Day-1)/3==i;
                    Fill(x+40,row,830,53,current?teal:"EAD8B7");
                    Text(x+40,row,830,53,"Year "+(i/2+1)+(i%2==0?"     Fall":"     Spring")+"          Days "+(3*i+1)+" to "+(3*i+3)+"          "+(current?"Current term":""),20,current?cream:ink,true);
                }
            }else if(page=="Records"){
                var v=data.Students[record];
                title=v[0]+"   /   Day "+(record/ShopData.PerDay+1)+"   /   Semester "+v[1];
                int row=0;
                foreach(var c in data.Classes(v))
                    Text(x+42,y+96+row++*39,820,38,data.Course(c)+"   /   Prof. "+c[2],20,ink,true,true);
                Text(x+42,y+260,820,38,"BOOKS RECEIVED THIS VISIT",16,teal,true,true);
                var order=data.Distributed[record];
                for(int j=0;j<order.Length;j++)
                    Text(x+42+415*(j/6),y+300+38*(j%6),404,38,data.Stock[order[j]][1],15,ink,false,true);
                foot="A / D   Earlier or later visit      L   Back";
            }else if(page=="Letter"){
                title="Briarwick Academy   /   Authorization";
                Text(x+65,y+125,780,300,"Day "+data.Day+"   /   Briarwick Academy"+"\n\nThe school authorizes you to supply books through Year "+data.Year+".\n\n"+data.Books.Count(data.Unlocked)+" volumes are available. Three students are expected today.\n\nFlip the sign on the entrance doors.",22,ink,false,true);
            }else{
                var ids=data.Books.Where(data.Unlocked).ToArray();
                if(ids.Length==0){Text(x,y+130,910,98,"All subjects are locked. E to close.",21,ink,true);return true;}
                string id=ids[volume];
                title="Merchant's Compendium   /   "+(volume+1)+" of "+ids.Length;
                var art=bindings[id].mainTexture;
                if(art!=null){GUI.color=Color.white;GUI.DrawTextureWithTexCoords(new Rect(x+50,y+112,282,388),art,new Rect(1f/3,0,2f/3,1));}
                var studies=data.Studies(id).ToArray();
                int issued=data.Distributed.Count(order=>order.Contains(id));
                Text(x+377,y+102,475,124,data.Stock[id][1],26,ink,true,true);
                Text(x+377,y+226,475,46,data.Stock[id][2],20,teal,true,true);
                Fill(x+377,y+280,475,2,"D5BB91");
                Text(x+377,y+292,475,38,studies.Length==0?"FROM THE COLLECTION":"RELATED COURSES",15,teal,true,true);
                Text(x+377,y+330,475,118,studies.Length==0?"Independent reading   /   No assigned courses":
                    string.Join("\n",studies.Take(3))+(studies.Length>3?"\n+ "+(studies.Length-3)+" more":""),17,ink,false,true);
                Text(x+377,y+452,475,65,"Copies issued in completed visits    /    "+issued+"\nCollection    /    "+ids.Length+" of "+data.Books.Count+" volumes unlocked",16,teal,false,true);
                foot="A / D   Volumes     W / S   Subjects     "+(data.Served>0 && bookParent!="Records"?"L   Visits     ":"")+"B or E   Return";
            }
            Text(x,y,910,80,title,24,amber,true);
            Fill(x,y+540,910,60,ink);Text(x,y+540,910,60,foot,18,cream,true);
            return true;
        }
        if(!AtDesk) return false;
        Fill(mid-132,67,264,31,ink);
        Text(mid-132,67,264,31,"B    Merchant's Compendium",15,amber,true);
        string action=target=="Shop sign" && Preparing?"E   Flip sign to open":target=="Bed"?(data.Closing?"E   Review the day and sleep":"Bed   /   Rest after closing"):
            target=="Letter"?"E   Read correspondence":target=="Compendium"?"E   Browse Compendium":target=="Register"?"E   Student register":target=="Calendar"?"E   Academic calendar":"";
        string route=transform.position.y>Home?"Descend the spiral and head downstairs":transform.position.y>Loft?"Take either staircase down":"Flip the sign on the entrance doors";
        if(transform.position.y>Home && transform.position.z>-16.1f && Mathf.Abs(transform.position.x)<2.8f)
            route="Desk    /    Compendium     Letter     Students     Calendar";
        if(data.Closing) route=transform.position.y>Home?"Use the bed to review and sleep":"Take the central spiral upstairs to bed";
        Fill(mid-358,18,716,49,ink);
        Text(mid-358,18,716,49,"DAY "+data.Day+(data.Closing?"    /    Evening":"    /    Morning")+"     /     "+route,17,cream,true);
        Fill(mid-3,bottom/2-3,6,6,cream);
        if(action!=""){
            Fill(mid-230,bottom-100,460,54,ink);
            Text(mid-230,bottom-100,460,54,action,19,amber,true);
        }
        return true;
    }
}
