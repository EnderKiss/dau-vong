using System.Collections.Generic;

public sealed class Echo {
    public static readonly string[] Maps={
        ".#.#G..P.....#.....#S....",
        "#...G..#.....P..#.#.S..#.",
        "#P!.G.......#..!.#..S#!..",
        "....G#.#P..##.#.#!..S..#.",
        "#...G!.!P!....!.#!#!S...#",
        "..##G.#..!....P##..!S.!!!",
        "...PG.#.!#.#.#.!#...S.#!.",
        "###!G!...#.#!P..#.!.S#...",
        "#!!PG.#...!#..####..S...#",
    };
    public readonly int Level, Delay, Limit;
    public readonly string Map;
    public readonly List<int> Path = new List<int>{20};
    public int Steps => Path.Count-1;
    public int Hero => Path[Steps];
    public int Shadow => Path[System.Math.Max(0,Steps-Delay)];
    public bool Won => Hero==4 && Map[Shadow]=='P';
    public Echo(int level){
        Level=level;
        Map=Maps[level];
        Delay=3+level/3;
        Limit=8+2*(level/3);
    }
    public bool Can(int cell){
        if(cell<0 || cell>=25 || Map[cell]=='#' || Won || Steps>=Limit) return false;
        if(Map[cell]=='!' && Path.Contains(cell))return false;
        if(System.Math.Abs(cell%5-Hero%5)+System.Math.Abs(cell/5-Hero/5)!=1)return false;
        return cell!=4 || Map[Path[System.Math.Max(0,Steps+1-Delay)]]=='P';
    }
    public bool Move(int cell){
        if(!Can(cell))return false;
        Path.Add(cell);
        return true;
    }
    // Search legal continuations only. Restore the trail even on success.
    public int Hint(){
        if(Won)return -1;
        for(int end=Steps+1;end<=Limit;end++){
            int next=Search(end,Map.IndexOf('P'));
            if(next>=0)return next;
        }
        return -1;
    }
    static int Distance(int a,int b){
        return System.Math.Abs(a%5-b%5)+System.Math.Abs(a/5-b/5);
    }
    static readonly int[] Directions={1,-5,-1,5};
    int Search(int end,int plate){
        int left=end-Steps, switchAt=end-Delay;
        if(left<=0 || Distance(Hero,4)>left || switchAt<0)return -1;
        if(switchAt<=Steps){
            if(Path[switchAt]!=plate)return -1;
        }else if(Distance(Hero,plate)>switchAt-Steps)return -1;
        foreach(int delta in Directions){
            int next=Hero+delta;
            if(!Move(next))continue;
            bool solves=Won ? Steps==end : Search(end,plate)>=0;
            Undo();
            if(solves)return next;
        }
        return -1;
    }
    public void Undo(){if(Steps>0)Path.RemoveAt(Steps);}
}
