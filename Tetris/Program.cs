using System;
using System.Threading;

namespace Tetris
{
    // Класс для представления фигур тетриса
    public class Figure
    {
        // Матрица фигуры (битовая карта)
        public int[,] Matrix { get; private set; }
        public int X { get; set; }
        public int Y { get; set; }

        // Все возможные фигуры
        private static readonly int[][,] Figures = new int[][,]
        {
            // I-фигура
            new int[,] { { 1, 1, 1, 1 } },
            // O-фигура
            new int[,] { { 1, 1 }, { 1, 1 } },
            // T-фигура
            new int[,] { { 0, 1, 0 }, { 1, 1, 1 } },
            // S-фигура
            new int[,] { { 0, 1, 1 }, { 1, 1, 0 } },
            // Z-фигура
            new int[,] { { 1, 1, 0 }, { 0, 1, 1 } },
            // L-фигура
            new int[,] { { 1, 0, 0 }, { 1, 1, 1 } },
            // J-фигура
            new int[,] { { 0, 0, 1 }, { 1, 1, 1 } }
        };

        private static readonly Random random = new Random();

        public Figure()
        {
            // Выбираем случайную фигуру
            int index = random.Next(Figures.Length);
            Matrix = (int[,])Figures[index].Clone();

            // Начальная позиция по центру верхней части поля
            X = (GameField.Width - Matrix.GetLength(1)) / 2;
            Y = 0;
        }

        // Вращение фигуры по часовой стрелке
        public void Rotate()
        {
            int rows = Matrix.GetLength(0);
            int cols = Matrix.GetLength(1);
            int[,] rotated = new int[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    rotated[j, rows - 1 - i] = Matrix[i, j];
                }
            }

            Matrix = rotated;
        }

