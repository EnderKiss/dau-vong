using System;
class Tests {
    static void Check(bool value){if(!value)throw new Exception("Gameplay check failed");}
    static void Main(){
        int[][] paths={
            new[]{21,22,17,12,7,8,9,4},
            new[]{15,10,11,12,13,8,3,4},
            new[]{15,16,11,6,1,2,3,4},
            new[]{21,22,17,18,13,8,9,8,9,4},
            new[]{15,10,5,6,7,8,3,8,3,4},
            new[]{21,22,23,24,19,14,13,14,9,4},
            new[]{15,10,5,0,1,2,3,2,3,2,3,4},
            new[]{15,10,5,6,7,8,13,14,13,8,3,4},
            new[]{21,22,23,18,13,8,3,8,3,8,3,4},
        };
        for(int i=0;i<paths.Length;i++){
            Echo board=new Echo(i);
            Check(!board.Move(4) && !board.Move(19));
            foreach(int cell in paths[i]){
                int before=board.Hero;
                Check(board.Move(cell));
                board.Undo();
                Check(board.Hero==before && board.Move(cell));
            }
            Check(board.Won && board.Steps==board.Limit);
        }
        Console.WriteLine("9 puzzles solved, undo and limits OK");
        for(int level=0;level<9;level++){
            var puzzle=new Echo(level);
            while(!puzzle.Won){
                string path=string.Join(",",puzzle.Path);
                int move=puzzle.Hint();
                Check(path==string.Join(",",puzzle.Path));
                Check(move>=0 && puzzle.Move(move));
            }
            Check(puzzle.Hint()==-1);
        }
        var stuck=new Echo(0);
        Check(stuck.Move(21)&&stuck.Move(20)&&stuck.Hint()==-1);
        stuck.Undo();
        Check(stuck.Hint()>=0);
        Console.WriteLine("Solver, dead end and rollback OK");
    }
}
