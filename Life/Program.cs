using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;
using System.Text.Json;
using System.Globalization;

namespace cli_life
{
    public class Cell
    {
        public bool IsAlive;
        public readonly List<Cell> neighbors = new List<Cell>();
        private bool IsAliveNext;
        public void DetermineNextLiveState()
        {
            int liveNeighbors = neighbors.Where(x => x.IsAlive).Count();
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

        public int Columns { get { return Cells.GetLength(0); } }
        public int Rows { get { return Cells.GetLength(1); } }
        public int Width { get { return Columns * CellSize; } }
        public int Height { get { return Rows * CellSize; } }

        public Board(int width, int height, int cellSize, double liveDensity = .1)
        {
            CellSize = cellSize;

            Cells = new Cell[width / cellSize, height / cellSize];
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    Cells[x, y] = new Cell();

            ConnectNeighbors();
            Randomize(liveDensity);
        }

        readonly Random rand = new Random();
        public void Randomize(double liveDensity)
        {
            foreach (var cell in Cells)
                cell.IsAlive = rand.NextDouble() < liveDensity;
        }

        public int CountAlive()
        {
            int count = 0;

            foreach (var cell in Cells)
                if (cell.IsAlive) count++;

            return count;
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
         public void SaveToFile(string path)
        {
            var lines = new List<string>();

            for (int y = 0; y < Rows; y++)
            {
                string line = "";
                for (int x = 0; x < Columns; x++)
                    line += Cells[x, y].IsAlive ? '1' : '0';

                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }
        public void LoadFromFile(string path)
        {
            var lines = File.ReadAllLines(path);

            for (int y = 0; y < Rows && y < lines.Length; y++)
            {
                for (int x = 0; x < Columns && x < lines[y].Length; x++)
                {
                    Cells[x, y].IsAlive = lines[y][x] == '1';
                }
            }
        }
    }
    class Config
    {
        public int width { get; set; }
        public int height { get; set; }
        public int cellSize { get; set; }
        public double density { get; set; }
        public int delay { get; set; }
    }
    class Program
    {

        static int RunSimulation(double density)
        {
            board = new Board(
                width: 50,
                height: 20,
                cellSize: 1,
                liveDensity: density);

            int previousAlive = -1;
            int stableSteps = 0;
            int generation = 0;
            int STABLE_THRESHOLD = 10;

            while (generation < 1000) 
            {
                int alive = board.CountAlive();

                if (alive == previousAlive)
                    stableSteps++;
                else
                    stableSteps = 0;

                if (stableSteps >= STABLE_THRESHOLD)
                    return generation;

                previousAlive = alive;

                board.Advance();
                generation++;
            }

            return generation; 
        }
        static double RunAverage(double density, int runs)
{
            int total = 0;

            for (int i = 0; i < runs; i++)
            {
                total += RunSimulation(density);
            }

            return (double)total / runs;
        }

        static int previousAlive = -1;
        static int stableSteps = 0;
        static int STABLE_THRESHOLD = 10; 
        static int generation = 0;
        static Board board;
        static int delay = 300;

        static private void Reset()
        {
            Config config;

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

            Console.WriteLine("Ищем config по пути: " + path);

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                config = JsonSerializer.Deserialize<Config>(json);

                Console.WriteLine("CONFIG ЗАГРУЖЕН");
            }
            else
            {
                Console.WriteLine("CONFIG НЕ НАЙДЕН → используем дефолт");

                config = new Config
                {
                    width = 100,
                    height = 40,
                    cellSize = 1,
                    density = 0.1,
                    delay = 1000
                };
            }

            if (config == null)
            {
                Console.WriteLine("CONFIG NULL → дефолт");

                config = new Config
                {
                    width = 100,
                    height = 40,
                    cellSize = 1,
                    density = 0.1,
                    delay = 1000
                };
            }

            board = new Board(
                width: config.width,
                height: config.height,
                cellSize: config.cellSize,
                liveDensity: config.density);

            delay = config.delay;

            Console.WriteLine($"width={config.width}, height={config.height}, density={config.density}, delay={config.delay}");
        }
        static void Render()
        {
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Columns; col++)   
                {
                    var cell = board.Cells[col, row];
                    if (cell.IsAlive)
                    {
                        Console.Write('*');
                    }
                    else
                    {
                        Console.Write(' ');
                    }
                }
                Console.Write('\n');
            }
        }
        static void RunInteractive()
        {
            board = new Board(50, 20, 1, 0.3);
            int delay = 300;

            Console.WriteLine("S - сохранить | L - загрузить");

            while (true)
            {
                Console.Clear();

                for (int row = 0; row < board.Rows; row++)
                {
                    for (int col = 0; col < board.Columns; col++)
                    {
                        var cell = board.Cells[col, row];
                        Console.Write(cell.IsAlive ? '*' : ' ');
                    }
                    Console.WriteLine();
                }

                if (Console.KeyAvailable)
                {
                    var k = Console.ReadKey(true);

                    if (k.Key == ConsoleKey.S)
                        board.SaveToFile("save.txt");

                    if (k.Key == ConsoleKey.L)
                        board.LoadFromFile("save.txt");
                }

                board.Advance();
                Thread.Sleep(delay);
            }
        }

        static void RunExperiment()
        {
            List<string> results = new List<string>();

            for (double density = 0.1; density <= 0.9; density += 0.1)
            {
                Console.WriteLine($"Запуск для density = {density:F1}");

                double avg = RunAverage(density, 20);

                string line = $"{density.ToString(CultureInfo.InvariantCulture)} {avg.ToString(CultureInfo.InvariantCulture)}";
                results.Add(line);

                Console.WriteLine(line);
            }

            string basePath = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..")
            );

            string dataDir = Path.Combine(basePath, "Data");
            Directory.CreateDirectory(dataDir);

            string filePath = Path.Combine(dataDir, "data.txt");

            File.WriteAllLines(filePath, results);

            Console.WriteLine($"Файл сохранён: {filePath}");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("1 - Визуализация");
            Console.WriteLine("2 - Эксперимент");

            var key = Console.ReadKey(true);

            if (key.KeyChar == '1')
            {
                RunInteractive();
            }
            else if (key.KeyChar == '2')
            {
                RunExperiment();
            }
        }
    }
}