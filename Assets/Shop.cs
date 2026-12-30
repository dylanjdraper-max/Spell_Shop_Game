using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Shop : MonoBehaviour
{
    ShopData data;
    CharacterController player;
    Camera eyes;
    readonly Dictionary<string,GameObject> items = new Dictionary<string,GameObject>();
    float pitch, yaw, until;
    string target, page, notice;
    int selected;
    GameObject pupil;
    const int PageSize=4;
    int referencePage, clipboardPage;
    string[][] semester;
    readonly HashSet<string> copied=new HashSet<string>();
    readonly HashSet<string> crossed=new HashSet<string>();
    string[] notes=new string[0];


    bool preview;
    void Start()
    {
        preview=System.Environment.GetCommandLineArgs().Contains("-shopPreview");
        try { OpenCampaign(); }
        catch(System.Exception ex) { problem=ex.Message; Debug.LogException(ex); return; }
        player = gameObject.AddComponent<CharacterController>();
        player.radius = .29f;
        player.height = 1.8f;
        transform.position = new Vector3(0,1,0);
        eyes = new GameObject("Eyes").AddComponent<Camera>();
        eyes.transform.SetParent(transform, false);
        eyes.transform.localPosition = Vector3.up * .65f;
        eyes.nearClipPlane = .04f;
        Room();
        pitch = 13.5f;
        Application.targetFrameRate=60;
        Library();
        ShowStudent();
        Debug.Log("Spell Shop ready: "+data.Served+" visits completed, "+items.Count+" books on the shelves.");
        Cursor.lockState = CursorLockMode.Locked;
        Tell(data.Done?"Five years complete. All students have graduated.":data.Student[0]+"    /    "+data.SchoolYear);
        if (preview) StartCoroutine(Preview());
    }

    void ShowStudent()
    {
        pupil.SetActive(!data.Done);
        if(data.Done) return;
        semester=data.DirectorySections().ToArray();
        detail=-1;
        if(curls!=null) curls.SetActive(data.Tutorial);
        bool mira=data.Student[0]=="Mira Finch";
        pupil.GetComponent<Renderer>().material.color=Paint(mira?"343157":"216765");
        float growth=1f+.045f*((int.Parse(data.Student[1])-1)/2);
        pupil.transform.localScale=new Vector3(mira?.66f:.73f,.94f*growth,.5f);
        pupil.transform.position=new Vector3(0,1.02f+.47f*(growth-1),3.4f);
    }

    void Tell(string message) { notice = message; until = Time.time + 6; }

    string Inspect(string id)
    {
        var row=data.Stock[id];
        return row[2]+(data.Alpha?"   /   "+data.Copies(id)+" in stock":"")+"\n"+row[1];
    }

    void ToggleSection(string[] section)
    {
        if(!copied.Add(section[0])) copied.Remove(section[0]);
        notes=semester.Where(c=>copied.Contains(c[0])).SelectMany(data.Reading)
            .Where(id=>!data.Owned(id)).Distinct().OrderBy(id=>id).ToArray();
        crossed.IntersectWith(notes);
        clipboardPage=0;
    }

    static void Browse(ref int index,int last)
    {
        if(Input.GetKeyDown(KeyCode.LeftArrow)) index=index==0?last:index-1;
        if(Input.GetKeyDown(KeyCode.RightArrow)) index=index==last?0:index+1;
    }

    void Use()
    {
        switch (target)
        {
            case "Supply list":
                page="Supply list";
                break;
            case "Course register":
            case "Ledger":
                page=target;
                break;
            case "Counter":
            case "Student":
                int previous=data.Served;
                string day=data.Student[1];
                Tell(data.Submit());
                if(previous!=data.Served)
                {
                    copied.Clear();
                    crossed.Clear();
                    notes=new string[0];
                    referencePage=clipboardPage=0;
                    foreach(var item in items) item.Value.SetActive(data.Copies(item.Key)>0);
                    selected=0;
                    if(!preview){PlayerPrefs.SetInt(SaveKey,data.Served); PlayerPrefs.Save();}
                    if(!data.Done)
                    {
                        if(data.Alpha && day!=data.Student[1]) StartCoroutine(Delivery());
                        else page="Supply list";
                    }
                }
                ShowStudent();
                break;
            default:
                if (!items.ContainsKey(target)) return;
                if (data.Take(target)) items[target].SetActive(false);
                else Tell("All six slots are full.");
                break;
        }
    }

    void Update()
    {
        if(data==null || delivery>0) return;
        if (data.Done && Input.GetKeyDown(KeyCode.Return)) { PlayerPrefs.DeleteKey(SaveKey); PlayerPrefs.Save(); UnityEngine.SceneManagement.SceneManager.LoadScene(0); return; }
        if (!data.Done && Input.GetKeyDown(KeyCode.Q)) { page=page=="Supply list"?null:"Supply list"; return; }
        if (!data.Done && Input.GetKeyDown(KeyCode.F)) { page=page=="Course register"?null:"Course register"; return; }
        if (!data.Done && Input.GetKeyDown(KeyCode.Tab)) {page=page=="Directory"?null:"Directory"; return;}
        if (page != null)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)) page = null;
            else if(page=="Course register")
            {
                if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)) detail=-1;
                Browse(ref referencePage,(semester.Length-1)/PageSize);
                for(int i=0;i<PageSize;i++)
                {
                    int index=referencePage*PageSize+i;
                    if(data.Alpha && index<semester.Length && Input.GetKeyDown((KeyCode)((int)KeyCode.F1+i))) detail=detail==index?-1:index;
                    if(index<semester.Length && Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))
                        ToggleSection(semester[index]);
                }
            }
            else if(page=="Directory" || (data.Alpha && page=="Supply list"))
            {
                Browse(ref clipboardPage,(notes.Length-1)/ShopData.Capacity);
                for(int i=0;i<ShopData.Capacity;i++)
                {
                    int index=clipboardPage*ShopData.Capacity+i;
                    if(index<notes.Length && Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))
                        if(!crossed.Add(notes[index])) crossed.Remove(notes[index]);
                }
            }
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
        if (Input.GetMouseButtonDown(0)) Cursor.lockState = CursorLockMode.Locked;
        if (Cursor.lockState != CursorLockMode.Locked || data.Done) return;
        yaw += Input.GetAxis("Mouse X")*2;
        pitch = Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2,-85,85);
        transform.rotation = Quaternion.Euler(0,yaw,0);
        eyes.transform.localRotation = Quaternion.Euler(pitch,0,0);
        var move = new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
        if(player.enabled) player.SimpleMove(transform.TransformDirection(Vector3.ClampMagnitude(move,1))*(Input.GetKey(KeyCode.LeftShift)?5.7f:3.4f));
        RaycastHit hit;
        target = Physics.Raycast(eyes.transform.position,eyes.transform.forward,out hit,3.2f)
            ? hit.collider.name : "";
        FocusBook();
        for (int i=0; i<ShopData.Capacity; i++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) selected = i;
        if (Input.GetKeyDown(KeyCode.E)) Use();
        if (Input.GetKeyDown(KeyCode.R) && selected < data.Bag.Count)
        {
            string id = data.Bag[selected];
            if (Vector3.Distance(eyes.transform.position,items[id].transform.position) > 2.7f)
            {
                Tell("Walk back to the item's place on its shelf.");
                return;
            }
            items[id].SetActive(true);
            data.Bag.RemoveAt(selected);
            selected = 0;
        }
    }

    System.Collections.IEnumerator Preview()
    {
        Application.runInBackground=true;
        while (!UnityEngine.Rendering.SplashScreen.isFinished) yield return null;
        yield return new WaitForSeconds(1);
        until=Time.time+5;
        pitch=13.5f; yaw=0;
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot("Shop.png");
        yield return new WaitForSeconds(.6f);
        page="Supply list";
        yield return new WaitForSeconds(.35f);
        ScreenCapture.CaptureScreenshot("Supply.png");
        yield return new WaitForSeconds(.5f);
        page="Course register";
        yield return new WaitForSeconds(.4f);
        ScreenCapture.CaptureScreenshot("Register.png");
        yield return new WaitForSeconds(1);
        foreach(var section in data.Classes(data.Student)) ToggleSection(section);
        if(data.Student[6]!="") crossed.Add(data.Student[6]);
        page="Directory";
        yield return new WaitForSeconds(.35f);
        ScreenCapture.CaptureScreenshot("Guide.png");
        yield return new WaitForSeconds(.5f);
        page=null;
        until=0;
        int reachable=0;
        foreach(string id in data.Books)
        {
            Vector3 center=items[id].transform.position;
            RaycastHit hit;
            if(Physics.Raycast(center+Vector3.forward*1.65f,Vector3.back,out hit,2) && hit.collider.name==id) reachable++;
        }
        Debug.Log("Accessible book spines: "+reachable);
        player.enabled=false;
        transform.position=new Vector3(4.10f,.91f,.18f);
        yaw=180; pitch=1;
        transform.rotation=Quaternion.Euler(0,yaw,0);
        eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
        yield return new WaitForSeconds(.4f);
        ScreenCapture.CaptureScreenshot("Stacks.png");
        yield return new WaitForSeconds(.6f);
        Application.Quit();
    }

    const string ink="12242B", cream="FFF1D1", amber="FFCE78";
    void Fill(float x,float y,float w,float h,string color)
    {
        GUI.color=Paint(color);
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        GUI.color=Color.white;
    }
    void Text(float x,float y,float w,float h,string text,int size,string color=cream,bool bold=false,bool left=false)
    {
        var style=new GUIStyle(GUI.skin.label){fontSize=size,wordWrap=true,
            alignment=left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter,
            fontStyle=bold?FontStyle.Bold:FontStyle.Normal};
        style.normal.textColor=Paint(color);
        GUI.Label(new Rect(x,y,w,h),text,style);
    }
    void OnGUI()
    {
        if(problem!=null) { GUI.Label(new Rect(25,25,Screen.width-50,180),problem); return; }
        if (data==null) return;
        float scale=Mathf.Min(Screen.width/1120f,Screen.height/720f);
        float mid=Screen.width/scale/2;
        float bottom=Screen.height/scale;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        if(data.Alpha && page=="Supply list" && !data.Done){ SchedulePage(mid,bottom); return; }
        if(page=="Directory"){ Directory(mid,bottom); return; }
        if(page=="Course register"){ Reference(mid,bottom); return; }
        if(page!=null || data.Done)
        {
            Fill(0,0,mid*2,bottom,"08121EBB");
            float x=mid-476,y=bottom/2-296;
            Fill(x-5,y-5,962,602,gold);
            Fill(x,y,952,592,cream);
            Fill(x,y,952,110,ink);
            Text(x,y+10,952,40,data.Done?"SHOP CLOSED":data.SchoolYear,21,amber,true);
            Text(x,y+46,952,50,data.Done?"All students served":page+"   /   "+data.Student[0],30,cream,true);
            if(data.Done) Text(x,y+218,952,120,notice,26,ink,true);
            else
            {
                bool ledger=page=="Ledger";
                int count=data.Required(data.Student).Count;
                Text(x+32,y+110,888,46,
                    ledger?"PURCHASE HISTORY    /    Previously purchased books in this semester's classes":
                    "FOUR CLASSES    /    "+count+" new books    /    Read the notes before packing",18,"85402A",true,true);
                int i=0;
                foreach(var c in data.Classes(data.Student))
                {
                    float line=y+156+94*i++;
                    Fill(x+32,line,888,2,"D5BB91");
                    Text(x+32,line+6,300,48,data.Course(c),20,ink,true,true);
                    Text(x+32,line+52,300,30,"P"+data.Period(c)+"   Prof. "+c[2],17,"85402A",false,true);
                    if(!ledger)
                    {
                        string note=data.SupplyNote(c);
                        if(note!="") Fill(x+337,line+4,581,86,"F5DBA8");
                        Text(x+350,line,560,92,note==""?data.Stock[c[3]][2]:note,19,note==""?ink:"792A22",note!="",true);
                        continue;
                    }
                    int j=0;
                    foreach(string id in data.Reading(c))
                    {
                        if(!data.Owned(id)) continue;
                        var book=data.Stock[id];
                        float top=line+3+29*j++;
                        Text(x+350,top,472,29,book[1],16,ink,false,true);
                        Text(x+826,top,96,29,"Owned",16,"317557",true);
                    }
                    if(j==0) Text(x+350,line,500,90,"No previous purchases for this class",17,ink,false,true);
                }
            }
            Fill(x,y+536,952,56,ink);
            Text(x,y+536,952,56,data.Done?"ENTER    Play again":"F   Semester reference       Tab   Clipboard       E   Close",21,amber,true);
            return;
        }
        Signs(scale);
        if(Time.time<until)
        {
            Fill(mid-462,16,924,56,ink);
            Text(mid-450,16,900,56,notice,21,cream,true);
        }
        float cy=bottom/2;
        Fill(mid-5,cy-5,10,10,ink);
        Fill(mid-3,cy-3,6,6,cream);
        string prompt="";
        if(items.ContainsKey(target??"")) prompt=Inspect(target)+"\nE    Take";
        else if(target=="Student" || target=="Counter") prompt="E    Present entire order";
        else if(target=="Course register") prompt="E    Semester reference";
        else if(target=="Supply list" || target=="Ledger") prompt="E    "+target;
        if(Cursor.lockState!=CursorLockMode.Locked) prompt="Click to resume";
        if(prompt!="")
        {
            int h=prompt.Contains("\n")?120:48;
            Fill(mid-310,cy+28,620,h,ink);
            Fill(mid-310,cy+28,5,h,gold);
            Text(mid-302,cy+28,604,h,prompt,19,amber,true);
        }
        if(selected<data.Bag.Count)
        {
            Fill(mid-355,bottom-187,710,72,ink);
            Text(mid-350,bottom-187,700,72,Inspect(data.Bag[selected]),20);
        }
        for(int i=0;i<ShopData.Capacity;i++)
        {
            float x=mid-270+i*90;
            Fill(x,bottom-108,82,48,i==selected?amber:ink);
            Text(x,bottom-108,82,48,(i+1)+"   "+(i<data.Bag.Count?data.Bag[i][0].ToString():"-"),20,i==selected?ink:cream,true);
        }
        Fill(0,bottom-46,mid*2,46,ink);
        Text(mid-550,bottom-46,1100,46,"WASD  Walk    Shift  Run    Q  List    F  Reference    Tab  Map    E  Use    1-6  Select    R  Return    Esc  Mouse",17,cream,true);
    }
}
