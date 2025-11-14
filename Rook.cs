using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public class Rook : Figure
    {
        public Rook(FigureColor color) : base(color)
        {
            Type = FigureType.Rook;
        }

        public override bool IsValidMove(Position from, Position to, Board board)
        {
            if (from.X != to.X && from.Y != to.Y)
                return false;

            if (board[to] != null && board[to].Color == Color)
                return false;

            if (!IsLineClear(from, to, board))
                return false;
            return true;
        }
        
        private bool IsLineClear(Position from, Position to, Board board)
        {
            if (from.Y == to.Y)
            {
                int startX = Math.Min(from.X, to.X) + 1;
                int endX = Math.Max(from.X, to.X);

                for (int x = startX; x < endX; x++)
                {
                    if (board[x, from.Y] != null)
                        return false;
                }
            }
            else if (from.X == to.X)
            {
                int startY = Math.Min(from.Y, to.Y) + 1;
                int endY = Math.Max(from.Y, to.Y);
                
                for (int y = startY; y < endY; y++)
                {
                    if (board[from.X, y] != null)
                        return false;
                }
            }
            return true;
        }
    }
}
