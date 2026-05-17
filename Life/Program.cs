using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;

namespace cli_life
{
    public class Cell
    {
        public bool IsAlive;
        public readonly List<Cell> neighbors = new List<Cell>();
        private bool IsAliveNext;

        public void DetermineNextLiveState()
        {
            int liveNeighbors = neighbors.Count(x => x.IsAlive);
            if (IsAlive)
                IsAliveNext = liveNeighbors == 2 || liveNeighbors == 3;
            else
                IsAliveNext = liveNeighbors == 3;
        }

        public void Advance()
        {
            IsAlive = IsAliveNext;
        }
    }

    public class Board
    {
        public readonly Cell[,] Cells;
        public readonly int CellSize;
        readonly Random rand = new Random();

        public int Columns { get { return Cells.GetLength(0); } }
        public int Rows { get { return Cells.GetLength(1); } }

        public Board(int width, int height, int cellSize, double liveDensity = 0.1)
        {
            CellSize = cellSize;
            Cells = new Cell[width / cellSize, height / cellSize];

            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    Cells[x, y] = new Cell();

            ConnectNeighbors();
            Randomize(liveDensity);
        }

        public void Randomize(double liveDensity)
        {
            foreach (var cell in Cells)
                cell.IsAlive = rand.NextDouble() < liveDensity;
        }

        public void Advance()
        {
            foreach (var cell in Cells)
                cell.DetermineNextLiveState();
            foreach (var cell in Cells)
                cell.Advance();
        }

        private void ConnectNeighbors()
        {
            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    int xL = (x > 0) ? x - 1 : Columns - 1;
                    int xR = (x < Columns - 1) ? x + 1 : 0;

                    int yT = (y > 0) ? y - 1 : Rows - 1;
                    int yB = (y < Rows - 1) ? y + 1 : 0;

                    Cells[x, y].neighbors.Add(Cells[xL, yT]);
                    Cells[x, y].neighbors.Add(Cells[x, yT]);
                    Cells[x, y].neighbors.Add(Cells[xR, yT]);
                    Cells[x, y].neighbors.Add(Cells[xL, y]);
                    Cells[x, y].neighbors.Add(Cells[xR, y]);
                    Cells[x, y].neighbors.Add(Cells[xL, yB]);
                    Cells[x, y].neighbors.Add(Cells[x, yB]);
                    Cells[x, y].neighbors.Add(Cells[xR, yB]);
                }
            }
        }

        // --- Новый: Сохранение состояния ---
        public void SaveState(string filename)
        {
            using (StreamWriter sw = new StreamWriter(filename))
            {
                for (int y = 0; y < Rows; y++)
                {
                    for (int x = 0; x < Columns; x++)
                        sw.Write(Cells[x, y].IsAlive ? '1' : '0');
                    sw.WriteLine();
                }
            }
        }

        // --- Новый: Загрузка состояния ---
        public void LoadState(string filename)
        {
            if (!File.Exists(filename))
                throw new FileNotFoundException($"File {filename} not found.");

            string[] lines = File.ReadAllLines(filename);
            for (int y = 0; y < Math.Min(Rows, lines.Length); y++)
                for (int x = 0; x < Math.Min(Columns, lines[y].Length); x++)
                    Cells[x, y].IsAlive = lines[y][x] == '1';
        }

        // --- Новый: Загрузка фигуры из файла ---
        public void LoadFigureFromFile(string filename, int startX, int startY)
        {
            if (!File.Exists(filename))
                throw new FileNotFoundException($"File {filename} not found.");

            string[] lines = File.ReadAllLines(filename);
            for (int y = 0; y < lines.Length; y++)
                for (int x = 0; x < lines[y].Length; x++)
                {
                    int boardX = startX + x;
                    int boardY = startY + y;
                    if (boardX < Columns && boardY < Rows)
                        Cells[boardX, boardY].IsAlive = lines[y][x] == '1';
                }
        }

        // --- Новый: Подсчет живых клеток ---
        public int CountAliveCells()
        {
            return Cells.Cast<Cell>().Count(c => c.IsAlive);
        }
    }

    class Program
    {
        static Board board;
        static int generationDelay = 1000;

        static void Render()
        {
            for (int y = 0; y < board.Rows; y++)
            {
                for (int x = 0; x < board.Columns; x++)
                    Console.Write(board.Cells[x, y].IsAlive ? '*' : ' ');
                Console.WriteLine();
            }
        }

        static void LoadSettings(string filename)
        {
            if (!File.Exists(filename))
                throw new FileNotFoundException($"Settings file {filename} not found.");

            string json = File.ReadAllText(filename);
            var settings = JsonSerializer.Deserialize<Dictionary<string, double>>(json);

            int width = Convert.ToInt32(settings["width"]);
            int height = Convert.ToInt32(settings["height"]);
            int cellSize = Convert.ToInt32(settings["cellSize"]);
            double density = settings["liveDensity"];
            generationDelay = Convert.ToInt32(settings["generationDelayMs"]);

            board = new Board(width, height, cellSize, density);
        }

        static void Main(string[] args)
        {
            LoadSettings("settings.json");

            // Загружаем фигуру в левый верхний угол
            board.LoadFigureFromFile("Figures/glider.txt", 1, 1);

            while (true)
            {
                Console.Clear();
                Render();
                Console.WriteLine($"Alive Cells: {board.CountAliveCells()}");
                board.Advance();
                Thread.Sleep(generationDelay);
            }
        }
    }
}
