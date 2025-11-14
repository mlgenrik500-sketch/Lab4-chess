using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public class Pawn : Figure
    {
        public Pawn(FigureColor color) : base(color)
        {
            Type = FigureType.Pawn;
        }

        public override bool IsValidMove(Position from, Position to, Board board)
        {
            int direction = Color == FigureColor.White ? 1 : -1;
            int startRow = Color == FigureColor.White ? 1 : 6;

            if (from.X == to.X && to.Y == from.Y + direction && board[to] == null)
                return true;
            
            if (from.X == to.X && from.Y == startRow && to.Y == from.Y + 2 * direction && board[to] == null)
                return true;

            if (Math.Abs(to.X - from.X) == 1 && to.Y == from.Y + direction && board[to] != null && board[to].Color != Color)
                return true;
            return false;
        }
    }
}
