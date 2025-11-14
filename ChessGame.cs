using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2LAB_3_
{
    public class ChessGame
    {
        private Board board;
        private ConsoleRend rend;
        private GameInput gameInput;
        private FigureColor currPlayer;

        public ChessGame()
        {
            board = new Board();
            rend = new ConsoleRend();
            gameInput = new GameInput();
            currPlayer = FigureColor.White;
        }

        public void Start()
        {
            board.Initialize();
            int moveCount = 0; // счетчик ходов

            while (true)
            {
                rend.CreateBoard(board, currPlayer, false);

                // Первые 2 хода не проверяем шах (чтобы избежать ложных срабатываний)
                bool isCheck = moveCount > 1 ? board.IsKingCheck(currPlayer) : false;

                if (isCheck)
                {
                    Console.WriteLine("ШАХ! Король " + currPlayer + " под атакой!");

                    if (IsCheckMate(currPlayer))
                    {
                        Console.WriteLine("МАТ! Игрок " + currPlayer + " проиграл!");
                        break;
                    }
                }

                Console.WriteLine("Ходит: " + currPlayer);

                var (from, to) = gameInput.GetMove();

                if (IsValidMove(from, to))
                {
                    MakeMove(from, to);
                    currPlayer = currPlayer == FigureColor.White ? FigureColor.Black : FigureColor.White;
                    moveCount++;
                }
                else
                {
                    Console.WriteLine("Неверный ход! Нажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }

        private bool IsCheckMate(FigureColor color)
        {
            if (!board.IsKingCheck(color))
                return false;

            return !HasValidMove(color);
        }

        private bool IsStal(FigureColor color)
        {
            if (board.IsKingCheck(color))
                return false;

            return !HasValidMove(color);
        }

        private bool HasValidMove(FigureColor color)
        {
            for (int fromX = 0; fromX < 8; fromX++)
            {
                for (int fromY = 0; fromY < 8; fromY++)
                {
                    Position from = new Position(fromX, fromY);
                    Figure figure = board[from];

                    if (figure != null && figure.Color == color)
                    {
                        for (int toX = 0; toX < 8; toX++)
                        {
                            for (int toY = 0; toY < 8; toY++)
                            {
                                Position to = new Position(toX, toY);
                                if (IsValidMove(from, to))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool IsValidMove(Position from, Position to)
        {
            // Проверяем, что позиции в пределах доски
            if (from.X < 0 || from.X >= 8 || from.Y < 0 || from.Y >= 8 ||
                to.X < 0 || to.X >= 8 || to.Y < 0 || to.Y >= 8)
                return false;

            Figure figure = board[from];
            if (figure == null || figure.Color != currPlayer)
                return false;

            return figure.IsValidMove(from, to, board);
        }

        private void MakeMove(Position from, Position to)
        {
            board[to] = board[from];
            board[from] = null;

            if (board[to] != null)
            {
                board[to].HasMoved = true;
            }
        }
    }
}