using UnityEngine;

public partial class Game {
    const string Ink="#10192D", White="#FFF4DF", Mint="#65EBD0", Gold="#FFCB65", Coral="#FF706D", Muted="#95A6C4", Panel="#1E2D48";
    Texture2D scene, atlas;
    // Artwork bounds in pixels, measured from the top left of the source sheet.
    static readonly Rect[] Art={
        new Rect(48,15,330,388),new Rect(435,85,350,295),new Rect(818,20,415,380),
        new Rect(35,438,362,333),new Rect(448,438,356,333),new Rect(841,420,384,367),
        new Rect(36,792,360,458),new Rect(462,810,275,375),new Rect(803,795,435,422)
    };
    void Draw(int index, Vector2 center, float size, bool flip=false){
        Rect src=Art[index];
        float k=size/Mathf.Max(src.width,src.height);
        var dst=new Rect(center.x-src.width*k/2,center.y-src.height*k/2,src.width*k,src.height*k);
        GUI.DrawTextureWithTexCoords(dst,atlas,new Rect((flip?src.xMax:src.x)/1254,1-src.yMax/1254,(flip?-1:1)*src.width/1254,src.height/1254));
    }
    GUIStyle label;
    Font body,strong,display;
    bool menu=true,quiet,plain,still,holding,consumed;
    Vector2 pressed;
    AudioSource air,tap,bell;
    float curtain,pressedAt;
    System.Action pending;
    float Clock=>still?0:Time.time;
    void Awake(){
        Application.targetFrameRate=60;
        Screen.orientation=ScreenOrientation.Portrait;
        scene=Resources.Load<Texture2D>("Scene");
        atlas=Resources.Load<Texture2D>("Atlas");
        body=Resources.Load<Font>("Body");
        strong=Resources.Load<Font>("Strong");
        display=Resources.Load<Font>("Display");
        gameObject.AddComponent<AudioListener>();
        plain=PlayerPrefs.GetInt("plain")==1; quiet=PlayerPrefs.GetInt("mute")==1;
        still=PlayerPrefs.GetInt("still")==1;
        air=Voice("Air"); tap=Voice("Tap"); bell=Voice("Chime");
        air.loop=true; air.volume=.32f; air.mute=quiet; air.Play();
        Load();
    }
    AudioSource Voice(string key){
        var source=gameObject.AddComponent<AudioSource>();
        source.playOnAwake=false; source.clip=Resources.Load<AudioClip>(key);
        return source;
    }
    void Sound(bool ring=false,float pitch=1,float level=.48f){
        if(quiet)return;
        AudioSource v=ring?bell:tap;
        v.pitch=pitch;v.volume=level;v.Play();
    }
    void Change(System.Action action){
        if(still){action();return;}
        pending=action;curtain=Time.unscaledTime+.36f;
    }
    void Update(){
        if(pending!=null && Time.unscaledTime>=curtain-.18f){
            var next=pending;pending=null;next();
        }
        if(!menu && Time.unscaledTime>=curtain)Tick();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        PreviewInput();
#endif
    }
    static bool Hit(Vector2 p,float x,float y,float w,float h=48)=>new Rect(x,y,w,h).Contains(p);
    void Click(Vector2 p){
        if(!menu){Tap(p);return;}
        if(Hit(p,50,584,260,48)){plain=!plain;PlayerPrefs.SetInt("plain",plain?1:0);PlayerPrefs.Save();Sound();return;}
        if(Hit(p,64,392,232)){
            Sound(Festival);Change(()=>{menu=false;Begin();});
        }else if(Hit(p,64,452,232)){
            Sound();Change(()=>{menu=false;Fresh();});
        }else if(Hit(p,22,533,152)){
            quiet=!quiet;air.mute=quiet;tap.Stop();bell.Stop();
            PlayerPrefs.SetInt("mute",quiet?1:0);PlayerPrefs.Save();Sound(Festival);
        }else if(Hit(p,186,533,152)){
            still=!still;PlayerPrefs.SetInt("still",still?1:0);PlayerPrefs.Save();Sound();
        }
    }
    void OnGUI(){
        Rect safe=Screen.safeArea;
        float zoom=Mathf.Min(safe.width/360f,safe.height/640f);
        if(zoom<=0)return;
        Vector2 origin=new Vector2(safe.center.x,Screen.height-safe.center.y)-new Vector2(180,320)*zoom;
        var matrix=Matrix4x4.TRS(origin,Quaternion.identity,new Vector3(zoom,zoom,1));
        GUI.matrix=matrix;
        Event e=Event.current;
        if(e.type==EventType.MouseDown && e.button==0){
            pressed=e.mousePosition;pressedAt=Time.unscaledTime;
            holding=Time.unscaledTime>=curtain && Hit(pressed,0,0,360,640);
            consumed=holding && !menu && Instant(pressed);
            if(consumed)Click(pressed);
            e.Use();
        }else if(e.type==EventType.MouseUp && e.button==0){
            if(holding && !consumed && Vector2.Distance(e.mousePosition,pressed)<24) Click(pressed);
            holding=false;e.Use();
        }
        if(e.type!=EventType.Repaint)return;
        if(label==null)label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,padding=new RectOffset(),richText=false};
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        StartCapture();
        GUI.matrix=matrix;
#endif
        Rect full=new Rect(-origin.x/zoom,-origin.y/zoom,Screen.width/zoom,Screen.height/zoom);
        GUI.DrawTexture(full,scene,ScaleMode.ScaleAndCrop);
        // Keep the artwork legible on the title screen and subdued behind targets.
        Box(full.x,full.y,full.width,full.height,Shade,0,menu?.40f:(plain?1f:.76f));
        if(menu)Home();else Paint();
        float left=curtain-Time.unscaledTime;
        if(left>0)Box(full.x,full.y,full.width,full.height,Shade,0,Mathf.Clamp01(1-Mathf.Abs(left-.18f)/.18f));
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        EndCapture();
#endif
    }
    static Color Tint(string color,float alpha){
        ColorUtility.TryParseHtmlString(color,out var c);
        c.a=alpha;
        return c;
    }
    static void Box(float x,float y,float w,float h,string color,float r=0,float alpha=1){
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Tint(color,alpha),0,r);
    }
    static void Dot(Vector2 p,float radius,string color,float a=1){
        Box(p.x-radius,p.y-radius,2*radius,2*radius,color,radius,a);
    }
    static void Line(Vector2 a,Vector2 b,float w,string color,float opacity=1){
        var old=GUI.matrix;
        Vector2 v=b-a;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg,a);
        Box(a.x,a.y-w/2,v.magnitude,w,color,w/2,opacity);
        GUI.matrix=old;
    }
    void Text(float x,float y,string value,int size,string color=White,bool bold=false,bool title=false){
        label.font=title?display:bold?strong:body;
        label.fontSize=size;
        label.normal.textColor=Tint(color,1);
        GUI.Label(new Rect(x-180,y-50,360,100),value,label);
    }
    void Button(float x,float y,float w,string value,string color){
        bool down=holding && Hit(pressed,x,y,w) && Time.unscaledTime-pressedAt<2;
        if(down)y+=3;
        int r=Festival?5:23;
        Box(x,y+3,w,48,Shade,r);
        Box(x,y,w,46,color,r,down?.76f:1);
        if(Festival){
            Box(x+4,y+4,w-8,38,Ink,3,.47f);
            Box(x+5,y+5,w-10,36,color,3);
        }else{
            Dot(new Vector2(x+14,y+23),2.5f,Shade,.4f);
            Dot(new Vector2(x+w-14,y+23),2.5f,Shade,.4f);
        }
        Text(x+w/2,y+23,value,15,Ink,true);
    }
    void Home(){
        float t=Clock;
        Text(180,122,Title,Festival?42:59,Gold,false,true);
        Text(180,173,Subtitle,14,White,true);
        if(Festival){
            Swing(6,new Vector2(180,265+4*Mathf.Sin(t*1.5f)),133,7*Mathf.Sin(t*1.4f));
            Draw(7,new Vector2(103,283+6*Mathf.Sin(t*2)),31);
            Draw(7,new Vector2(251,238+6*Mathf.Cos(t*2)),23);
        }else{
            Draw(3,new Vector2(177,307),83);
            Swing(0,new Vector2(158,263+3*Mathf.Cos(t*2)),106,4*Mathf.Sin(t*2));
            Draw(1,new Vector2(227,268+7*Mathf.Sin(t*2)),73);
        }
        Text(180,362,Progress,15,White,true);
        Button(64,392,232,Primary,Gold);
        Button(64,452,232,Secondary,Accent);
        Box(18,530,324,54,Shade,20,.90f);
        Text(98,557,quiet?"Âm thanh tắt":"Âm thanh bật",13,White,true);
        Box(179,542,1,29,White,0,.26f);
        Text(260,557,still?"Ít chuyển động":"Chuyển động bật",13,White,true);
        Box(50,587,260,38,Shade,18,.94f);
        Text(180,606,plain?"Nền khi chơi   •   Đơn sắc":"Nền khi chơi   •   Tranh mờ",13,Accent,true);
    }
    void Swing(int id,Vector2 p,float size,float angle){
        var old=GUI.matrix;
        GUIUtility.RotateAroundPivot(angle,p);
        Draw(id,p,size);GUI.matrix=old;
    }
    void Burst(Vector2 p,float elapsed,string color){
        if(still || elapsed<0 || elapsed>.45f)return;
        float f=elapsed/.45f;
        for(int i=0;i<8;i++){
            float a=i*Mathf.PI/4;
            Dot(p+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*(14+19*f),2.7f-f*1.5f,color,1-f);
        }
    }
}

