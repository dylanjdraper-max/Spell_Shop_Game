using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public partial class Shop
{
    const string PracticeKey=SaveKey+".charlene", SortKey="Briarwick.sort";
    ShopData campaign;
    string[] savedCopies,savedCrosses;
    Vector3 savedPosition;
    float savedPitch,savedYaw;
    int savedPage,savedClip;
    bool professorSort,readHistory,readMap;
    string openPage;
    string page
    {
        get{return openPage;}
        set
        {
            if(value=="Ledger") readHistory=true;
            if(value=="Directory") readMap=true;
            if(!preview && (openPage=="Course register")!=(value=="Course register"))
                Cursor.lockState=value=="Course register"?CursorLockMode.None:CursorLockMode.Locked;
            openPage=value;
        }
    }
    void SortCatalogue(bool professor)
    {
        if(professorSort==professor) return;
        professorSort=professor;
        semester=data.Catalogue(professor);
        referencePage=0;
        if (!preview) { save.ProfessorSort=professor; Persist(); }
    }
    void MoveTo(Vector3 position,float heading,float tilt)
    {
        player.enabled=false;
        transform.position=position;
        pitch=tilt; yaw=heading;
        transform.rotation=Quaternion.Euler(0,yaw,0);
        eyes.transform.localRotation=Quaternion.Euler(pitch,0,0);
        vertical=0; walking=Vector3.zero;
        player.enabled=true;
        target="";
        FocusBook();
    }
    void StartPractice(string draft="")
    {
        if(campaign!=null) return;
        campaign=data;
        savedPosition=transform.position; savedPitch=pitch; savedYaw=yaw;
        savedCopies=copied.ToArray(); savedCrosses=crossed.ToArray();
        savedPage=referencePage; savedClip=clipboardPage;
        data=new ShopData(Application.streamingAssetsPath);
        var parts=draft.Split('|');
        int lesson;
        if(parts.Length<3 || parts[1]!="Charlene" || !int.TryParse(parts[2],out lesson) || lesson<1 || lesson>3) lesson=1;
        data.BeginPractice(lesson);
        ResetPractice(draft);
    }
    void ResetPractice(string draft="")
    {
        page=null; readHistory=readMap=false;
        copied.Clear(); crossed.Clear();
        referencePage=clipboardPage=0;
        until=0;
        if(data.Practicing)
        {
            if(draft!="") data.Restore(draft,copied,crossed);
            MoveTo(new Vector3(0,1,0),0,13.5f);
            SaveDraft();
        }
        else
        {
            data=campaign; campaign=null;
            copied.UnionWith(savedCopies); crossed.UnionWith(savedCrosses);
            referencePage=savedPage; clipboardPage=savedClip;
            MoveTo(savedPosition,savedYaw,savedPitch);
            if(!preview)
            {
                save.Practice="";
                save.Started=true;
                save.Served=data.Served;
                Persist();
            }
            Tell("Back in the shop    /    H   Help and practice");
        }
        notes=data.Done?new string[0]:data.Checklist(copied);
        SyncStock(); ShowStudent();
    }
    string Hint(out int step)
    {
        step=1;
        if(!data.HasList) return "Aim at the white sheet on the counter. Press E or left-click to take Charlene's class list.";
        var order=data.Required(data.Student);
        var classes=data.Classes(data.Student).ToArray();
        step=5;
        if(data.Counter.Any(id=>!order.Contains(id))) return "Press C at the counter. Select with A/D and press R to retrieve a book.";
        if(data.Bag.Any(id=>!order.Contains(id) || data.Bag.Count(b=>b==id)>1))
            return "Check for extras. Press 1 and scroll to select a book. At its original shelf, press R to return it. Hold V to inspect.";
        if(order.All(data.Packed))
        {
            step=6;
            return (order.Count==1?"Book packed. ":"All "+order.Count+" packed. ")+"E at the counter deposits books. Enter submits. C reviews the stack.";
        }
        step=2;
        if(data.Lesson==3 && !readHistory)
            return "Press L to check Charlene's history. She still owns a book from your first order. Owned books stay off the clipboard.";
        if(page=="Directory" && data.Lesson==1 && !copied.Any()) return "Press F to open the catalogue. Copy Charlene's course to put its book on this clipboard.";
        if(copied.Any(id=>!classes.Any(c=>c[0]==id)))
            return "Compare Q with F. Check the professor as well as the course. Press the number of an extra copied section to erase it.";
        var missing=classes.FirstOrDefault(c=>!copied.Contains(c[0]));
        if(missing!=null)
        {
            if(page=="Course register")
                return "Match "+data.Course(missing)+" with Prof. "+missing[2]+". Press the number beside that section to copy its reading list.";
            if(data.Lesson==3 && page=="Ledger")
                return "Charlene owns Introduction to Astronomy. The school also lends her one other book for this term. Check Q for its title, then F for the reading lists.";
            return "Press F to find "+data.Course(missing)+" with Prof. "+missing[2]+". "+(data.Lesson==2?"Teachers can assign different books.":"Match the course and professor.");
        }
        step=3;
        if(!readMap) return "Press Tab for your clipboard and the floor map. Each letter matches a department. Striped steps mark the stairs.";
        step=4;
        if(crossed.Any(id=>order.Contains(id))) return "A needed book is crossed off. Compare Q and Tab, then press its number on the clipboard to restore it.";
        if(data.Lesson==3 && !crossed.Contains(data.Student[6]))
            return "The school lends Charlene a copy for this term. Check Q for its title. In Tab, press that book's number to cross it off. Pack the other titles.";
        step=5;
        string goal=data.Lesson==1?"Find Astronomy on the map. Look for the title on the shelf.":
            data.Lesson==2?"Match the volume number. Hold V to check the cover. Use 1 and the wheel to review your stack.":
            "Leave the borrowed copy at school. Check Tab for the remaining books.";
        return (page!=null?"E closes the page. ":"")+goal+" Press E or left-click to take a book.";
    }
    void Guide(float x,float y,float w,float h)
    {
        int step;
        string hint=Hint(out step);
        string title=new[]{"First order","The right volume","A returning student"}[data.Lesson-1];
        Fill(x-2,y-2,w+4,h+4,gold);
        Fill(x,y,w,h,"F9E9C6");
        Fill(x,y,w,33,"613044");
        Text(x+10,y,w-20,32,"CHARLENE    /    "+data.Lesson+" of 3     /     "+title,w<400?14:16,cream,true,true);
        Text(x+12,y+34,w-24,h-68,hint,w<400?14:16,ink,false,true);
        for(int i=0;i<6;i++) Fill(x+14+i*17,y+h-19,14,6,i<step?teal:"CAB892");
        Text(x+120,y+h-32,w-130,30,"N  Skip order    T  Exit    H  Help",14,"613044",true);
    }
    void Help(float mid,float bottom)
    {
        float x=mid-430,y=bottom/2-276;
        Fill(0,0,mid*2,bottom,"08121EDB");
        Fill(x-4,y-4,868,560,gold); Fill(x,y,860,552,cream);
        Fill(x,y,860,70,ink);
        Text(x,y,860,70,"THE BOOKSELLER'S GUIDE",24,amber,true);
        string[] labels={"At the counter","Q   Class list","F   Catalogue","L   Ownership","Tab   Clipboard","On loan","At the shelf","Correct a mistake"};
        string[] lines={"E or left-click to take the sheet. E deposits books. Enter submits.",
            "Read each course, professor and note. E closes a document.",
            "S subject / P professor. A and D turn pages. 1-6 copy or erase.",
            "Past purchases and family copies stay off the clipboard.",
            "The map shows departments. Packed books are marked in green.",
            "Borrowed for this term only. Use 1-6 in Tab to cross off that title.",
            "Hold V to inspect. E or left-click takes one copy. Carry up to six.",
            "C at counter, A/D select, R retrieve. R at shelf returns it."};
        for(int i=0;i<labels.Length;i++)
        {
            float top=y+78+i*50;
            Fill(x+24,top,812,1,"D4BA91");
            Text(x+28,top,195,50,labels[i],17,teal,true,true);
            Text(x+228,top,607,50,lines[i],16,ink,false,true);
        }
        Fill(x,y+485,860,67,ink);
        Text(x,y+485,860,67,data.Practicing?"N   Skip assignment       T   Exit practice       H   Back":
            "Enter   Practise with Charlene (your order is saved)       H   Back",18,amber,true);
    }
}
