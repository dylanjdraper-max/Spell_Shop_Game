using System.Linq;
using UnityEngine;

public partial class Shop
{
    [SerializeField] bool legacyCampaign;
    [SerializeField, Range(1,16)] int electivePreference=4;
    [SerializeField, Range(.1f,3f)] float deliverySeconds=1.2f;
    string SaveKey { get { return legacyCampaign?"BookTerm.v1":"SchoolRush.v1"; } }
    GameObject curls;
    float delivery;
    int detail=-1;
    string problem;

    void OpenCampaign()
    {
        int resume=preview?0:PlayerPrefs.GetInt(SaveKey,0);
        if(legacyCampaign)
        {
            data=new ShopData(Application.streamingAssetsPath,resume);
            return;
        }
        int seed=preview?3112:resume==0?System.Environment.TickCount:PlayerPrefs.GetInt(SaveKey+".seed");
        int weight=resume==0?electivePreference:PlayerPrefs.GetInt(SaveKey+".weight",4);
        var next=new ShopData(Application.streamingAssetsPath,resume,seed,weight);
        // Refuse to reinterpret progress after a data or generator change.
        string history=string.Join("\n",next.Students.Select(v=>string.Join("|",v)+"|"+
            string.Join("/",next.Classes(v).Select(c=>string.Join("|",c)))));
        string signature=Hash128.Compute(history).ToString();
        if(resume>0 && signature!=PlayerPrefs.GetString(SaveKey+".signature"))
            throw new System.IO.InvalidDataException("Saved reading lists differ. Restore the matching game files or select Legacy Campaign for the original game.");
        if(!preview && resume==0)
        {
            PlayerPrefs.SetInt(SaveKey+".seed",seed);
            PlayerPrefs.SetInt(SaveKey+".weight",weight);
            PlayerPrefs.SetString(SaveKey+".signature",signature);
        }
        data=next;
        if(!data.Done) page="Supply list";
    }

    System.Collections.IEnumerator Delivery()
    {
        delivery=deliverySeconds;
        var shelves=items.Values.ToArray();
        var places=shelves.Select(book=>book.transform.position).ToArray();
        while(delivery>0)
        {
            float t=Mathf.Clamp01(1-delivery/deliverySeconds);
            for(int i=0;i<shelves.Length;i++)
                shelves[i].transform.position=Vector3.Lerp(new Vector3(0,2.8f,1),places[i],
                    Mathf.SmoothStep(0,1,t*1.3f-(i%8)*.04f));
            delivery-=Time.deltaTime;
            yield return null;
        }
        for(int i=0;i<shelves.Length;i++) shelves[i].transform.position=places[i];
        page="Supply list";
    }

    void SchedulePage(float mid,float bottom)
    {
        float x=mid-500,y=bottom/2-315;
        Fill(0,0,2*mid,bottom,"08121ECC");
        Fill(x,y,1000,630,cream);
        Fill(x,y,1000,76,ink);
        Text(x+20,y,355,76,data.Student[0],24,amber,true,true);
        Text(x+370,y,610,76,data.SchoolYear,17,cream,true);
        bool first=data.Tutorial && data.Served==0;
        string note=data.Tutorial?data.Student[7]:"Check the professor and mark any loans before you pack.";
        if(first) note=note.Replace("{book}",data.Stock[data.Required(data.Student).Single()][1]);
        Text(x+30,y+80,940,64,note,21,ink,true,true);
        int i=0;
        foreach(var c in data.Classes(data.Student))
        {
            float line=y+150+i++*90;
            Fill(x+25,line,430,2,"D5BB91");
            if(first)
            {
                Text(x+25,line,425,180,"Find Astronomy on the Tab map. Aim at a spine and press E to take it. Return to the counter and press E to deliver.",21,ink,false,true);
                break;
            }
            Text(x+25,line,430,43,data.Course(c),18,ink,true,true);
            Text(x+25,line+43,430,44,"Prof. "+c[2]+"   /   P"+data.Period(c),17,teal,false,true);
        }
        Text(x+480,y+140,490,40,"Packing notes",20,ink,true);
        if(notes.Length==0)
            Text(x+490,y+190,460,150,first?"R returns a book near its shelf.":"Open F and copy your professor’s readings with 1–4. Use Q to return here.",19,ink);
        i=0;
        foreach(string id in notes.Skip(clipboardPage*6).Take(6))
        {
            string state=data.Bag.Contains(id)?"Packed":crossed.Contains(id)?"Skipped":"";
            Text(x+480,y+180+54*i,480,53,(++i)+". "+data.Stock[id][1]+"   "+state,17,ink,false,true);
        }
        string loan=data.Classes(data.Student).Select(data.SupplyNote).FirstOrDefault(n=>n!="");
        Text(x+24,y+508,952,60,loan??(data.Tutorial?"":"School notice   /   Temporary loans expire after this visit."),18,"792A22",true);
        Fill(x,y+570,1000,60,ink);
        Text(x,y+570,1000,60,"E  Close     F  Faculty     Tab  Map     1–6  Skip / restore     Left / Right  Notes",17,cream,true);
    }
}
