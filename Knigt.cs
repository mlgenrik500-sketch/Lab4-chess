using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public class Knight : Figure
    {
        public Knight(FigureColor color) : base(color)
        {
            Type = FigureType.Knight;
        }

        public override bool IsValidMove(Position from, Position to, Board board)
        {
            int delX = Math.Abs(to.X - from.X);
            int delY = Math.Abs(to.Y - from.Y);

            bool isKnightMove = (delX == 2 && delY == 1) || (delX == 1 && delY == 2);
            if (!isKnightMove)
                return false;
            
            if (board[to] != null && board[to].Color == Color)
                    return false;
            
            return true;
        }
    }
}
