using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public class King : Figure
    {
        public King(FigureColor color) : base(color)
        {
            Type = FigureType.King;
        }
        
        public override bool IsValidMove(Position from, Position to, Board board)
        {
            int deltX = (to.X - from.X);
            int deltY = (to.Y - from.Y);

            if (deltX <= 1 && deltY <= 1 && !(deltX == 0 && deltY == 0))
            {
                if (board[to] != null && board[to].Color == Color)
                    return false;
                
                return true;
            }
            
            return false;
        }
    }
}
