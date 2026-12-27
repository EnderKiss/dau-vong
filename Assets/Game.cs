using UnityEngine;

public partial class Game : MonoBehaviour {
    static readonly bool Festival=false;
    const string Title="Dấu Vọng", Shade="#06251F",Accent="#BBDDB5";
    string Subtitle=>"Cùng bóng nhỏ tìm đường về";
    string Progress=>"Màn "+(board.Level+1)+" / 9    •    Bóng trễ "+board.Delay+" bước";
    string Primary=>board.Steps==0 && board.Level==0?"Vào rừng":"Tiếp tục";
    string Secondary=>"Chọn màn";
    bool choosing, assisted;
    int hint=-2;
    static int Medal(int level)=>PlayerPrefs.GetInt("medal."+level);
    void Award(){
        int rank=assisted?1:2;
        PlayerPrefs.SetInt("medal."+board.Level,Mathf.Max(rank,Medal(board.Level)));
        PlayerPrefs.Save();
    }
    Echo board;
    void Begin(){choosing=false;}
    void Fresh(){choosing=true;}
    bool Instant(Vector2 p)=>!choosing && p.y>137 && p.y<450;
    void Tick(){}
    void Choose(){
        Text(180,112,"Chọn màn",45,Gold,false,true);
        for(int i=0;i<9;i++) {
            int x=39+(i%3)*98,y=205+(i/3)*82;
            int rank=Medal(i);
            Button(x,y,86,(i+1).ToString(),rank==2?Gold:rank==1?Mint:White);
            if(i==board.Level)Box(x+29,y+53,28,3,Gold,1);
        }
        Text(180,449,"Vàng • tự giải     Xanh • có gợi ý",14);
        Text(180,475,"Gạch dưới là màn đang chơi",13,Accent);
        Button(80,508,200,"Trở về",Accent);
    }
    float moved=-1, warning=-1;
    Vector2 from, ghostFrom;
    void Load(){ StartLevel(Mathf.Clamp(PlayerPrefs.GetInt("level"),0,Echo.Maps.Length-1)); }
    void StartLevel(int level){
        board=new Echo(level);
        hint=-2; assisted=false;
        moved=warning=-1;
        PlayerPrefs.SetInt("level",level);
        PlayerPrefs.Save();
    }
    static Vector2 Pos(int i)=>new Vector2(56+i%5*62,170+i/5*62);
    void Tap(Vector2 p){
        if(choosing){
            if(Hit(p,80,508,200)){Sound();Change(()=>menu=true);}
            for(int i=0;i<9;i++)if(Hit(p,39+i%3*98,205+i/3*82,86)){
                int n=i;Sound();Change(()=>{StartLevel(n);choosing=false;});return;
            }
            return;
        }
        if(Hit(p,10,11,78)){Sound();Change(()=>menu=true);return;}
        if(!board.Won && Hit(p,130,552,100)){
            hint=board.Hint(); assisted=true; Sound(true,1.15f);return;
        }
        if(p.y>=552 && p.y<=600){
            if(board.Won){if(p.x>=24 && p.x<=336){Sound(true);Change(()=>StartLevel((board.Level+1)%Echo.Maps.Length));}return;}
            if(p.x>=24 && p.x<=122){Sound(false,.75f);board.Undo();hint=-2;moved=warning=-1;}
            if(p.x>=238 && p.x<=336){Sound();Change(()=>StartLevel(board.Level));}
            return;
        }
        if(board.Won)return;
        for(int i=0;i<25;i++)if(Vector2.Distance(p,Pos(i))<31){
            from=Pos(board.Hero);ghostFrom=Pos(board.Shadow);
            if(board.Move(i)){hint=-2;if(board.Won)Award();moved=Time.time;warning=-1;Sound(board.Won,board.Won?1.25f:1+.04f*(board.Steps%3));}
            else {warning=Time.time;moved=-1;Sound(false,.56f,.22f);}
            return;
        }
    }
    void Paint(){
        if(choosing){Choose();return;}
        float t=Time.time;
        Box(10,14,78,41,Shade,18,.95f);
        Text(49,34,"Menu",14,Accent,true);
        Text(180,34,Title,34,White,false,true);
        Text(302,34,"Màn "+(board.Level+1)+"/9",14,Gold,true);
        Text(180,96,"Vào cổng khi bóng đứng trên vòng ngọc",15,White,true);
        Text(180,120,"Bóng theo sau bạn "+board.Delay+" bước",13,Mint);
        for(int i=0;i<25;i++){
            Vector2 v=Pos(i);
            char c=board.Map[i];
            bool gone=c=='!' && board.Path.Contains(i) && board.Hero!=i;
            if(c=='#'||gone)continue;
            if(board.Can(i)){
                Box(v.x-30,v.y-28,60,56,Gold,10,.95f);
            }
            Draw(c=='!'?4:3,v,57,(0x5a319c & (1<<i))!=0);
            if(i==hint){
                Dot(v,18,Shade);Dot(v,14,Mint);Dot(v,8,Shade);
                Dot(v,4,White);
            }
            if(c=='P')Draw(5,v,46);
            if(c=='G')Draw(2,v+Vector2.down*5,54);
        }
        for(int j=Mathf.Max(1,board.Steps-board.Delay+1);j<=board.Steps;j++)
            Line(Pos(board.Path[j-1]),Pos(board.Path[j]),5,Mint,.42f);
        float f=still?1:Mathf.SmoothStep(0,1,(t-moved)*5);
        Vector2 hero=Vector2.Lerp(from,Pos(board.Hero),f);
        Vector2 ghost=Vector2.Lerp(ghostFrom,Pos(board.Shadow),f);
        Swing(0,hero+new Vector2(0,-6+1.5f*Mathf.Sin(Clock*2)-12*Mathf.Sin(f*Mathf.PI)),51,Mathf.Sign(hero.x-from.x)*9*Mathf.Sin(f*Mathf.PI));
        Burst(Pos(board.Hero),t-moved,board.Won?Gold:Mint);
        Draw(1,ghost+new Vector2(0,2*Mathf.Sin(Clock*2.6f))+(board.Shadow==board.Hero?new Vector2(-16,10):Vector2.zero),37);
        for(int i=0;i<board.Limit;i++)
            Box(26+i*310f/board.Limit,468,310f/board.Limit-4,6,i<board.Steps?Panel:Gold,3);
        bool stuck=true;
        for(int i=0;i<25;i++)if(board.Can(i))stuck=false;
        Text(180,495,board.Won?(assisted?"Cổng đã mở!":"Tự giải • Huy hiệu vàng"):hint==-1?"Ngõ cụt • Hãy lùi một bước":hint>=0?"Đi tới ô có chấm xanh":stuck?"Hết đường đi • Hãy lùi một bước":t-warning<1?"Chọn ô có viền vàng": "Còn "+(board.Limit-board.Steps)+" bước",18,board.Won?Mint:stuck?Coral:White,true);
        Text(180,517,board.Won?"Thành tích tốt nhất đã được lưu":board.Level>=2?"Ô nứt chỉ đi qua được một lần":"Chạm ô viền vàng để di chuyển",13,White);
        if(board.Won)Button(24,552,312,board.Level==8?"Hoàn thành • Chơi lại từ đầu":"Màn tiếp theo",Mint);
        else {Button(22,552,100,"Lùi",Accent);Button(130,552,100,"Gợi ý",Mint);Button(238,552,100,"Chơi lại",Gold);}
    }
}