        // Глубокое копирование фигуры
        public Figure Clone()
        {
            Figure clone = new Figure();
            clone.Matrix = (int[,])this.Matrix.Clone();
            clone.X = this.X;
            clone.Y = this.Y;
            return clone;
        }
    }

    // Класс для представления игрового поля
    public class GameField
    {
        public const int Width = 10;
        public const int Height = 20;

        private int[,] field = new int[Height, Width];

        public int[,] Field => field;

        // Проверка коллизий фигуры с границами поля или другими фигурами
        public bool CheckCollision(Figure figure)
        {
            for (int i = 0; i < figure.Matrix.GetLength(0); i++)
            {
                for (int j = 0; j < figure.Matrix.GetLength(1); j++)
                {
                    if (figure.Matrix[i, j] == 1)
                    {
                        int newX = figure.X + j;
                        int newY = figure.Y + i;

                        // Проверка границ поля
                        if (newX < 0 || newX >= Width || newY >= Height)
                            return true;

                        // Проверка столкновения с другими фигурами
                        if (newY >= 0 && field[newY, newX] == 1)
                            return true;
                    }
                }
            }
            return false;
        }

        // Фиксация фигуры на поле
        public void PlaceFigure(Figure figure)
        {
            for (int i = 0; i < figure.Matrix.GetLength(0); i++)
            {
                for (int j = 0; j < figure.Matrix.GetLength(1); j++)
                {
                    if (figure.Matrix[i, j] == 1)
                    {
                        int x = figure.X + j;
                        int y = figure.Y + i;

                        if (y >= 0 && y < Height && x >= 0 && x < Width)
                        {
                            field[y, x] = 1;
                        }
                    }
                }
            }
        }

        // Удаление заполненных линий
        public int ClearLines()
        {
            int linesCleared = 0;

            for (int i = Height - 1; i >= 0; i--)
            {
                bool lineFull = true;

                for (int j = 0; j < Width; j++)
                {
                    if (field[i, j] == 0)
                    {
                        lineFull = false;
                        break;
                    }
                }

                if (lineFull)
                {
                    linesCleared++;

                    // Сдвигаем все строки выше вниз
                    for (int k = i; k > 0; k--)
                    {
                        for (int j = 0; j < Width; j++)
                        {
                            field[k, j] = field[k - 1, j];
                        }
                    }

                    // Очищаем верхнюю строку
                    for (int j = 0; j < Width; j++)
                    {
                        field[0, j] = 0;
                    }

                    i++; // Проверяем эту же строку снова
                }
            }

            return linesCleared;
        }

        // Проверка конца игры (заполнена верхняя строка)
        public bool IsGameOver()
        {
            for (int j = 0; j < Width; j++)
            {
                if (field[0, j] == 1)
                    return true;
            }
            return false;
        }
    }

    // Класс игры
    public class Game
    {
        private GameField field;
        private Figure currentFigure;
        private Figure nextFigure;
        private int score;
        private int level;
        private int linesCleared;
        private bool gameOver;
        private int dropSpeed; // миллисекунды

        public Game()
        {
            field = new GameField();
            currentFigure = new Figure();
            nextFigure = new Figure();
            score = 0;
            level = 1;
            linesCleared = 0;
            gameOver = false;
            dropSpeed = 500;
        }

        // Движение фигуры влево
        public void MoveLeft()
        {
            Figure temp = currentFigure.Clone();
            temp.X--;

            if (!field.CheckCollision(temp))
            {
                currentFigure.X--;
            }
        }

        // Движение фигуры вправо
        public void MoveRight()
        {
            Figure temp = currentFigure.Clone();
            temp.X++;

            if (!field.CheckCollision(temp))
            {
                currentFigure.X++;
            }
        }

        // Вращение фигуры
        public void Rotate()
        {
            Figure temp = currentFigure.Clone();
            temp.Rotate();

            if (!field.CheckCollision(temp))
            {
                currentFigure.Rotate();
            }
        }

        // Быстрое падение
        public void DropDown()
        {
            Figure temp = currentFigure.Clone();
            temp.Y++;

            if (!field.CheckCollision(temp))
            {
                currentFigure.Y++;
            }
            else
            {
                LockFigure();
            }
        }

        // Мгновенное падение
        public void HardDrop()
        {
            Figure tempFigure = currentFigure.Clone();
            tempFigure.Y = currentFigure.Y;
            tempFigure.X = currentFigure.X;

            while (!field.CheckCollision(new Figure { X = tempFigure.X, Y = tempFigure.Y + 1 }) == false)
            {
                // Используем клон для проверки
                Figure checkFigure = currentFigure.Clone();
                checkFigure.Y = currentFigure.Y + 1;

                if (!field.CheckCollision(checkFigure))
                {
                    currentFigure.Y++;
                }
                else
                {
                    break;
                }
            }
            LockFigure();
        }

        // Фиксация фигуры и создание новой
        private void LockFigure()
        {
            field.PlaceFigure(currentFigure);

            int cleared = field.ClearLines();
            if (cleared > 0)
            {
                linesCleared += cleared;
                score += cleared * 100 * level;
                level = (linesCleared / 10) + 1;
                dropSpeed = Math.Max(100, 500 - (level - 1) * 50);
            }

            if (field.IsGameOver())
            {
                gameOver = true;
            }
            else
            {
                currentFigure = nextFigure;
                currentFigure.X = (GameField.Width - currentFigure.Matrix.GetLength(1)) / 2;
                currentFigure.Y = 0;
                nextFigure = new Figure();
            }
        }

        // Отрисовка игрового поля
        public void Draw()
        {
            Console.SetCursorPosition(0, 0);

            // Создаем временное поле для отрисовки
            int[,] drawField = (int[,])field.Field.Clone();

            // Добавляем текущую фигуру на поле для отрисовки
            for (int i = 0; i < currentFigure.Matrix.GetLength(0); i++)
            {
                for (int j = 0; j < currentFigure.Matrix.GetLength(1); j++)
                {
                    if (currentFigure.Matrix[i, j] == 1)
                    {
                        int x = currentFigure.X + j;
                        int y = currentFigure.Y + i;

                        if (y >= 0 && y < GameField.Height && x >= 0 && x < GameField.Width)
                        {
                            drawField[y, x] = 1;
                        }
                    }
                }
            }

            // Отрисовка верхней границы
            Console.WriteLine("╔" + new string('═', GameField.Width * 2) + "╗");

            // Отрисовка поля
            for (int i = 0; i < GameField.Height; i++)
            {
                Console.Write("║");
                for (int j = 0; j < GameField.Width; j++)
                {
                    if (drawField[i, j] == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("█ ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write("· ");
                    }
                }
                Console.WriteLine("║");
            }

            // Отрисовка нижней границы
            Console.WriteLine("╚" + new string('═', GameField.Width * 2) + "╝");

            // Информационная панель
            Console.WriteLine($"\nScore: {score}  Level: {level}  Lines: {linesCleared}");
            Console.WriteLine("\nControls: ← → - Move | ↑ - Rotate | ↓ - Soft Drop | Space - Hard Drop | Esc - Exit");
        }

        // Основной игровой цикл
        public void Run()
        {
            Console.CursorVisible = false;
            DateTime lastDrop = DateTime.Now;

            while (!gameOver)
            {
                // Обработка ввода
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);

                    switch (key.Key)
                    {
                        case ConsoleKey.LeftArrow:
                            MoveLeft();
                            break;
                        case ConsoleKey.RightArrow:
                            MoveRight();
                            break;
                        case ConsoleKey.UpArrow:
                            Rotate();
                            break;
                        case ConsoleKey.DownArrow:
                            DropDown();
                            lastDrop = DateTime.Now; // Сброс таймера
                            break;
                        case ConsoleKey.Spacebar:
                            HardDrop();
                            lastDrop = DateTime.Now;
                            break;
                        case ConsoleKey.Escape:
                            gameOver = true;
                            break;
                    }
                }

                // Автоматическое падение
                if ((DateTime.Now - lastDrop).TotalMilliseconds >= dropSpeed)
                {
                    DropDown();
                    lastDrop = DateTime.Now;
                }

                // Отрисовка
                Draw();

                // Небольшая задержка для снижения нагрузки на CPU
                Thread.Sleep(10);
            }

            // Конец игры
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════╗");
            Console.WriteLine("║      GAME OVER!        ║");
            Console.WriteLine("╚════════════════════════╝");
            Console.WriteLine($"\nFinal Score: {score}");
            Console.WriteLine($"Lines Cleared: {linesCleared}");
            Console.WriteLine($"Level Reached: {level}");
            Console.WriteLine("\nPress 'Y' to play again or any other key to exit...");

            if (Console.ReadKey(true).Key == ConsoleKey.Y)
            {
                Console.Clear();
                Game newGame = new Game();
                newGame.Run();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Tetris";

            // Установка кодировки для корректного отображения символов
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Game game = new Game();
            game.Run();
        }
    }
}