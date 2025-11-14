using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public class ConsoleRend
    {
        public void CreateBoard(Board board, FigureColor currentPlayer, bool isCheck = false)
        {
            Console.Clear();
            Console.WriteLine("  a b c d e f g h");
            Console.WriteLine("  ----------------");

            for (int y = 7; y >= 0; y--)
            {
                Console.Write($"{y + 1}|");
                for (int x = 0; x < 8; x++)
                {
                    var figure = board[x, y];
                    if (figure == null)
                    {
                        Console.Write((x + y) % 2 == 0 ? ". " : "  ");
                    }
                    else
                    {
                        Console.Write(FigureSymb(figure) + " ");
                    }
                }
                Console.WriteLine($"|{y + 1}");
            }
            Console.WriteLine("  ----------------");
            Console.WriteLine("  a b c d e f g h");
        }

        private string FigureSymb(Figure figure)
        {
            switch (figure.Type)
            {
                case FigureType.Pawn:
                    return figure.Color == FigureColor.White ? "P" : "p";
                case FigureType.Rook:
                    return figure.Color == FigureColor.White ? "R" : "r";
                case FigureType.Knight:
                    return figure.Color == FigureColor.White ? "C" : "c";
                case FigureType.King:
                    return figure.Color == FigureColor.White ? "K" : "k";
                default:
                    return "?";
            }
        }
    }
}