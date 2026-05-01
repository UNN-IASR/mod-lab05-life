using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ScottPlot;

namespace cli_life
{
    public class Settings
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int CellSize { get; set; }
        public double LiveDensity { get; set; }
        public static Settings Load(string path)
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<Settings>(json);
            }
            else
            {
                var settings = new Settings { Width = 50, Height = 20, CellSize = 1, LiveDensity = 0.5 };
                File.WriteAllText(path, JsonSerializer.Serialize(settings));
                return settings;
            }
        }
    }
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
        }

        readonly Random rand = new Random();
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
        public void SaveFile(string path)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                for (int y = 0; y < Rows; y++)
                {
                    for (int x = 0; x < Columns; x++)
                        sw.Write(Cells[x, y].IsAlive ? '1' : '0');
                    sw.WriteLine();
                }
            }
        }
        public void LoadFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            for (int y = 0; y < Rows && y < lines.Length; y++)
            {
                string line = lines[y];
                for (int x = 0; x < Columns && x < line.Length; x++)
                    Cells[x, y].IsAlive = line[x] == '1';
            }
        }
        public List<List<(int x, int y)>> SearchComponents()
        {
            bool[,] visited = new bool[Columns, Rows];
            var components = new List<List<(int x, int y)>>();
            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (Cells[x, y].IsAlive && !visited[x, y])
                    {
                        var component = new List<(int x, int y)>();
                        var queue = new Queue<(int x, int y)>();
                        queue.Enqueue((x, y));
                        visited[x, y] = true;
                        while (queue.Count > 0)
                        {
                            var (cx, cy) = queue.Dequeue();
                            component.Add((cx, cy));
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                for (int dy = -1; dy <= 1; dy++)
                                {
                                    if (dx == 0 && dy == 0) continue;
                                    int nx = (cx + dx + Columns) % Columns;
                                    int ny = (cy + dy + Rows) % Rows;
                                    if (nx >= 0 && nx < Columns && ny >= 0 && ny < Rows &&
                                        Cells[nx, ny].IsAlive && !visited[nx, ny])
                                    {
                                        visited[nx, ny] = true;
                                        queue.Enqueue((nx, ny));
                                    }
                                }
                            }
                        }
                        components.Add(component);
                    }
                }
            }
            return components;
        }
        private static readonly HashSet<(int x, int y)> block = new() { (0, 0), (0, 1), (1, 0), (1, 1) };
        private static readonly HashSet<(int x, int y)> tub = new() { (0, 1), (1, 0), (1, 2), (2, 1) };
        private static readonly HashSet<(int x, int y)> beehive = new() { (0, 1), (1, 0), (1, 2), (2, 0), (2, 2), (3, 1) };
        private static readonly HashSet<(int x, int y)> boat = new() { (0, 1), (1, 0), (1, 2), (2, 1), (2, 2) };
        private static readonly HashSet<(int x, int y)> loaf = new() { (0, 1), (0, 2), (1, 0), (1, 3), (2, 1), (2, 3), (3, 2) };
        private static readonly HashSet<(int x, int y)> pond = new() { (0, 1), (0, 2), (1, 0), (1, 3), (2, 0), (2, 3), (3, 1), (3, 2) };
        
        private static readonly Dictionary<string, List<HashSet<(int x, int y)>>> patterns = new()
        {
            ["Block"] = GetVariations(block),
            ["Tub"] = GetVariations(tub),
            ["Beehive"] = GetVariations(beehive),
            ["Boat"] = GetVariations(boat),
            ["Loaf"] = GetVariations(loaf),
            ["Pond"] = GetVariations(pond)
        };
        private static List<HashSet<(int x, int y)>> GetVariations(HashSet<(int x, int y)> pattern)
        {
            var result = new List<HashSet<(int, int)>>();
            var current = pattern;
            for (int i = 0; i < 4; i++)
            {
                result.Add(new HashSet<(int, int)>(current));
                current = Rotate90(current);
            }
            var unique = new List<HashSet<(int, int)>>();
            foreach (var set in result)
                if (!unique.Any(u => u.SetEquals(set)))
                    unique.Add(set);
            return unique;
        }
        private static HashSet<(int x, int y)> Rotate90(HashSet<(int x, int y)> set)
        {
            var rotated = new HashSet<(int, int)>();
            foreach (var (x, y) in set)
                rotated.Add((y, -x));
            return Normalize(rotated);
        }
        private static HashSet<(int x, int y)> Normalize(HashSet<(int x, int y)> set)
        {
            if (set.Count == 0) return new HashSet<(int, int)>();
            int minX = set.Min(p => p.x);
            int minY = set.Min(p => p.y);
            var result = new HashSet<(int, int)>();
            foreach (var (x, y) in set)
                result.Add((x - minX, y - minY));
            return result;
        }
        public string ClassifyComponent(List<(int x, int y)> component)
        {
            var normalized = Normalize(new HashSet<(int, int)>(component));
            foreach (var kvp in patterns)
                if (kvp.Value.Any(pattern => pattern.SetEquals(normalized)))
                    return kvp.Key;
            return "Unknown";
        }
        public int CountALive()
        {
            int count = 0;
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    if (Cells[x, y].IsAlive)
                        count++;
            return count;
        }
    }
    public class AnalysisGenerations
    {
        private readonly int width;
        private readonly int height;
        private readonly int cellSize;
        private readonly double[] densities;
        private readonly int countRuns;
        private readonly int maxGenerations;
        private readonly int stableThreshold;
        public AnalysisGenerations(int width, int height, int cellSize, double[] densities,
                             int countRuns = 10, int maxGenerations = 500, int stableThreshold = 5)
        {
            this.width = width;
            this.height = height;
            this.cellSize = cellSize;
            this.densities = densities;
            this.countRuns = countRuns;
            this.maxGenerations = maxGenerations;
            this.stableThreshold = stableThreshold;
        }
        public void RunAnalysis(string outputPath)
        {
            Console.Clear();
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Density;Average generation");
                Console.WriteLine("Плотность/Среднее число поколений");
                foreach (double density in densities)
                {
                    int totalGens = 0;
                    for (int i = 0; i < countRuns; i++)
                    {
                        int gens = StableGeneration(density);
                        totalGens += gens;
                    }
                    double average = (double)totalGens / countRuns;
                    writer.WriteLine($"{density:F2};{average:F2}");
                    Console.WriteLine($"{density:F2}\t{average:F2}");
                }
            }
        }
        private int StableGeneration(double density)
        {
            var board = new Board(width, height, cellSize);
            board.Randomize(density);
            int liveCount = board.CountALive();
            int stableCounter = 0;
            for (int generation = 0; generation < maxGenerations; generation++)
            {
                board.Advance();
                int newLiveCount = board.CountALive();
                if (newLiveCount == liveCount)
                    stableCounter++;
                else
                    stableCounter = 0;

                if (stableCounter >= stableThreshold)
                    return generation + 1;

                liveCount = newLiveCount;
            }
            return maxGenerations;
        }
    }
    class Program
    {
        static Board board;
        static Settings settings;
        static bool run = true;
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
        static void CheckKey()
        {
            if (!Console.KeyAvailable) return;
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.S:
                    board.SaveFile("savedState.txt");
                    Thread.Sleep(500);
                    break;
                case ConsoleKey.L:
                    if (File.Exists("savedState.txt"))
                        board.LoadFile("savedState.txt");
                    else
                        Console.WriteLine("Файл savedState.txt не найден");
                    Thread.Sleep(500);
                    break;
                case ConsoleKey.C:
                    ShowStatistics();
                    break;
                case ConsoleKey.F:
                    ShowClassification();
                    break;
                case ConsoleKey.Q:
                    run = false;
                    break;
            }
        }
        static void ShowStatistics()
        {
            var components = board.SearchComponents();
            int totalLive = components.Sum(c => c.Count);
            Console.WriteLine($"Количество живых клеток: {totalLive}");
            Console.WriteLine($"Количество комбинаций: {components.Count}");
            for (int i = 0; i < components.Count; i++)
            {
                Console.WriteLine($"Комбинация {i + 1}: содержит {components[i].Count} живых клеток");
            }
            Console.ReadKey(true);
        }
        static void ShowClassification()
        {
            var components = board.SearchComponents();
            if (components.Count == 0)
            {
                Console.WriteLine("Нет живых клеток.");
            }
            else
            {
                for (int i = 0; i < components.Count; i++)
                {
                    string type = board.ClassifyComponent(components[i]);
                    Console.WriteLine($"Компонента {i + 1} (размер {components[i].Count}): {type}");
                }
            }
            Console.ReadKey(true);
        }
        static void RunStabilityAnalysis()
        {
            double[] densities = { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9 };
            int countRuns = 10;
            int maxGenerations = 500;
            int stabilityThreshold = 5;
            var analyzer = new AnalysisGenerations(
                settings.Width,
                settings.Height,
                settings.CellSize,
                densities,
                countRuns,
                maxGenerations,
                stabilityThreshold
            );
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataFolder);
            string outputFile = Path.Combine(dataFolder, "data.txt");

            analyzer.RunAnalysis(outputFile);

            string plotPath = Path.Combine(dataFolder, "plot.png");
            GeneratePlotFromFile(outputFile, plotPath);
            Console.ReadKey(true);
        }
        static void GeneratePlotFromFile(string filePath, string outputPath, int width = 600, int height = 500)
        {
            var densities = new List<double>();
            var averages = new List<double>();

            foreach (string line in File.ReadLines(filePath).Skip(1))
            {
                string[] parts = line.Split(';');
                if (parts.Length >= 2 && double.TryParse(parts[0], out double density) && double.TryParse(parts[1], out double avg))
                {
                    densities.Add(density);
                    averages.Add(avg);
                }
            }
            if (densities.Count == 0)
                throw new InvalidOperationException("В файле нет числовых данных.");
            Plot myPlot = new();
            myPlot.Add.Scatter(densities.ToArray(), averages.ToArray());

            myPlot.Title("Зависимость среднего числа поколений от плотности");
            myPlot.XLabel("Плотность популяции");
            myPlot.YLabel("Среднее число поколений до стабилизации");

            myPlot.SavePng(outputPath, width, height);
        }
        static void Main(string[] args)
        {
            settings = Settings.Load("settings.json");
            board = new Board(settings.Width, settings.Height, settings.CellSize, settings.LiveDensity);
            
            bool initialize = false;
            while (!initialize)
            {
                Console.Clear();
                Console.WriteLine("1. Новая случайная колония");
                Console.WriteLine("2. Загрузить состояние из файла");
                Console.WriteLine("3. Загрузить фигуру каравай (loaf.txt)");
                Console.WriteLine("4. Загрузить фигуру планер (glider.txt)");
                Console.WriteLine("5. Загрузить фигуру жаба (toad.txt)");
                Console.WriteLine("6. Загрузить фигуру часы (watch.txt)");
                Console.WriteLine("7. Анализ стабилизации при разной плотности");
                Console.WriteLine("8. Выход");
                Console.Write("Введите номер: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        board.Randomize(settings.LiveDensity);
                        initialize = true;
                        break;
                    case "2":
                        if (File.Exists("savedState.txt"))
                        {
                            board.LoadFile("savedState.txt");
                            initialize = true;
                        }
                        break;
                    case "3":
                        if (File.Exists("figures/loaf.txt"))
                        {
                            board.LoadFile("figures/loaf.txt");
                            initialize = true;
                        }
                        break;
                    case "4":
                        if (File.Exists("figures/glider.txt"))
                        {
                            board.LoadFile("figures/glider.txt");
                            initialize = true;
                        }
                        break;
                    case "5":
                        if (File.Exists("figures/toad.txt"))
                        {
                            board.LoadFile("figures/toad.txt");
                            initialize = true;
                        }
                        break;
                    case "6":
                        if (File.Exists("figures/watch.txt"))
                        {
                            board.LoadFile("figures/watch.txt");
                            initialize = true;
                        }
                        break;
                    case "7":
                        RunStabilityAnalysis();
                        break;
                    case "8":
                        return;
                    default:
                        break;
                }
            }

            while (run)
            {
                Console.Clear();
                Render();
                board.Advance();
                CheckKey();
                Thread.Sleep(1000);
            }
        }
    }
}