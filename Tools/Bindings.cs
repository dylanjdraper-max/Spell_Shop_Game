// Run from the project root with the .NET Framework compiler, referencing System.Drawing.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class Bindings
{
    static Graphics g;
    static Color Hex(string s){return ColorTranslator.FromHtml("#"+s);}
    static Color Mix(Color a,Color b,float t){
        return Color.FromArgb((int)(a.R+(b.R-a.R)*t),(int)(a.G+(b.G-a.G)*t),(int)(a.B+(b.B-a.B)*t));
    }
    static Color gold=Hex("FFD985"), paper=Hex("FFF0CA"), ink=Hex("192536"), baseInk,foil,accent,field;
    static void Box(Color c,float x,float y,float w,float h){
        using(var b=new SolidBrush(c)) g.FillRectangle(b,x,y,w,h);
    }
    static void Line(Color c,float w,params float[] a){
        using(var p=new Pen(c,w)){p.LineJoin=LineJoin.Round;g.DrawLines(p,Points(a));}
    }
    static PointF[] Points(float[] a){
        var pts=new PointF[a.Length/2];
        for(int i=0;i<pts.Length;i++)pts[i]=new PointF(a[i*2],a[i*2+1]);
        return pts;
    }
    static void Poly(Color c,params float[] a){
        using(var b=new SolidBrush(c))g.FillPolygon(b,Points(a));
    }
    static void Oval(Color c,float x,float y,float w,float h,float stroke=0){
        if(stroke>0){using(var p=new Pen(c,stroke))g.DrawEllipse(p,x-w,y-h,w*2,h*2);}
        else using(var b=new SolidBrush(c))g.FillEllipse(b,x-w,y-h,w*2,h*2);
    }
    static void Spark(float x,float y,float r,Color c){
        float d=r*.25f;
        Poly(c,x,y-r,x+d,y-d,x+r,y,x+d,y+d,x,y+r,x-d,y+d,x-r,y,x-d,y-d);
    }
    static void Letter(string t,Color c,float x,float y,float w,float h,float max){
        using(var b=new SolidBrush(c))
        using(var f=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
            for(float size=max;size>=8;size-=.5f)
            using(var font=new Font("Georgia",size,FontStyle.Bold,GraphicsUnit.Pixel)){
                int chars,lines;
                var bounds=g.MeasureString(t,font,new SizeF(w,1000),f,out chars,out lines);
                if(bounds.Height>h-2 || t.Split(' ').Any(word=>g.MeasureString(word,font).Width>w)) continue;
                g.DrawString(t,font,b,new RectangleF(x-w/2,y-h/2,w,h),f);
                return;
            }
            throw new Exception("Text overflow "+t);
        }
    }
    // Each row follows the catalogue. Choose symbols by the subject of the actual title.
    static string[] art={
        "orbit moon stars compass sun moon stars orbit book",
        "spark house fire hammer heart wand flask house wand clock",
        "shield bolt snake shield sword compass eye gem heart bolt wing",
        "leaf flower book house tree leaf moon flower tree flower heart sun sprout flask sprout sun wand tree clock leaf",
        "orbit wand clock book house wand book gem sun crown scales clock ghost crown gem clock crown book",
        "flask fire book flask bolt sprout shield hammer eye leaf drop clock book scales drop leaf eye drop fire flask eye scales spark moon",
        "butterfly gem moon book orbit leaf snake eye hammer scales wing paw butterfly flask paw gem tree wing eye leaf wing sprout",
        "rune stars tree hammer gem house compass rune hammer house bolt book rune spark hammer gem house compass house wand rune hammer",
        "eye stars book house compass moon sun eye stars book crown clock moon clock moon stars eye bolt book moon scales ghost stars sun orbit eye clock crown spark hand",
        "paw compass heart fire fish gem wing egg leaf moon snake fish sun paw wing fish book shield egg heart compass paw hand",
        "heart book snake eye spark shield sprout hand bolt book leaf sprout hand",
        "ghost spark book moon wand compass scales wing orbit tree ghost house eye flask",
        "gem wing fire drop compass book hammer gem bolt wing fire fish drop stars shield",
        "gem stars hammer spark bolt compass snake orbit",
        "leaf leaf flower hammer hammer rune butterfly butterfly wing book compass"
    };
    static string[] family="orbit spark shield sprout crown flask butterfly rune eye paw heart ghost fire gem leaf".Split(' ');
    static string[] colors="193D6D 992D47 623A2F 245C43 753F69 287675 943F27 394D80 682C66 295640 FFF1CD 293D70 AB4426 426162 59377A".Split(' ');
    static string[] contrasts="90D8EF FFD589 AEC2DA B6D570 F1B993 87E3D5 FFB688 BCCDEF EFA8E2 9ED6AE 327467 A5CDEF F9C066 9BDFE0 D7B6FF".Split(' ');
    static void Mark(string motif,float x,float y,float scale,Color c,Color a,Color bg){
        var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
        switch(motif){
        case "orbit":
            g.RotateTransform(-26);Oval(c,0,0,51,19,3);Oval(a,0,0,38,36,2);
            Oval(a,0,0,19,19);Oval(c,48,0,5,5);Spark(-30,-30,9,c);break;
        case "moon": Oval(c,-5,0,38,38);Oval(bg,10,-12,32,32);Spark(21,-6,15,a);break;
        case "stars": Line(a,3,-34,10,-10,-31,9,12,34,-14);Spark(-34,10,15,c);Spark(-10,-31,18,c);Spark(9,12,23,c);Spark(34,-14,11,c);break;
        case "compass": Oval(a,0,0,35,35,3);g.RotateTransform(24);Poly(c,0,-48,13,0,0,48,-13,0);Poly(bg,-8,0,8,0,0,33);break;
        case "sun": for(int n=0;n<12;n++){g.RotateTransform(30);Poly(c,-5,-27,0,-45,5,-27);}Oval(a,0,0,22,22);break;
        case "spark":Spark(0,2,42,c);Spark(-25,-24,12,a);Spark(27,24,11,a);break;
        case "house":Poly(c,-32,-5,0,-33,32,-5,32,34,-32,34);Line(a,6,-46,-3,0,-43,46,-3);Box(bg,-10,6,20,29);break;
        case "hammer":g.RotateTransform(35);Box(c,-5,-21,10,65);Poly(a,-38,-34,33,-34,40,-10,-38,-10);break;
        case "heart":Oval(c,-18,-12,21,21);Oval(c,18,-12,21,21);Poly(c,-37,-3,0,40,37,-3);Spark(0,3,16,a);break;
        case "wand":Line(c,7,-32,36,13,-10);Spark(20,-21,24,a);Spark(-15,-25,10,c);break;
        case "clock":Oval(c,0,0,40,40,5);Line(a,6,-18,-15,0,0,24,-15);Oval(c,0,0,6,6);break;
        case "shield":Poly(c,-37,-30,0,-42,37,-30,33,13,0,44,-33,13);Poly(bg,-29,-25,0,-34,29,-25,26,9,0,34,-26,9);Poly(a,0,-29,23,-20,20,7,0,29);break;
        case "bolt":Poly(c,9,-46,-30,6,-6,6,-16,46,32,-11,8,-11,22,-46);break;
        case "sword":Poly(c,0,-47,9,-32,5,18,-5,18,-9,-32);Box(a,-23,13,46,6);Box(c,-4,18,8,22);break;
        case "snake":Line(c,9,23,-29,0,-36,-24,-22,-22,-9,24,10,24,25,-9,38,-28,27);Oval(a,25,-28,12,8);break;
        case "eye":Poly(c,-48,0,-21,-20,0,-25,21,-20,48,0,21,20,0,25,-21,20);Oval(bg,0,0,19,19);Spark(0,0,14,a);break;
        case "gem":Poly(c,-41,-14,-21,-35,21,-35,41,-14,0,40);Line(bg,3,-41,-14,41,-14);Line(bg,3,-11,-35,-21,-14,0,39,21,-14,11,-35);break;
        case "leaf":case "sprout":case "tree":
            Line(c,4,0,44,0,-22);Poly(c,0,-46,-10,-23,0,-3,10,-23);
            for(int j=0;j<(motif=="tree"?3:motif=="sprout"?1:2);j++)
            foreach(int side in new[]{-1,1}){float h=j*18;Poly(j==1?c:a,0,h+11,side*23,h+2,side*36,h-19,side*13,h-10);}break;
        case "flower":for(int j=0;j<6;j++){g.RotateTransform(60);Oval(c,0,-24,10,19);}Oval(bg,0,0,13,13);Oval(a,0,0,8,8);break;
        case "book":foreach(int s in new[]{-1,1})Poly(c,2*s,-22,20*s,-30,42*s,-30,42*s,24,19*s,24,2*s,32);break;
        case "crown":Poly(c,-43,-24,-19,-4,0,-36,19,-4,43,-24,34,21,-34,21);Box(a,-33,26,66,6);Spark(0,5,11,bg);break;
        case "scales":Line(c,4,0,-39,0,32,-16,32,16,32);Line(c,4,-34,-24,34,-24);
            foreach(int s in new[]{-27,27}){Line(a,3,s-15,9,s,-23,s+15,9);Poly(c,s-18,9,s,23,s+18,9);}break;
        case "flask":Line(c,5,-12,-37,-12,-14,-37,27,-32,36,32,36,37,27,12,-14,12,-37);Box(c,-19,-40,38,6);Poly(a,-17,4,17,4,30,29,-30,29);Oval(c,0,-6,5,5);break;
        case "drop":case "fire":Poly(c,0,-46,28,1,28,21,13,36,-13,36,-28,21,-28,1);
            if(motif=="fire")Poly(a,-24,25,-40,-17,-8,6,10,-30,15,5,39,-14,20,31,0,38);Spark(0,14,16,bg);break;
        case "wing":case "butterfly":for(int k=0;k<2;k++){g.ScaleTransform(-1,1);Poly(c,1,5,17,-23,46,-35,38,-3,8,13);
            if(motif=="butterfly")Oval(a,19,22,13,14);else Line(a,5,5,24,32,10);}break;
        case "rune":Line(c,6,0,44,0,-42,28,-20,-25,12,0,31);break;
        case "paw":Oval(c,0,17,27,21);foreach(int p in new[]{-33,-11,11,33})Oval(a,p,Math.Abs(p)-40,9,13);break;
        case "fish":Poly(c,-45,0,-13,-21,14,-15,28,0,14,15,-13,21);Poly(a,20,0,43,-22,43,22);Oval(bg,-21,-3,4,4);break;
        case "egg":Oval(c,0,0,27,39);Line(bg,5,-25,-1,-8,8,10,-8,26,0);break;
        case "hand":Oval(c,0,14,24,24);for(int p=-2;p<=2;p++)Line(c,8,p*10,12,p*14,-39+5*p*p);Spark(0,11,12,bg);break;
        case "ghost":Oval(c,0,-10,29,32);Poly(c,-29,-10,29,-10,29,40,11,24,-3,40,-14,28,-29,40);Oval(bg,-11,-10,5,8);Oval(bg,11,-10,5,8);break;
        default:throw new Exception(motif);
        }
        g.Restore(state);
    }
    static void Draw(string[] row,int volume){
        int d=row[0][0]-'A',n=int.Parse(row[0].Substring(1))-1;
        string motif=art[d].Split(' ')[n], crest=family[d];
        if(d==14)crest=new[]{"leaf","hammer","butterfly","book"}[n/3];
        bool pale=d==10 || (d==1 && n==0);
        field=Mix(Hex(colors[d]),n%2==0?ink:paper,(n*7%17)*.015f);
        if(d==10)field=Mix(Hex("FFF5DE"),Hex("E9DDC5"),n*.08f);
        if(d==1 && n==0)field=paper;
        accent=pale?(d==10?Hex("28706A"):Hex("992D47")):Hex(contrasts[d]);
        foil=pale?Hex("935426"):d==2?Hex("DAE1E7"):gold;
        baseInk=pale?ink:paper;
        var dark=Mix(field,ink,.43f);
        var plate=pale?Hex("FFF8E6"):dark;
        string roman=row[3]=="1"?"":new[]{"","I","II","III","IV","V"}[volume];
        int style=n%6;
        bool dictionary=row[1].Contains("Dictionary") || row[1].Contains("Index");
        if(dictionary)style=1;
        g.Clear(field);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        // Full cover occupies the right two thirds. Spine is a separate flat panel.
        g.TranslateTransform(128,0);
        Box(dark,0,0,12,352);
        Line(foil,2,20,19,239,19,239,333,20,333,20,19);
        Line(foil,1,24,23,235,23,235,329,24,329,24,23);
        bool reverse=style==2 || style==4;
        float y=reverse?117:222,ty=reverse?244:85;
        if(style==1){
            Poly(paper,30,51,51,30,206,30,227,51,227,121,206,142,51,142,30,121);
            Line(foil,3,30,51,51,30,206,30,227,51,227,121,206,142,51,142,30,121,30,51);
            if(dictionary)for(int j=0;j<8;j++)Oval(dark,258,34+j*40,11,13);
        }
        if(style==3 || d==1){
            Poly(Hex(d==1?"9C2A45":"362840"),12,y-2,256,y-94,256,y+3,12,y+95);
            Line(gold,3,12,y-2,256,y-94);Line(gold,3,12,y+95,256,y+3);
        }
        if(style==4 || style==5){
            foreach(int s in new[]{-1,1}){
                Box(accent,129+s*93,24,5,304);
                for(int k=0;k<6;k++)Spark(131+s*85,47+51*k,5,foil);
            }
        }
        if(style==2 || style==5)Poly(foil,130,y-79,211,y,130,y+79,49,y);
        Oval(foil,130,y,style==2?57:67,style==2?57:67);
        Oval(plate,130,y,style==2?53:64,style==2?53:64);
        if(style==0 || style==4)
            for(int k=0;k<12;k++){if(k==3 && !reverse)continue;double angle=k*Math.PI/6;Spark(130+74*(float)Math.Sin(angle),y+74*(float)Math.Cos(angle),k%3==0?8:4,foil);}
        Mark(motif,130,y,style==2?.97f:1.16f,foil,accent,plate);
        Letter(row[1],style==1?ink:baseInk,130,ty,style==1?180:187,98,25);
        if(roman!="")Letter(roman,foil,130,311,85,34,23);
        else Spark(130,313,10,foil);
        foreach(int x in new[]{12,256})foreach(int h in new[]{0,352}){
            int sx=x==12?1:-1,sy=h==0?1:-1;
            if(d==2 || n%3==0){
                Poly(foil,x,h,x+sx*34,h,x,h+sy*34);
                Oval(dark,x+sx*9,h+sy*9,3,3);
            }else Spark(x+sx*13,h+sy*16,9,foil);
        }
        g.ResetTransform();
        using(var b=new LinearGradientBrush(new Rectangle(0,0,128,352),dark,field,0f)){
            b.InterpolationColors=new ColorBlend{Colors=new[]{dark,field,field,dark},Positions=new[]{0f,.18f,.78f,1f}};
            g.FillRectangle(b,0,0,128,352);
        }
        g.SetClip(new Rectangle(0,0,128,352));
        if(d==1 || style==3)for(int j=0;j<3;j++){
            float h=95+j*110;
            Poly(d==1?Hex("A92D43"):dark,0,h,128,h-61,128,h-21,0,h+40);
            Line(gold,4,0,h,128,h-61);
        }
        for(int j=0;j<=n%3;j++){
            Box(foil,0,18+j*13,128,6);
            Box(foil,0,328-j*13,128,6);
        }
        if(dictionary || style==1){Box(paper,0,103,128,133);Box(foil,0,102,128,5);Box(foil,0,233,128,5);}
        if(style==2 || style==5)Poly(foil,64,91,125,166,64,242,3,166);
        float cy=165+(n/6)*7;
        Oval(foil,64,cy,50,50);Oval(plate,64,cy,46,46);
        Mark(motif,64,cy,.89f,foil,accent,plate);
        Mark(crest,64,75,.45f,foil,accent,field);
        if(roman!="")Letter(roman,baseInk,64,264,118,58,42);
        else for(int j=0;j<=n/4;j++)Spark(64+(j-n/4*.5f)*(n>=20?15:26),270,11,foil);
        g.ResetClip();
    }
    static void Main(){
        var rows=File.ReadAllLines("Assets/StreamingAssets/Catalogue.psv").Skip(1).Where(l=>l.Length>0).Select(l=>l.Split('|')).ToArray();
        Directory.CreateDirectory("Builds");
        using(var output=new BinaryWriter(File.Create("Assets/Resources/Bindings.bytes")))
        using(var sheet=new Bitmap(1600,1170))
        using(var preview=Graphics.FromImage(sheet)){
            preview.Clear(Hex("DBCEB3"));
            preview.InterpolationMode=InterpolationMode.HighQualityBicubic;
            int slot=0;
            var unique=new HashSet<string>();
            var spines=new HashSet<string>();
            foreach(var row in rows)for(int v=1;v<=int.Parse(row[3]);v++){
                using(var bmp=new Bitmap(384,352,PixelFormat.Format24bppRgb))
                using(g=Graphics.FromImage(bmp))
                using(var stream=new MemoryStream()){
                    Draw(row,v);
                    bmp.Save(stream,ImageFormat.Png);
                    byte[] bytes=stream.ToArray();
                    if(!unique.Add(Convert.ToBase64String(bytes)))throw new Exception("Repeated artwork "+row[0]);
                    using(var spine=bmp.Clone(new Rectangle(0,0,128,352),PixelFormat.Format24bppRgb))
                    using(var block=new MemoryStream()){
                        spine.Save(block,ImageFormat.Png);
                        if(!spines.Add(Convert.ToBase64String(block.ToArray())))throw new Exception("Repeated spine "+row[0]);
                    }
                    output.Write(row[0]+"-"+v);output.Write(bytes.Length);output.Write(bytes);
                    if(v==1 && "A01 B01 C01 D01 E05 F01 F07 G02 H05 I08 J05 K01 K10 L01 M03 N02 O01 O02 O04 O08".Split(' ').Contains(row[0])){
                        preview.DrawImage(bmp,slot%5*320+10,slot/5*292+10,298,273);slot++;
                    }
                }
            }
            sheet.Save("Builds/Bindings.png",ImageFormat.Png);
            Console.WriteLine(rows.Length+" titles, "+unique.Count+" designs, "+spines.Count+" distinct spines.");
        }
    }
}
