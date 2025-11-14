using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public class Board
    {
        private Figure[,] squares = new Figure[8, 8];

        public Figure this[Position pos]
        {
            get => squares[pos.X, pos.Y];
            set => squares[pos.X, pos.Y] = value;
        }

        public Figure this[int x, int y]
        {
            get => squares[x, y];
            set => squares[x, y] = value;
        }

        public void Initialize()
        {
            // Очистка доски
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    squares[x, y] = null;
                }
            }

            // Ладьи
            this[0, 0] = new Rook(FigureColor.White);
            this[7, 0] = new Rook(FigureColor.White);
            this[0, 7] = new Rook(FigureColor.Black);
            this[7, 7] = new Rook(FigureColor.Black);

            // Кони
            this[1, 0] = new Knight(FigureColor.White);
            this[6, 0] = new Knight(FigureColor.White);
            this[1, 7] = new Knight(FigureColor.Black);
            this[6, 7] = new Knight(FigureColor.Black);

            // Короли
            this[4, 0] = new King(FigureColor.White);
            this[4, 7] = new King(FigureColor.Black);

            // Пешки
            for (int i = 0; i < 8; i++)
            {
                this[i, 1] = new Pawn(FigureColor.White);
                this[i, 6] = new Pawn(FigureColor.Black);
            }
        }

        public Position FindKingPos(FigureColor color)
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var figure = this[x, y];
                    // ИСПРАВЛЕНИЕ: было && вместо &&
                    if (figure != null && figure.Type == FigureType.King && figure.Color == color)
                    {
                        return new Position(x, y);
                    }
                }
            }
            throw new Exception(color + " король не найден на доске");
        }

        public bool IsKingCheck(FigureColor kingColor)
        {
            try
            {
                Position kingPos = FindKingPos(kingColor);
                FigureColor oppColor = kingColor == FigureColor.White ? FigureColor.Black : FigureColor.White;

                for (int x = 0; x < 8; x++)
                {
                    for (int y = 0; y < 8; y++)
                    {
                        var figure = this[x, y];
                        if (figure != null && figure.Color == oppColor)
                        {
                            Position from = new Position(x, y);
                            // Проверяем, может ли фигура противника атаковать короля
                            if (figure.IsValidMove(from, kingPos, this))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                // Если король не найден, считаем что шаха нет
                Console.WriteLine("Ошибка при проверке шаха: " + ex.Message);
                return false;
            }
        }

        // Вспомогательный метод для проверки, находится ли позиция в пределах доски
        public bool IsPositionValid(Position pos)
        {
            return pos.X >= 0 && pos.X < 8 && pos.Y >= 0 && pos.Y < 8;
        }
    }
}