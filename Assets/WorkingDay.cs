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
    bool NearCounter {get{return Mathf.Abs(transform.position.x)<2.4f && Mathf.Abs(transform.position.z-2.5f)<3.1f;}}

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
                seals.Add(id,seal);
            }
            seal.SetActive(!data.Unlocked(id));
        }
    }

    void FurnishOffice()
    {
        for(int i=0;i<2;i++){
            float x=5.18f+1.18f*i;
            Part(x,1.32f,4.65f,1.12f,2.64f,.2f,trim,i==0?"Wands":"Potion kits");
            Part(x,1.34f,4.53f,1.01f,2.42f,.04f,i==0?teal:"70344A");
            Part(x,1.35f,4.49f,1.08f,.13f,.06f,gold);
            Part(x,1.28f,4.42f,.21f,.26f,.1f,oak);
        }
        Part(-4.6f,.5f,2.5f,3.4f,1,1.1f,trim,"Desk");
        Part(-4.6f,1,2.5f,3.55f,.09f,1.2f,oak,"Desk");
        Part(-5.6f,1.14f,2.25f,.72f,.18f,.55f,teal,"Compendium");
        Part(-4.6f,1.09f,2.25f,.64f,.09f,.5f,cream,"Letter");
        Part(-3.6f,1.14f,2.25f,.72f,.18f,.55f,"812F43","Review");
        Part(-4.6f,1.25f,3.4f,3.6f,2.5f,.1f,trim,"Partition");
        Part(-6.36f,1.25f,1.6f,.1f,2.5f,3.6f,trim,"Partition");
        sign=Part(-4.6f,1.65f,3.25f,1.4f,.53f,.1f,teal,"Shop sign");
        Part(-4.6f,1.65f,3.19f,1.31f,.45f,.02f,"8B3232","",PrimitiveType.Cube,sign.transform);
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
        MoveTo(new Vector3(-4.6f,1,.42f),0,0);
        ShowStudent();
        Tell("Morning   /   E on the red sign to open. Read the letter or teal book first if you like.");
    }

    void DeskAction()
    {
        if(data.Closing){
            if(target=="Review" || target=="Desk"){page="Report";record=data.Served-1;}
            return;
        }
        if(target=="Shop sign"){
            morning=false;
            ShowStudent();
            SaveDraft();
            Tell("Open   /   "+data.Student[0]+" is waiting at the counter to your right.");
        }
        if(target=="Letter" || target=="Compendium"){
            page=target; record=Mathf.Max(0,data.Served-1); volume=0;
        }
    }

    void RefreshPile()
    {
        foreach(var obj in pile) Destroy(obj);
        pile.Clear();
        for(int i=0;i<data.Counter.Count;i++){
            var obj=Part((i%3-1)*.43f,1.083f+.067f*(i/3),2.28f,.066f,.4f,.48f,oak,"Counter");
            obj.transform.rotation=Quaternion.Euler(0,0,90);
            obj.GetComponent<Renderer>().sharedMaterial=bindings[data.Counter[i]];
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
            if(data.Closing) Tell("Thank you!   /   Closed. Read the red ledger at the desk left of the counter.");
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

    bool OfficeInput()
    {
        bool exit=Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E);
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
            if(Input.GetKeyDown(KeyCode.L)){page="Records";return true;}
            if(exit || Input.GetKeyDown(KeyCode.Return)){
                FinishReview();
            }
            return true;
        }
        if(page=="Records"){
            if(exit || Input.GetKeyDown(KeyCode.L)) page=data.Closing?"Report":"Compendium";
            else Browse(ref record,data.Served-1);
            return true;
        }
        if(page=="Letter" || page=="Compendium"){
            if(exit) page=null;
            else if(page=="Compendium"){
                Browse(ref volume,data.Books.Count(data.Unlocked)-1);
                if(data.Served>0 && Input.GetKeyDown(KeyCode.L)) page="Records";
            }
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
        if(page=="Records" || page=="Compendium" || page=="Letter" || page=="Stack"){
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
                Text(x+65,y+125,780,300,data.SchoolYear+"\n\nThe school authorizes you to supply books through Year "+data.Year+".\n\n"+data.Books.Count(data.Unlocked)+" volumes are available. Three students are expected today.\n\nTurn the sign above this desk to begin.",22,ink,false,true);
            }else{
                var ids=data.Books.Where(data.Unlocked).ToArray();
                string id=ids[volume];
                title="Merchant's Compendium   /   "+(volume+1)+" of "+ids.Length;
                var art=bindings[id].mainTexture;
                if(art!=null){GUI.color=Color.white;GUI.DrawTextureWithTexCoords(new Rect(x+50,y+112,282,388),art,new Rect(1f/3,0,2f/3,1));}
                Text(x+377,y+130,475,180,data.Stock[id][1],28,ink,true,true);
                Text(x+377,y+314,475,115,data.Stock[id][2]+"\n"+data.Available(id)+" copies on the shelves",19,teal,false,true);
                foot="A / D   Volumes      "+(data.Served>0?"L   Student records      ":"")+"E   Close";
            }
            Text(x,y,910,80,title,24,amber,true);
            Fill(x,y+540,910,60,ink);Text(x,y+540,910,60,foot,18,cream,true);
            return true;
        }
        if(!AtDesk) return false;
        Fill(mid-420,14,840,68,ink);
        Text(mid-420,14,840,68,data.Closing?"CLOSED   /   E at the red ledger left of the counter to review Day "+data.Day:
            "DAY "+data.Day+"    /    Morning     /     Teal book: Compendium     /     Letter: authorization     /     Red sign: open",17,cream,true);
        Fill(mid-3,bottom/2-3,6,6,cream);
        string action=data.Closing?"Review the red ledger at the office desk":target=="Shop sign"?"Flip sign to OPEN":target=="Letter"?"Read school letter":target=="Compendium"?"Browse Compendium":"Aim at the sign above the desk to open";
        Fill(mid-310,bottom-100,620,54,ink);
        Text(mid-310,bottom-100,620,54,Cursor.lockState==CursorLockMode.Locked?"E    /    "+action:"Click to resume",19,amber,true);
        return true;
    }
}
