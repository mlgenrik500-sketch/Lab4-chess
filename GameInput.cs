using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public class GameInput
    {
        public Position ParsePos(string input)
        {
            if (input.Length != 2)
                throw new ArgumentException("неверный ввод");

            char file = input[0];
            char rank = input[1];

            if (file < 'a' || file > 'h' || rank < '1' || rank > '8')
                throw new ArgumentException("позиция за пределом доски");

            return new Position(file - 'a', rank - '1');
        }
        
        public (Position from, Position to) GetMove()
        {
            while(true)
            {
                Console.Write("введите ход");
                string input = Console.ReadLine();

                try
                {
                    string[] parts = input.Split(' ');
                    if (parts.Length != 2) continue;

                    Position from = ParsePos(parts[0]);
                    Position to = ParsePos(parts[1]);

                    return (from, to);
                }
                catch
                {
                    Console.WriteLine("неверная форма ввода");
                }
            }
        }
    }
}
