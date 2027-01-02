using UnityEngine;
using System.Linq;

public partial class Shop
{
    bool choosing=true, paused, development, panel, resetPrompt;
    static bool DeveloperBuild {
        get {
#if UNITY_EDITOR || DEVELOPMENT_BUILD || SPELLSHOP_DEV
            return true;
#else
            return false;
#endif
        }
    }
    int pending;
    void Choose(int choice)
    {
        if(choice==3 && !DeveloperBuild) return;
        if(choice!=3 && protectSave) return;
        if(choice==1 && (save.Started || recovered || protectSave)){ resetPrompt=true; return; }
        if(choice==2 && !save.Started) return;
        pending=choice;
    }
    void BeginMode()
    {
        int choice=pending; pending=0;
        development=DeveloperBuild && choice==3;
        if(development) save=new ShopSave();
        if(choice==1 && !ClearCampaign()) {resetPrompt=false;return;}
        choosing=false; resetPrompt=false;
        StartWorld();
    }
    void Pointer(bool visible)
    {
        Cursor.lockState=visible?CursorLockMode.None:CursorLockMode.Locked;
        Cursor.visible=visible;
    }
    bool Menus()
    {
        bool esc=Input.GetKeyDown(KeyCode.Escape);
        if(choosing){
            if(pending!=0){BeginMode();return true;}
            if(resetPrompt){
                if(esc) resetPrompt=false;
                if(Input.GetKeyDown(KeyCode.Return)) pending=1;
            }else{
                if(Input.GetKeyDown(KeyCode.Alpha1)) Choose(1);
                if(Input.GetKeyDown(KeyCode.Alpha2)) Choose(2);
                if(Input.GetKeyDown(KeyCode.Alpha3)) Choose(3);
            }
            return true;
        }
        if(confirmNew) return false;
        if(development && !paused && page==null && !data.Practicing &&
            (Input.GetKeyDown(KeyCode.F1) || (panel && esc))){
            panel=!panel; Pointer(panel); return true;
        }
        if(panel) return true;
        if(esc && page==null){
            paused=!paused; Pointer(paused); return true;
        }
        if(paused && Input.GetKeyDown(KeyCode.Return)){paused=false;Pointer(false);return true;}
        return paused;
    }
    bool Button(float x,float y,float w,float h,string label,bool active=false)
    {
        var rect=new Rect(x,y,w,h);
        bool over=rect.Contains(Event.current.mousePosition);
        Fill(x,y,w,h,over?amber:active?teal:"25404A");
        Text(x,y,w,h,label,16,over?ink:cream,true);
        return GUI.Button(rect,"",GUIStyle.none);
    }
    void Front(float mid,float bottom)
    {
        float y=bottom/2-294,x=mid-324;
        Fill(0,0,mid*2,bottom,choosing?"101D26":"08121EDF");
        if(choosing){
            for(int side=-1;side<=1;side+=2)
            for(int row=0;row<5;row++){
                float shelf=bottom/2-210+row*133;
                float edge=side<0?0:mid+370;
                Fill(edge,shelf,mid-370,8,"694331");
                for(int i=0;i<30;i++){
                    float bx=mid+side*(388+30*i)-12,h=56+(i*17+row*29)%55;
                    Fill(bx,shelf-h,26,h,new[]{"523440","234449","493842","38445B","594337"}[(i+row*3)%5]);
                    Fill(bx,shelf-h+9,26,2,"AC8457"); Fill(bx,shelf-13,26,3,"AC8457");
                }
            }
        }
        Fill(x-2,y-2,652,592,"BD945D"); Fill(x,y,648,588,"142A31");
        Fill(x+12,y+12,624,564,"856542");Fill(x+13,y+13,622,562,"142A31");
        Text(x,y+33,648,32,"B R I A R W I C K     /     B O O K S E L L E R",15,amber,true);
        Text(x,y+68,648,72,"The Spell Shop",48,cream,true);
        Fill(x+87,y+155,474,1,"A77E4B");
        if(paused){
            Text(x,y+180,648,46,development?"Development paused":"Campaign paused",23,amber,true);
            if(Button(x+80,y+253,488,58,"Resume     /     Esc",true)){paused=false;Pointer(false);}
            if(Button(x+80,y+329,488,58,"Return to mode selection")){
                UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            }
            Text(x+54,y+405,540,78,development?"Save your scenario with F1 before leaving. Unsaved edits will be lost.":"Your order and progress are saved automatically.",17);
        }else if(resetPrompt){
            Text(x+50,y+190,548,98,"Start over on Day 1? This replaces the campaign in this build only.",23,cream,true);
            if(Button(x+80,y+314,488,58,"Start over     /     Enter")) pending=1;
            if(Button(x+80,y+390,488,58,"Keep my campaign     /     Esc",true)) resetPrompt=false;
        }else{
            string[] names={"New Campaign","Continue Campaign","Development"};
            string[] details={"Begin your first morning at the shop",save.Started?"Day "+(1+Mathf.Max(0,save.Served-(save.Closing?1:0))/3)+"     /     "+save.Served+" students served":"No campaign saved","F1   Developer tools     /     F2   Architect Mode"};
            for(int i=0;i<(DeveloperBuild?3:2);i++){
                float top=y+(DeveloperBuild?184:235)+i*105;
                bool disabled=(i==1&&!save.Started)||(i<2&&protectSave);
                var rect=new Rect(x+48,top,552,88);
                bool hover=!disabled && rect.Contains(Event.current.mousePosition);
                Fill(x+48,top,552,88,disabled?"1C3237":hover?"326962":"203E44");
                Fill(x+48,top,4,88,disabled?trim:i==2?"C67A69":gold);
                Text(x+55,top,70,88,"0"+(i+1),22,disabled?"769291":amber,true);
                Text(x+130,top+9,451,37,names[i],23,disabled?"769291":cream,true,true);
                Text(x+130,top+44,451,31,details[i],15,"CCE0D4",false,true);
                if(!disabled && GUI.Button(rect,"",GUIStyle.none)) Choose(i+1);
            }
        }
        Text(x+25,y+513,598,45,protectSave?"Save protected. Check the Saves folder.":pending!=0?"Opening the shop...":"PRE-ALPHA     /     0.0.6",14,amber,true);
    }
}
