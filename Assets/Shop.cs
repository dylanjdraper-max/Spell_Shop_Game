using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Shop : MonoBehaviour
{
    ShopData data;
    CharacterController player;
    Camera eyes;
    readonly Dictionary<string,GameObject> items = new Dictionary<string,GameObject>();
    float pitch, yaw, until;
    string target, page, notice;
    int selected;
    GameObject pupil;

    GameObject Shape(string label, Vector3 position, Vector3 size, float shade,
                     PrimitiveType form = PrimitiveType.Cube)
    {
        var obj = GameObject.CreatePrimitive(form);
        obj.name = label;
        obj.transform.position = position;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().material.color = new Color(shade, shade, shade);
        return obj;
    }

    void Start()
    {
        data = new ShopData(Application.streamingAssetsPath);
        player = gameObject.AddComponent<CharacterController>();
        player.radius = .29f;
        player.height = 1.8f;
        transform.position = new Vector3(0,1,0);
        eyes = new GameObject("Eyes").AddComponent<Camera>();
        eyes.transform.SetParent(transform, false);
        eyes.transform.localPosition = Vector3.up * .65f;
        eyes.nearClipPlane = .04f;
        var sun = new GameObject("Light").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(55,35,0);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.gray;

        Shape("Floor",new Vector3(0,-.1f,0),new Vector3(10,.2f,10),.45f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shape("Wall",new Vector3(side*5,2,0),new Vector3(.2f,4,10),.68f);
            Shape("Wall",new Vector3(0,2,side*5),new Vector3(10,4,.2f),.65f);
        }
        Shape("Counter",new Vector3(0,.5f,2.5f),new Vector3(4,1,1),.32f);
        Shape("Supply list",new Vector3(0,1.035f,2.26f),new Vector3(.6f,.07f,.45f),.98f);
        Shape("Course register",new Vector3(-1.35f,1.09f,2.3f),new Vector3(.65f,.18f,.5f),.13f);
        Shape("Palm reader",new Vector3(1.35f,1.1f,2.3f),new Vector3(.55f,.1f,.55f),.75f,PrimitiveType.Cylinder);
        pupil = Shape("Student",new Vector3(0,.85f,3.6f),new Vector3(.65f,.85f,.65f),.55f,PrimitiveType.Capsule);

        foreach (bool books in new[]{true,false})
        {
            float x = books ? -4.3f : 4.3f;
            Shape(books ? "Books" : "Wands",new Vector3(x,.55f,0),new Vector3(1,1.1f,9),.28f);
            var stock = data.Stock.Values.Where(a => (a.Length == 7) == books)
                .OrderBy(a => a[4]).ThenBy(a => a[0]).ToList();
            for (int i=0; i<stock.Count; i++)
            {
                var row = stock[i];
                float height = books ? .55f + .04f*(i%3) : float.Parse(row[1],System.Globalization.CultureInfo.InvariantCulture)*.02f;
                float z = (i-(stock.Count-1)*.5f)*Mathf.Min(.98f,8f/stock.Count);
                Vector3 size = books ? new Vector3(.5f,height,.23f) : new Vector3(.09f,height/2,.09f);
                items[row[0]] = Shape(row[0],new Vector3(x*.97f,1.1f+height/2,z),size,
                    .25f+.12f*(i%5),books ? PrimitiveType.Cube : PrimitiveType.Cylinder);
            }
        }
        Cursor.lockState = CursorLockMode.Locked;
        Tell("Read the list on the counter.   Books on the left   /   Wands on the right");
    }

    void Tell(string message) { notice = message; until = Time.time + 6; }

    static string Specs(string[] row)
    {
        return row[1]+" cm    "+row[2]+" g\n"+row[3]+" shaft    "+row[4]+" core\n"+
               row[5]+" resonance    "+row[6]+" flexibility";
    }

    string Inspect(string id)
    {
        var row = data.Stock[id];
        return row.Length == 7 ? row[4]+"\n"+row[1]+"   /   "+row[2]+"   /   Edition "+row[3] : Specs(row);
    }

    void Use()
    {
        var student = data.Student;
        switch (target)
        {
            case "Supply list":
                page = student[0]+"\n\n"+string.Join("\n",ShopData.Courses(student))+
                    (student[3] == "" ? "" : "\nWand fitting");
                break;
            case "Course register":
                page = "Course register\n\n"+string.Join("\n\n",data.Reading.Select(pair =>
                    pair.Key+"   /   "+data.Stock[pair.Value][1]+"   /   Edition "+data.Stock[pair.Value][3]));
                break;
            case "Palm reader":
                page = student[3] == "" ? "No fitting requested" : student[0]+"\n\n"+Specs(data.Stock[student[3]]);
                break;
            case "Counter":
            case "Student":
                Tell(data.Submit());
                selected = 0;
                pupil.SetActive(!data.Done);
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
        if (page != null)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)) page = null;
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
        player.SimpleMove(transform.TransformDirection(Vector3.ClampMagnitude(move,1))*3.4f);
        RaycastHit hit;
        target = Physics.Raycast(eyes.transform.position,eyes.transform.forward,out hit,3.2f)
            ? hit.collider.name : "";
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

    void OnGUI()
    {
        if (data == null) return;
        GUI.matrix = Matrix4x4.Scale(new Vector3(Screen.width/1100f,Screen.height/700f,1));
        var style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 19 };
        if (page != null || data.Done)
        {
            GUI.Box(new Rect(175,110,750,480),data.Done ?
                notice+"\n\nAll students served. End of demo." : page+"\n\n[E] Close",style);
            return;
        }
        GUI.Label(new Rect(544,338,22,25),"+");
        if (Time.time < until) GUI.Box(new Rect(110,22,880,48),notice,style);
        string prompt = "";
        if (items.ContainsKey(target ?? "")) prompt = Inspect(target)+"\n[E] Take";
        else if (target == "Counter" || target == "Student") prompt = "[E] Present entire order";
        else if (target == "Supply list" || target == "Course register" || target == "Palm reader")
            prompt = "[E] "+target;
        if (Cursor.lockState != CursorLockMode.Locked) prompt = "Click to resume";
        if (prompt != "") GUI.Box(new Rect(210,380,680,115),prompt,style);
        if (selected < data.Bag.Count)
            GUI.Box(new Rect(210,500,680,90),Inspect(data.Bag[selected]),style);
        style.fontSize = 15;
        for (int i=0; i<ShopData.Capacity; i++)
        {
            string label = i < data.Bag.Count ? data.Bag[i] : "-";
            GUI.Box(new Rect(300+i*84,598,78,42),(i == selected ? "> " : "")+(i+1)+"   "+label,style);
        }
        GUI.Box(new Rect(210,650,680,35),"WASD   Walk      E   Interact      1-6   Select      R   Return at shelf      Esc   Release mouse",style);
    }
}
