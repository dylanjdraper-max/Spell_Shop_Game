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
    string target, notice;

    GameObject pupil;
    const int PageSize=6;
    int referencePage, clipboardPage;
    string[][] semester;
    readonly HashSet<string> copied=new HashSet<string>();
    readonly HashSet<string> crossed=new HashSet<string>();
    string[] notes=new string[0];

    const string SaveKey="BookTerm.v3";
    const string ReportKey=SaveKey+".report";
    readonly List<string> packedCopies=new List<string>();
    void SyncStock()
    {
        RefreshPile();
        SyncSeals();
        packedCopies.Clear();
        foreach(var pair in items)
        {
            string id=TitleId(pair.Key);
            pair.Value.SetActive(data.Unlocked(id) && pair.Key[6]-'0'>=data.SoldToday(id)+(data.Counter.Contains(id)?1:0));
        }
        foreach(string id in data.Bag)
        {
            string key=CopyKey(id,data.SoldToday(id)+packedCopies.Count(k=>TitleId(k)==id));
            packedCopies.Add(key);
            items[key].SetActive(false);
        }
    }
    const string DraftKey=SaveKey+".draft";
    bool preview,confirmNew;
    static bool resetHandled;
    void Start()
    {
        preview=System.Environment.GetCommandLineArgs().Contains("-shopPreview");
        Debug.Log("The Spell Shop 0.0.6 pre-alpha");
        LoadProgress();
        Application.targetFrameRate=60;
        if(!preview){
            Pointer(true);
            var backdrop=gameObject.AddComponent<Camera>();
            backdrop.clearFlags=CameraClearFlags.SolidColor;
            backdrop.backgroundColor=Paint(ink);
            return;
        }
        choosing=false;
        StartWorld();
    }
    void StartWorld()
    {
        var backdrop=GetComponent<Camera>();
        if(backdrop!=null) Destroy(backdrop);
        if(!preview && !resetHandled && System.Environment.GetCommandLineArgs().Contains("-freshShop"))
        {
            ClearCampaign();
            resetHandled=true;
        }

        data = new ShopData(Application.streamingAssetsPath,save.Served, save.Closing);
        data.Development=development;
        if(!development) save.Pennant=data.Served/9;
        player = gameObject.AddComponent<CharacterController>();
        player.radius = .29f;
        player.height = 1.8f;
        transform.position = new Vector3(0,1,0);
        eyes = new GameObject("Eyes").AddComponent<Camera>();
        eyes.transform.SetParent(transform, false);
        eyes.transform.localPosition = Vector3.up * .65f;
        eyes.nearClipPlane = .04f;
        Room();
        FurnishOffice();
        pitch = 13.5f;
        Application.targetFrameRate=60;
        Library();
        IndexObjects();
        InitPlan();
        pupil.transform.SetParent(counterRoot,true);
        MoveTo(CounterStart,CounterYaw,13.5f);
        string draft=save.Draft;
        professorSort=save.ProfessorSort;
        string practiceDraft=save.Practice;
        if(draft.StartsWith("0|Practice order|"))
        {
            practiceDraft=draft.Replace("0|Practice order|","0|Charlene|");
            save.Draft="";
            draft="";
        }
        bool resumed=!preview && data.Restore(draft,copied,crossed);
        if (resumed) notes=data.Checklist(copied);
        SyncStock();
        morning=!resumed && !data.Closing && !data.Done && data.Served%ShopData.PerDay==0;
        ShowStudent();
        Debug.Log("Spell Shop ready: "+(data.Practicing?"practice, ":"")+data.Served+" visits completed, "+items.Count+" physical copies, "+items.Values.Count(o=>o.activeSelf)+" on shelves, "+data.Bag.Count+" packed.");
        Cursor.lockState = CursorLockMode.Locked;
        Tell(data.Done?"Six semesters complete.":data.Student[0]+"    /    "+(data.HasList?"Inventory restored    /    Q   Read class list":"Aim at the sheet and press E or left-click to collect the class list"));
        if(morning) Morning();
        if(!preview && !data.Done && !data.Closing && (practiceDraft!="" ||
            System.Environment.GetCommandLineArgs().Contains("-shopPractice"))) StartPractice(practiceDraft);
        if(data.Closing) MoveTo(CounterStart,CounterYaw+180,0);
        if(!preview && !development && !save.Started){save.Started=true; Persist();}
        if (preview) StartCoroutine(Preview());
        else Pointer(false);
    }

    void ShowStudent()
    {
        RefreshCarry();
        sign.transform.localRotation=Quaternion.Euler(0,AtDesk?0:180,0);
        pupil.SetActive(!AtDesk && !data.Done);
        if(pupil.activeSelf) bell.Play();
        if(data.Done || data.Closing) return;
        semester=data.Catalogue(professorSort);
        int visitor=data.Practicing?9:data.Served%9;
        brooch.SetActive(visitor==9 || visitor==2 || visitor==5 || visitor==8);
        glasses.SetActive(visitor==9 || visitor==1 || visitor==4 || visitor==5 || visitor==7);
        ribbons.SetActive(visitor==9 || visitor==0 || visitor==4 || visitor==8);
        pupil.GetComponent<Renderer>().material.color=Paint(new[]{"343157","216765","97465D","573F72","9D572B","466339","75463F","2D597F","933D43","A96023"}[visitor]);
        float growth=data.Practicing?1f:1f+.045f*((int.Parse(data.Student[1])-1)/2);
        pupil.transform.localScale=new Vector3(visitor%2==0?.66f:.73f,.94f*growth,.5f);
        pupil.transform.localPosition=new Vector3(0,1.02f+.47f*(growth-1),3.4f)-counterPivot;
    }

    void Tell(string message) { notice = message; until = Time.time + 6; }

    void ToggleSection(string[] section)
    {
        if(!copied.Add(section[0])) copied.Remove(section[0]);
        notes=data.Checklist(copied);
        crossed.IntersectWith(notes);
        clipboardPage=0;
        SaveDraft();
    }

    static void Browse(ref int index,int last)
    {
        if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) index=index==0?last:index-1;
        if(Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) index=index==last?0:index+1;
    }

    bool Interact(bool key,bool click)
    {
        if(page!=null || (!key && !click)) return false;
        Use();
        return true;
    }
    void Use()
    {
        if(target=="Compendium"){ToggleCompendium();return;}
        if(AtDesk){DeskAction();return;}
        switch (target)
        {
            case "Class list":
                if(data.Collect(ShopData.ClassList))
                {
                    RefreshCarry();
                    SaveDraft();
                    until=0;
                    page=ShopData.ClassList;
                }
                break;
            case "Course register":
            case "Ledger":
                if(target=="Ledger" && !data.HasList) Tell("Collect the class list before checking purchase history.");
                else page=target;
                break;
            case "Counter":
            case "Student":
                if(!data.HasList) Tell("Take the class list first.");
                else if(data.Deposit()){
                    SyncStock(); RefreshCarry(); SaveDraft();
                    Tell(data.Counter.Count+" on counter    /    C   Review    /    Enter   Submit");
                }
                else Tell("C   Review stack    /    Enter   Submit");

                break;
            default:
                if (!items.ContainsKey(target)) return;
                if (items[target].activeSelf && data.Take(TitleId(target)))
                {
                    packedCopies.Add(target);
                    items[target].SetActive(false);
                    RefreshCarry();
                    SaveDraft();
                }
                else Tell("Already packed or hands full. E at the counter deposits your books.");
                break;
        }
    }

    void InventoryPanel(float x,float y,float width,bool active,string label,string value)
    {
        Fill(x,y,width,72,active?amber:teal);
        Fill(x+2,y+2,width-4,68,ink);
        Text(x+14,y+3,width-28,25,label+(active?"      /      Wheel to cycle":""),15,active?amber:"9ACCC4",true,true);
        Text(x+14,y+26,width-28,43,value,17,cream,true,true);
    }

    GameObject stack;
    void RefreshCarry()
    {
        sheet.SetActive(!Preparing && !data.Done && !data.Closing && !data.HasList);
        if(stack!=null) Destroy(stack);
        if(data.Bag.Count==0) return;
        // Construct in camera space. All pieces are decorative and have no active colliders.
        stack=new GameObject("Carried books");
        var root=stack.transform;
        Part(.014f,-.028f,-.045f,.043f,.045f,.096f,teal,"",ball,root).transform.Rotate(-24,0,0);
        Part(.009f,-.014f,-.016f,.047f,.013f,.025f,gold,"",ball,root);
        Part(0,-.008f,-.005f,.064f,.02f,.052f,"CF895F","",ball,root);
        for(int j=0;j<4;j++)
            Part(-.029f,-.004f,-.022f+.011f*j,.017f,.013f,.009f,"EFA87A","",ball,root);
        for(int i=0;i<data.Bag.Count;i++)
        {
            string id=data.Bag[i];
            var volume=new GameObject(id).transform;
            volume.SetParent(root,false);
            var book=Part(0,.005f,0,.01f,.081f,.058f,paper,"",PrimitiveType.Cube,volume);
            book.transform.localRotation=Quaternion.LookRotation(Vector3.back,Vector3.left);
            book.GetComponent<Renderer>().sharedMaterial=bindings[id];
            volume.localPosition=Vector3.up*i*.0102f;
            volume.localRotation=Quaternion.Euler(0,(i%3-1)*5,0);
        }
        root.SetParent(eyes.transform,false);
        root.localRotation=Quaternion.Euler(-8,-14,-4);
        root.localScale=Vector3.one*.78f;
    }
    void LateUpdate()
    {
        if(stack==null) return;
        stack.SetActive(!architect && page==null && !data.Done);
        float sway=player.enabled?Mathf.Clamp01(player.velocity.magnitude/4):0;
        stack.transform.localPosition=new Vector3(Mathf.Min(.121f,.071f*eyes.aspect),
            -.038f-.0005f*data.Bag.Count+.002f*sway*Mathf.Sin(Time.time*10),.194f);
    }

    void ResetCounter()
    {
        copied.Clear();
        crossed.Clear();
        notes=new string[0];
        referencePage=clipboardPage=0;
        if(data.Closing) morning=false;
        if(!development && !data.Practicing && save.Pennant!=data.Served/9){
            save.Pennant=data.Served/9;
            DisplayAward();
        }
        SyncStock();
        if(!preview)
        {
            save.Draft="";
            save.Served=data.Served;
            save.Started=true;
            save.Closing=data.Closing;
            Persist();
        }
        page=null;
        ShowStudent();
    }

    float vertical;
    Vector3 walking;
    void Walk(Vector3 desired,bool jump=false)
    {
        float dt=preview?1f/60f:Mathf.Min(Time.deltaTime,.05f);
        walking=Vector3.MoveTowards(walking,desired,38*dt);
        if(player.isGrounded && vertical<=0) vertical=jump?7.4f:-4f;
        vertical-=18*dt;
        var flags=player.Move((walking+Vector3.up*vertical)*dt);
        if((flags&CollisionFlags.Above)!=0) vertical=Mathf.Min(vertical,0);
        if((flags&CollisionFlags.Below)!=0) vertical=0;
    }

    void Update()
    {
        if(preview || ArchitectInput() || Menus() || data==null) return;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || SPELLSHOP_DEV
        if(development && Input.GetKeyDown(KeyCode.F12)){diagnostics=!diagnostics;return;}
        if(diagnostics) return;
#endif
        if(!development && Input.GetKeyDown(KeyCode.F9)) {confirmNew=!confirmNew;return;}
        if(confirmNew)
        {
            if(Input.GetKeyDown(KeyCode.Escape)) confirmNew=false;
            if(Input.GetKeyDown(KeyCode.Return))
            {
                if (ClearCampaign()) UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            }
            return;
        }
        if((page==null || page=="Help") && Input.GetKeyDown(KeyCode.H)) {page=page=="Help"?null:"Help";return;}
        if(data.Practicing && (Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.T)))
        {
            data.EndPractice(Input.GetKeyDown(KeyCode.T));
            ResetPractice();
            return;
        }
        if(page=="Help")
        {
            if(!data.Practicing && !data.Closing && !data.Done && Input.GetKeyDown(KeyCode.Return)){if(flying) Fly(false);StartPractice();}
            else if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E)) page=null;
            return;
        }
        if(OfficeInput()) return;
        if(!flying && (page!=null || Cursor.lockState!=CursorLockMode.Locked)) {walking=Vector3.zero; Walk(Vector3.zero);}
        if (data.Done && !data.Closing && Input.GetKeyDown(KeyCode.Return))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            return;
        }
        if (!AtDesk && !data.Done && (Input.GetKeyDown(KeyCode.Q) ||
            (page==null && data.ItemsActive && data.CurrentItem==ShopData.ClassList && Input.GetMouseButtonDown(1))))
        {
            if(!data.HasList) {page=null; Tell("Pick up the white class list at the counter with E or left-click.");}
            else page=page==ShopData.ClassList?null:ShopData.ClassList;
            return;
        }
        if (!AtDesk && !data.Done && Input.GetKeyDown(KeyCode.F)) { page=page=="Course register"?null:"Course register"; return; }
        if (!AtDesk && !data.Done && Input.GetKeyDown(KeyCode.Tab)) {page=page=="Directory"?null:"Directory"; return;}
        if (!AtDesk && !data.Done && Input.GetKeyDown(KeyCode.L))
        {
            if(data.HasList) page=page=="Ledger"?null:"Ledger";
            else {page=null; Tell("Collect the class list before checking purchase history.");}
            return;
        }
        if (page != null)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)) page = null;
            else if(page=="Course register")
            {
                if(Input.GetKeyDown(KeyCode.S)) SortCatalogue(false);
                if(Input.GetKeyDown(KeyCode.P)) SortCatalogue(true);
                Browse(ref referencePage,(semester.Length-1)/PageSize);
                for(int i=0;i<PageSize;i++)
                {
                    int index=referencePage*PageSize+i;
                    if(index<semester.Length && Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))
                        ToggleSection(semester[index]);
                }
            }
            else if(page=="Directory")
            {
                Browse(ref clipboardPage,(notes.Length-1)/ClipboardSize);
                for(int i=0;i<ClipboardSize;i++)
                {
                    int index=clipboardPage*ClipboardSize+i;
                    if(index<notes.Length && Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))
                    {
                        if(!crossed.Add(notes[index])) crossed.Remove(notes[index]);
                        SaveDraft();
                    }
                }
            }
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
        bool click=Input.GetMouseButtonDown(0);
        if(click && Cursor.lockState!=CursorLockMode.Locked) { Cursor.lockState=CursorLockMode.Locked; return; }
        if (Cursor.lockState != CursorLockMode.Locked || (data.Done && !data.Closing)) return;
        yaw += Input.GetAxis("Mouse X")*2;
        pitch = Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2,-85,85);
        transform.rotation = Quaternion.Euler(0,yaw,0);
        eyes.transform.localRotation = Quaternion.Euler(pitch,0,0);
        var move = new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
        if(development && flying){
            float lift=(Input.GetKey(KeyCode.Space)?1:0)-(Input.GetKey(KeyCode.LeftControl)?1:0);
            transform.position+=(eyes.transform.TransformDirection(move)+Vector3.up*lift)*Time.deltaTime*(Input.GetKey(KeyCode.LeftShift)?12:5);
        }else Walk(transform.TransformDirection(Vector3.ClampMagnitude(move,1))*(Input.GetKey(KeyCode.LeftShift)?5.7f:3.4f),Input.GetKeyDown(KeyCode.Space));
        RaycastHit hit;
        target = Physics.Raycast(eyes.transform.position,eyes.transform.forward,out hit,3.2f)
            ? hit.collider.name : "";
        FocusBook();
        if(AtDesk){Interact(Input.GetKeyDown(KeyCode.E),click);return;}
        float wheel=Input.mouseScrollDelta.y;
        bool books=Input.GetKeyDown(KeyCode.Alpha1), tools=Input.GetKeyDown(KeyCode.Alpha2);
        if(books || tools || wheel!=0)
        {
            data.Select(tools || (!books && data.ItemsActive),wheel>0?-1:wheel<0?1:0);
            SaveDraft();
        }
        if (Interact(Input.GetKeyDown(KeyCode.E),click)) return;
        if (Input.GetKeyDown(KeyCode.R) && !data.ItemsActive && data.Bag.Count>0)
        {
            string id = packedCopies[data.BookIndex];
            if (Vector3.Distance(eyes.transform.position,items[id].transform.position) > 2.7f)
            {
                Tell("Walk back to the item's place on its shelf.");
                return;
            }
            items[id].SetActive(true);
            packedCopies.RemoveAt(data.BookIndex);
            data.ReturnBook();
            RefreshCarry();
            SaveDraft();
        }
    }

    // Flood both floors at standing height, starting at the counter and upper landing.
    HashSet<Vector2Int> Walkable(int floor)
    {
        var seen=new HashSet<Vector2Int>();
        var queue=new Queue<Vector2Int>();
        queue.Enqueue(floor==2?new Vector2Int(17,-63):new Vector2Int(0,floor==0?0:-59));
        var steps=new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down};
        while(queue.Count>0)
        {
            var cell=queue.Dequeue();
            if(seen.Contains(cell) || Mathf.Abs(cell.x)>40 || cell.y< -98 || cell.y>18) continue;
            var foot=new Vector3(cell.x*.25f,LevelHeight(floor),cell.y*.25f);
            if(floor<2 && Mathf.Abs(foot.x+StairX)<1.56f && foot.z< -13.3f && foot.z> -22.3f) continue;
            if(floor<2 && Mathf.Abs(foot.x-StairX)<1.56f && foot.z> -5.6f && foot.z<3.4f) continue;
            RaycastHit ground;
            if(!Physics.Raycast(foot+Vector3.up*.15f,Vector3.down,out ground,.25f) || ground.collider.name!="Floor") continue;
            if(Physics.CheckCapsule(foot+Vector3.up*.35f,foot+Vector3.up*1.5f,.3f)) continue;
            seen.Add(cell);
            foreach(var step in steps) queue.Enqueue(cell+step);
        }
        return seen;
    }

    System.Collections.IEnumerator Preview()
    {
        Application.runInBackground=true;
        Choose(3);
        Debug.Log("Mode gate: "+(pending==(DeveloperBuild?3:0) && !development && !data.Development));
        Debug.Log("Menu options: "+(DeveloperBuild?3:2));
        pending=0;
        CheckSaveRoundTrip();
        target="Compendium";
        Use();
        bool upstairs=page=="Compendium" && Vector3.Distance(transform.position,bedside)<.2f;
        ToggleCompendium();
        Debug.Log("Upstairs exploration: "+(upstairs && page==null && Preparing && !pupil.activeSelf && data.Served==0));
        while (!UnityEngine.Rendering.SplashScreen.isFinished) yield return null;
        yield return new WaitForSeconds(1);
        until=Time.time+5;
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Morning.png"));
        yield return new WaitForSeconds(.4f);
        CheckResidence();
        MoveTo(doorway,180,0);
        Physics.SyncTransforms();
        RaycastHit signHit;
        target=Physics.Raycast(eyes.transform.position,eyes.transform.forward,out signHit,3.2f)?signHit.collider.name:"";
        Debug.Log("Morning sign: "+(Preparing && !pupil.activeSelf && !sheet.activeSelf && target=="Shop sign"));
        Use();
        Debug.Log("Doors open: "+(!Preparing && pupil.activeSelf && sheet.activeSelf));
        MoveTo(new Vector3(0,1,0),0,13.5f);
        pitch=13.5f; yaw=0;
        eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
        for(int frame=0;frame<30;frame++)
        {
            Walk(Vector3.zero);
            yield return null;
        }
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Shop.png"));
        yield return new WaitForSeconds(.6f);
        RaycastHit first;
        target=Physics.Raycast(eyes.transform.position,eyes.transform.forward,out first,3.2f)?first.collider.name:"";
        Use();
        Debug.Log("Class list pickup: "+(data.HasList && !sheet.activeSelf && page==ShopData.ClassList));
        yield return new WaitForSeconds(.35f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Supply.png"));
        yield return new WaitForSeconds(.5f);
        page="Course register";
        yield return new WaitForSeconds(.4f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Register.png"));
        yield return new WaitForSeconds(1);
        foreach(var section in data.Classes(data.Student)) ToggleSection(section);
        if(data.Student[6]!="") crossed.Add(data.Student[6]);
        page="Directory";
        yield return new WaitForSeconds(.35f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Guide.png"));
        yield return new WaitForSeconds(.5f);
        page=null;
        target=CopyKey("A01-1",0);
        Interact(false,true);
        var before=data.Snapshot(copied,crossed);
        StartPractice();
        yield return new WaitForSeconds(.35f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Practice.png"));
        yield return new WaitForSeconds(.35f);
        for(int lesson=1;lesson<=3;lesson++)
        {
            target=ShopData.ClassList;
            Interact(false,true);
            if(lesson==3)
            {
                yield return new WaitForSeconds(.4f);
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Loan.png"));
                yield return new WaitForSeconds(.4f);
                page="Ledger";
            }
            page="Course register";
            SortCatalogue(true);
            foreach(var c in data.Classes(data.Student)) ToggleSection(c);
            if(lesson==2)
            {
                yield return new WaitForSeconds(.4f);
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Professors.png"));
                yield return new WaitForSeconds(.4f);
            }
            SortCatalogue(false);
            page="Directory";
            if(lesson==3) crossed.Add(data.Student[6]);
            page=null;
            foreach(string id in data.Required(data.Student))
            {
                target=CopyKey(id,0);
                int n=data.Bag.Count;
                Interact(lesson!=1,lesson!=2);
                if(data.Bag.Count!=n+1) Debug.LogError("Pickup failed "+id);
            }
            target="Counter";
            Interact(true,false);
            SubmitStack();
            Debug.Log("Charlene assignment "+lesson+" passed: "+(lesson==3?campaign==null:data.Lesson==lesson+1));
        }
        Debug.Log("Campaign restored: "+(before==data.Snapshot(copied,crossed)));
        data.ReturnBook();
        SyncStock();
        RefreshCarry();
        until=0;
        player.enabled=false;
        yield return new WaitForFixedUpdate();
        Physics.SyncTransforms();
        foreach(var obj in items.Values) obj.SetActive(true);
        var floors=new[]{Walkable(0),Walkable(1)};
        int reachable=0;
        foreach(string id in items.Keys)
        {
            Vector3 center=items[id].transform.position;
            RaycastHit hit;
            int floor=center.y>Loft?1:0;
            bool seen=false;
            foreach(float distance in new[]{1.65f,1.35f,1.95f})
            {
                Vector3 stand=center+items[id].transform.forward*distance;
                var cell=new Vector2Int(Mathf.RoundToInt(stand.x*4),Mathf.RoundToInt(stand.z*4));
                var origin=new Vector3(cell.x*.25f,Loft*floor+1.55f,cell.y*.25f);
                if(floors[floor].Contains(cell) && Physics.Raycast(origin,center-origin,out hit,3.2f) && hit.collider.name==id)
                {
                    if(distance!=1.65f) Debug.Log("Alternate standing distance "+id+" "+distance);
                    seen=true; break;
                }
            }
            if(seen) reachable++;
            else Debug.LogWarning("Check shelf "+id);
        }
        Debug.Log("Accessible book spines: "+reachable);
        foreach(int side in new[]{-1,1})
        {
            player.enabled=false;
            var start=new Vector3(side*StairX,1,side<0?-12.45f:4.25f);
            transform.position=start;
            walking=Vector3.zero;
            vertical=0;
            player.enabled=true;
            for(int leg=0;leg<2;leg++)
            {
                int steps=0;
                while(steps++<420 && (leg==0?start.z-transform.position.z<10.55f:start.z-transform.position.z>0))
                {
                    Walk(Vector3.back*(leg==0?3.4f:-3.4f));
                    if(steps%60==0) yield return null;
                }
                Debug.Log("Stair traversal: "+(leg==0?transform.position.y>Loft+.6f:transform.position.y<1.2f));
                Debug.Log("Stair "+side+" leg "+leg+" "+transform.position);
            }
        }
        walking=Vector3.zero;
        float peak=0;
        for(int frame=0;frame<65;frame++)
        {
            Walk(Vector3.zero,frame==4);
            peak=Mathf.Max(peak,transform.position.y);
            yield return null;
        }
        Debug.Log("Jump peak "+peak+" landed "+transform.position.y);
        player.enabled=false;
        transform.position=new Vector3(StairX,Loft/2+1,-1.1f);
        walking=Vector3.zero;
        vertical=0;
        player.enabled=true;
        for(int j=0;j<15;j++){Walk(Vector3.zero);yield return null;}
        int launch=0;
        Walk(Vector3.left*3.4f,true);
        yield return null;
        while(launch++<87)
        {
            Walk(Vector3.left*3.4f);
            yield return null;
        }
        Debug.Log("Stair banister landing: "+transform.position);
        player.enabled=false;
        walking=Vector3.zero;
        vertical=0;
        transform.position=new Vector3(0,Loft+1,-14.95f);
        player.enabled=true;
        int clock=0;
        bool jumped=false;
        while(clock++<85)
        {
            bool leap=!jumped && player.isGrounded;
            Walk(Vector3.forward*3.4f,leap);
            jumped|=leap;
            yield return null;
        }
        Debug.Log("Gallery jump landing: "+transform.position);
        player.enabled=false;
        transform.position=new Vector3(0,.97f,.55f);
        yaw=180;pitch=-15;
        transform.rotation=Quaternion.Euler(0,yaw,0);
        eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
        target="";
        yield return new WaitForSeconds(.4f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Hall.png"));
        yield return new WaitForSeconds(.4f);
        transform.position=new Vector3(4.1f,.91f,-1.6f);
        foreach(string id in data.Books.Where(id=>id.EndsWith("01-1")).Take(7))
        {
            target=CopyKey(id,0);
            Use();
        }
        target="";
        yaw=180; pitch=1;
        transform.rotation=Quaternion.Euler(0,yaw,0);
        eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
        yield return new WaitForSeconds(.4f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Stacks.png"));
        yield return new WaitForSeconds(.6f);
        previewCover="O01-2";
        yield return new WaitForSeconds(.35f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Cover.png"));
        yield return new WaitForSeconds(.45f);
        previewCover=null;
        transform.position=new Vector3(7.7f,Loft+.95f,-20.35f);
        transform.rotation=Quaternion.Euler(0,90,0);
        yield return new WaitForSeconds(.4f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Healing.png"));
        yield return new WaitForSeconds(.45f);
        if(data.HasList)
        {
            data.Bag.Clear();
            foreach(string id in data.Required(data.Student)) data.Take(id);
            target="Counter";
            Use();
            Debug.Log("Counter staged: "+(pile.Count==6 && data.Bag.Count==0 && data.Served==0));
            var staged=data.Counter.ToArray();
            Debug.Log("Staged shelf copies: "+(staged.Length==6 && staged.All(id=>items.Count(p=>TitleId(p.Key)==id && p.Value.activeSelf)==4)));
            ToggleCompendium();
            yield return null;
            bool browsing=page=="Compendium" && data.Unlocked(staged[0]) && pupil.activeSelf;
            ToggleCompendium();
            Debug.Log("Live Compendium: "+(browsing && page==null && data.Counter.SequenceEqual(staged) && data.HasList));
            SubmitStack();
            Debug.Log("Next class list on counter: "+(data.Served==1 && sheet.activeSelf && !data.HasList && page==null));
        }
        for(int visitor=1;visitor<3;visitor++)
        {
            target=ShopData.ClassList;
            Use();
            page=null;
            foreach(string id in data.Required(data.Student))
            {
                target=CopyKey(id,data.SoldToday(id));
                Use();
            }
            target="Counter";
            Use();
            SubmitStack();
            yield return null;
        }
        target="Bed";
        Use();
        Debug.Log("Ledger opened: "+(page=="Report" && !pupil.activeSelf && data.Distributed.Count==3));
        Debug.Log("Daily close: "+data.Closing+", sold "+data.DailySold+", shelves "+items.Values.Count(o=>o.activeSelf));
        yield return new WaitForSeconds(.4f);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath,"../Closing.png"));
        yield return new WaitForSeconds(.5f);
        FinishReview();
        FinishReview();
        Debug.Log("Next morning: "+(Preparing && !pupil.activeSelf && !sheet.activeSelf && data.Day==2));
        Debug.Log("Overnight restock: day "+data.Day+", shelves "+items.Values.Count(o=>o.activeSelf));
        CheckDevelopment();
        CheckArchitect();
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
    static readonly string[] keys={"WASD","Shift","Space","E","R","Wheel","Q","F","Tab","Esc"};
    static readonly string[] actions={"Walk","Run","Jump","Use","Return","Cycle","Class list","Catalogue","Map","Pause"};
    void Controls(float mid,float y)
    {
        Fill(0,y,mid*2,46,ink);
        float x=mid-548;
        for(int i=0;i<keys.Length;i++)
        {
            if(i==3 || i==6 || i==9) {Fill(x,y+9,1,28,"507171"); x+=10;}
            float key=keys[i].Length==1?26:keys[i].Length*9+14;
            float label=actions[i].Length*8+18;
            Fill(x,y+11,key,28,"07181D");
            Fill(x,y+9,key,27,i==6?amber:"CCE0D6");
            Text(x,y+9,key,27,keys[i],14,ink,true);
            Text(x+key+4,y+3,label-4,40,actions[i],15,i==6?amber:cream,true,true);
            x+=key+label;
        }
    }

    // Keep the pickup prompt uncluttered. Hold V to examine the aimed or selected book.
    string previewCover;
    void InspectBinding(float mid,float bottom)
    {
        if(preview ? previewCover==null : !Input.GetKey(KeyCode.V)) return;
        string id=previewCover;
        if(id==null && items.ContainsKey(target??"")) id=TitleId(target);
        if(id==null && data.Bag.Count>0) id=data.Bag[data.BookIndex];
        if(id==null || bindings[id].mainTexture==null) return;
        float x=mid-239,y=bottom/2-220;
        Fill(0,0,mid*2,bottom,"09101EB0");
        Fill(x-7,y+8,491,445,"0D101DD0");
        var art=bindings[id].mainTexture;
        GUI.DrawTextureWithTexCoords(new Rect(x,y,159,440),art,new Rect(0,0,1f/3,1));
        GUI.DrawTextureWithTexCoords(new Rect(x+159,y,320,440),art,new Rect(1f/3,0,2f/3,1));
    }

    void DayReport(float mid,float bottom)
    {
        float x=mid-415,y=bottom/2-248;
        Fill(0,0,mid*2,bottom,"08121ECF");
        Fill(x-4,y-4,838,504,gold);
        Fill(x,y,830,496,cream);
        Fill(x,y,830,96,ink);
        Text(x,y+8,830,29,"BRIARWICK   /   CLOSING LEDGER",16,amber,true);
        Text(x,y+36,830,48,"Day "+data.Day+" complete",30,cream,true);
        string[] values={"3",data.DailySold.ToString(),data.Served.ToString()};
        string[] labels={"Customers served","Books distributed","Total visits"};
        for(int i=0;i<3;i++)
        {
            Text(x+15+i*267,y+107,266,52,values[i],33,teal,true);
            Text(x+15+i*267,y+159,266,33,labels[i],18,ink,true);
        }
        Fill(x+34,y+201,762,2,"D5BB91");
        Text(x,y+206,830,42,"TODAY'S VISITORS",17,teal,true);
        for(int i=0;i<ShopData.PerDay;i++){
            int visit=data.Served-ShopData.PerDay+i;
            Text(x,y+250+i*43,830,40,data.Students[visit][0]+"    /    "+data.Distributed[visit].Length+" books",20,ink,true);
        }
        Text(x,y+385,830,41,data.Done?"Final term complete":"The shelves refill automatically overnight.",17,teal,true);
        Fill(x,y+437,830,59,ink);
        Text(x,y+437,830,59,data.Done?"L   Records     /     ENTER    View totals":"L   Student records     /     ENTER    Begin morning "+(data.Day+1),20,amber,true);
    }

    void OnGUI()
    {
        float scale=Mathf.Min(Screen.width/1120f,Screen.height/720f);
        float mid=Screen.width/scale/2;
        float bottom=Screen.height/scale;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        if(architect){ArchitectGUI(mid,bottom);return;}
        if(choosing || paused){Front(mid,bottom);return;}
        if(data==null) return;
        if(panel){DevPanel(mid,bottom);return;}
        if(development && page==null) DevHud(mid,bottom);
        if(development && data.TestOrder!=null && page==ShopData.ClassList){TestList(mid,bottom);return;}
        if(confirmNew)
        {
            Fill(0,0,mid*2,bottom,"08121ECC");
            Fill(mid-355,bottom/2-92,710,184,ink);
            Text(mid-350,bottom/2-75,700,68,"Start a new game? This erases the current campaign.",21,cream,true);
            Text(mid-350,bottom/2+10,700,54,"ENTER   Start over        ESC   Cancel",18,amber,true);
            return;
        }
        if(page=="Help"){Help(mid,bottom);return;}
#if UNITY_EDITOR || DEVELOPMENT_BUILD || SPELLSHOP_DEV
        if(diagnostics){Diagnostics(mid);return;}
#endif
        if(DeskGUI(mid,bottom)) return;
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
            if(data.Done)
            {
                Text(x,y+165,952,90,"Books alpha complete!",32,ink,true);
                Text(x,y+255,952,70,data.Served+" visits    /    "+data.Sold+" books distributed    /    6 semesters",23,teal,true);
            }
            else
            {
                bool ledger=page=="Ledger";
                int count=data.Required(data.Student).Count;
                Text(x+32,y+110,888,46,
                    ledger?"OWNERSHIP    /    These books stay off the clipboard":
                    data.Practicing && data.Lesson<3?"Pack "+count+(count==1?" book":" books")+"    /    Match the course and professor in the catalogue.":
                    "Pack "+count+(count==1?" book":" books")+"    /    Check L for owned books. Cross off loans in Tab.",18,"85402A",true,true);
                int i=0;
                foreach(var c in data.Classes(data.Student))
                {
                    float line=y+156+94*i++;
                    Fill(x+32,line,888,2,"D5BB91");
                    Text(x+32,line+6,300,48,data.Course(c),20,ink,true,true);
                    Text(x+32,line+52,300,30,"P"+data.Period(c)+"   Prof. "+c[2],17,"85402A",false,true);
                    if(!ledger)
                    {
                        string loan=data.SupplyNote(c);
                        string gift=data.Reading(c).FirstOrDefault(id=>data.Gift(id)!="");
                        bool annotated=loan!="" || gift!=null;
                        if(annotated) Fill(x+337,line+4,581,86,gift!=null?"DBE8D4":"F5DBA8");
                        Text(x+350,line,560,annotated?32:92,data.Department(c),17,ink,true,true);
                        if(gift!=null)
                        {
                            string title=data.Stock[gift][1];
                            Text(x+350,line+29,560,25,title,16,teal,true,true);
                            Fill(x+354,line+42,GUI.skin.label.CalcSize(new GUIContent(title)).x*1.32f,2,teal);
                            Text(x+350,line+54,560,28,"Already owned. "+data.Gift(gift),16,teal,true,true);
                        }
                        else if(loan!="") Text(x+350,line+28,560,60,loan+" Cross off this title in Tab.",15,"792A22",true,true);
                        continue;
                    }
                    int j=0;
                    foreach(string id in data.Reading(c))
                    {
                        if(!data.Owned(id)) continue;
                        var book=data.Stock[id];
                        float top=line+3+29*j++;
                        Text(x+350,top,472,29,book[1],16,ink,false,true);
                        Text(x+826,top,96,29,data.Gift(id)!=""?"Family copy":"Owned",16,"317557",true);
                    }
                    if(j==0) Text(x+350,line,500,90,"No owned books for this class",17,ink,false,true);
                }
            }
            if(data.Practicing) Guide(x+64,y+360,824,154);
            Fill(x,y+536,952,56,ink);
            Text(x,y+536,952,56,data.Done?"ENTER    Main menu":"Q   Class list      F   Catalogue      L   History      Tab   Clipboard      E   Close",20,amber,true);
            return;
        }
        Signs(scale);
        if(data.Practicing) Guide(mid*2-486,16,468,163);
        Fill(14,14,224,65,ink);
        Text(14,16,224,30,data.Practicing?"PRACTICE":data.Student[0]+"   /   Day "+data.Day,17,amber,true);
        if(!data.Practicing) { Fill(14,79,224,27,ink); Text(14,79,224,27,"Year "+((data.Day-1)/6+1)+"    /    "+((data.Day-1)%6<3?"Fall":"Spring")+"    /    Day "+((data.Day-1)%3+1)+" of 3",14,cream); }
        Fill(14,106,224,27,ink);
        Text(14,106,224,27,"B    Merchant's Compendium",14,amber,true);
        Text(14,45,224,28,data.Practicing?"H   Guide     T   Exit":"Customer "+data.Customer+" of 3   /   H  Help",14);
        if(Time.time<until)
        {
            Fill(248,14,mid*2-(data.Practicing?748:262),80,ink);
            Text(258,14,mid*2-(data.Practicing?768:282),80,notice,17,cream,true);
        }
        float cy=bottom/2;
        Fill(mid-5,cy-5,10,10,ink);
        Fill(mid-3,cy-3,6,6,cream);
        string prompt="";
        if(items.ContainsKey(target??""))
        {
            string id=TitleId(target);
            prompt=data.Stock[id][1]+"\nE  /  Left click    Take";
        }
        else if(target=="Student" || target=="Counter") prompt="E  /  Left click    Deposit carried books";
        else if(target=="Wands" || target=="Potion kits") prompt=target+"    /    Department closed";
        else if(target=="Course register") prompt="E  /  Left click    Course catalogue";
        else if(target=="Class list") prompt="E  /  Left click    Pick up class list";
        else if(target=="Compendium") prompt="E   Browse Compendium";
        else if(target=="Ledger") prompt="E  /  Left click    Purchase history";
        if(Cursor.lockState!=CursorLockMode.Locked) prompt="Click to resume     /     Esc   Pause";
        if(prompt!="")
        {
            int h=prompt.Contains("\n")?84:48;
            Fill(mid-310,cy+28,620,h,ink);
            Fill(mid-310,cy+28,5,h,gold);
            Text(mid-302,cy+28,604,h,prompt,19,amber,true);
        }
        if(NearCounter && data.HasList){
            Fill(mid-300,bottom-175,600,40,ink);
            Text(mid-300,bottom-175,600,40,data.Counter.Count+" staged     /     E   Deposit     C   Review     Enter   Submit",17,amber,true);
        }
        InventoryPanel(mid-490,bottom-126,568,!data.ItemsActive,
            "1    BOOKS     "+data.Bag.Count+" / "+ShopData.Capacity+"       V   View cover",
            data.Bag.Count==0?"No books carried":data.Stock[data.Bag[data.BookIndex]][1]);
        InventoryPanel(mid+90,bottom-126,400,data.ItemsActive,
            "2    ITEMS     "+data.ItemCount+" / "+ShopData.ItemCapacity,
            data.CurrentItem==""?"No items carried":data.CurrentItem==ShopData.ClassList?"Q    "+data.Student[0]+"  /  Class list":data.CurrentItem);
        Controls(mid,bottom-46);
        InspectBinding(mid,bottom);
    }
}
