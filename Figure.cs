using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public abstract class Figure
    {
        public FigureType Type { get; protected set; }
        public FigureColor Color { get; protected set; }
        public bool HasMoved { get; set; } = false;

        public abstract bool IsValidMove(Position from, Position to, Board board);

        protected Figure(FigureColor color)
        {
            Color = color;
        }

    }
}
