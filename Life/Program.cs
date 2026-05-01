using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace cli_life
{
    public class Settings
    {
        public int Width      { get; set; } = 50;
        public int Height     { get; set; } = 20;
        public int CellSize   { get; set; } = 1;
        public double Density { get; set; } = 0.5;
        public int DelayMs    { get; set; } = 1000;

        public static Settings Load(string path)
        {
            if (!File.Exists(path))
                return new Settings();
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
        }

        public void Save(string path)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path, JsonSerializer.Serialize(this, options));
        }
    }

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

        public int Columns { get { return Cells.GetLength(0); } }
        public int Rows    { get { return Cells.GetLength(1); } }
        public int Width   { get { return Columns * CellSize; } }
        public int Height  { get { return Rows * CellSize; } }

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
                    Cells[x, y].neighbors.Add(Cells[x,  yT]);
                    Cells[x, y].neighbors.Add(Cells[xR, yT]);
                    Cells[x, y].neighbors.Add(Cells[xL, y ]);
                    Cells[x, y].neighbors.Add(Cells[xR, y ]);
                    Cells[x, y].neighbors.Add(Cells[xL, yB]);
                    Cells[x, y].neighbors.Add(Cells[x,  yB]);
                    Cells[x, y].neighbors.Add(Cells[xR, yB]);
                }
            }
        }

        public void SaveState(string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{Columns} {Rows} {CellSize}");
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                    sb.Append(Cells[col, row].IsAlive ? '1' : '0');
                sb.AppendLine();
            }
            File.WriteAllText(path, sb.ToString());
        }

        public static Board LoadState(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string[] header = lines[0].Split(' ');
            int cols     = int.Parse(header[0]);
            int rows     = int.Parse(header[1]);
            int cellSize = int.Parse(header[2]);

            var board = new Board(cols * cellSize, rows * cellSize, cellSize, 0.0);
            for (int row = 0; row < rows && row + 1 < lines.Length; row++)
                for (int col = 0; col < cols && col < lines[row + 1].Length; col++)
                    board.Cells[col, row].IsAlive = lines[row + 1][col] == '1';
            return board;
        }

        public int CountAlive() =>
            Cells.Cast<Cell>().Count(c => c.IsAlive);

        public List<List<(int col, int row)>> GetCombinations()
        {
            var visited = new bool[Columns, Rows];
            var result  = new List<List<(int, int)>>();

            for (int col = 0; col < Columns; col++)
            {
                for (int row = 0; row < Rows; row++)
                {
                    if (!Cells[col, row].IsAlive || visited[col, row])
                        continue;

                    var group = new List<(int, int)>();
                    var queue = new Queue<(int, int)>();
                    queue.Enqueue((col, row));
                    visited[col, row] = true;

                    while (queue.Count > 0)
                    {
                        var (c, r) = queue.Dequeue();
                        group.Add((c, r));

                        for (int dc = -1; dc <= 1; dc++)
                        {
                            for (int dr = -1; dr <= 1; dr++)
                            {
                                if (dc == 0 && dr == 0) continue;
                                int nc = (c + dc + Columns) % Columns;
                                int nr = (r + dr + Rows)    % Rows;
                                if (!visited[nc, nr] && Cells[nc, nr].IsAlive)
                                {
                                    visited[nc, nr] = true;
                                    queue.Enqueue((nc, nr));
                                }
                            }
                        }
                    }
                    result.Add(group);
                }
            }
            return result;
        }

        public static string ClassifyCombination(List<(int col, int row)> combo)
        {
            int minC = combo.Min(p => p.col);
            int minR = combo.Min(p => p.row);
            var normalized = combo
                .Select(p => (p.col - minC, p.row - minR))
                .OrderBy(p => p.Item2)
                .ThenBy(p => p.Item1)
                .ToList();

            foreach (var (name, pattern) in KnownPatterns)
            {
                var candidate = pattern;
                for (int rot = 0; rot < 4; rot++)
                {
                    if (Match(normalized, candidate))
                        return name;
                    candidate = Rotate(candidate);
                }
            }
            return null;
        }

        private static bool Match(List<(int, int)> a, List<(int, int)> b)
        {
            if (a.Count != b.Count) return false;
            int minC = b.Min(p => p.Item1);
            int minR = b.Min(p => p.Item2);
            var bNorm = b
                .Select(p => (p.Item1 - minC, p.Item2 - minR))
                .OrderBy(p => p.Item2)
                .ThenBy(p => p.Item1)
                .ToList();
            return a.SequenceEqual(bNorm);
        }

        private static List<(int, int)> Rotate(List<(int, int)> pts) =>
            pts.Select(p => (p.Item2, -p.Item1)).ToList();

        private static readonly List<(string name, List<(int, int)> cells)> KnownPatterns =
            new List<(string, List<(int, int)>)>
        {
            ("Block",   new List<(int,int)> { (0,0),(1,0),(0,1),(1,1) }),
            ("Beehive", new List<(int,int)> { (1,0),(2,0),(0,1),(3,1),(1,2),(2,2) }),
            ("Loaf",    new List<(int,int)> { (1,0),(2,0),(0,1),(3,1),(1,2),(3,2),(2,3) }),
            ("Boat",    new List<(int,int)> { (0,0),(1,0),(0,1),(2,1),(1,2) }),
            ("Tub",     new List<(int,int)> { (1,0),(0,1),(2,1),(1,2) }),
        };
    }

    public static class Researcher
    {
        public static int GenerationsToStable(
            int width, int height, int cellSize, double density,
            int windowSize = 10, int maxGenerations = 2000)
        {
            var board = new Board(width, height, cellSize, density);
            var history = new Queue<int>();

            for (int gen = 0; gen < maxGenerations; gen++)
            {
                int alive = board.CountAlive();
                history.Enqueue(alive);
                if (history.Count > windowSize)
                    history.Dequeue();

                if (history.Count == windowSize && history.All(v => v == history.Peek()))
                    return gen;

                board.Advance();
            }
            return maxGenerations;
        }

        public static Dictionary<double, double> RunExperiment(
            double[] densities,
            int trials         = 10,
            int width          = 50,
            int height         = 20,
            int cellSize       = 1,
            int windowSize     = 10,
            int maxGenerations = 2000)
        {
            var result = new Dictionary<double, double>();
            foreach (double d in densities)
            {
                double sum = 0;
                for (int i = 0; i < trials; i++)
                    sum += GenerationsToStable(width, height, cellSize, d, windowSize, maxGenerations);
                result[d] = sum / trials;
            }
            return result;
        }
    }

    class Program
    {
        static Board board;
        static Settings settings;

        static readonly string SettingsPath = Path.Combine("Data", "settings.json");
        static readonly string SavePath     = Path.Combine("Data", "state.txt");
        static readonly string DataPath     = Path.Combine("Data", "data.txt");

        static void EnsureDataDir() =>
            Directory.CreateDirectory("Data");

        static void Reset()
        {
            board = new Board(
                width:       settings.Width,
                height:      settings.Height,
                cellSize:    settings.CellSize,
                liveDensity: settings.Density);
        }

        static void Render()
        {
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Columns; col++)
                    Console.Write(board.Cells[col, row].IsAlive ? '*' : ' ');
                Console.WriteLine();
            }
        }

        static void RenderStatus(int generation)
        {
            int alive  = board.CountAlive();
            var combos = board.GetCombinations();
            Console.WriteLine($"Gen: {generation}  Alive: {alive}  Groups: {combos.Count}");
        }

        static void RunSimulation()
        {
            int gen = 0;
            while (true)
            {
                Console.Clear();
                Render();
                RenderStatus(gen);
                Console.WriteLine("[S] Save  [Q] Quit");

                board.Advance();
                gen++;

                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.S)
                    {
                        EnsureDataDir();
                        board.SaveState(SavePath);
                        Console.WriteLine($"Saved to {SavePath}");
                        Thread.Sleep(600);
                    }
                    else if (key == ConsoleKey.Q)
                        break;
                }

                Thread.Sleep(settings.DelayMs);
            }
        }

        static void RunResearch()
        {
            Console.WriteLine("Исследование стабилизации...");
            double[] densities = { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9 };
            var results = Researcher.RunExperiment(
                densities, trials: 10,
                width: settings.Width, height: settings.Height, cellSize: settings.CellSize);

            EnsureDataDir();
            var sb = new StringBuilder();
            sb.AppendLine("Density\tAvgGenerations");
            foreach (var kv in results)
            {
                sb.AppendLine($"{kv.Key:F1}\t{kv.Value:F2}");
                Console.WriteLine($"  Density={kv.Key:F1}  AvgGen={kv.Value:F1}");
            }
            File.WriteAllText(DataPath, sb.ToString());
            Console.WriteLine($"\nДанные сохранены в {DataPath}");
        }

        static void AnalyzeCurrentBoard()
        {
            int alive  = board.CountAlive();
            var combos = board.GetCombinations();
            Console.WriteLine($"Живых клеток: {alive}");
            Console.WriteLine($"Комбинаций (связных групп): {combos.Count}");

            var counts = new Dictionary<string, int>();
            int unknown = 0;
            foreach (var combo in combos)
            {
                string name = Board.ClassifyCombination(combo);
                if (name != null)
                    counts[name] = counts.GetValueOrDefault(name) + 1;
                else
                    unknown++;
            }

            Console.WriteLine("\nРаспознанные фигуры:");
            foreach (var kv in counts)
                Console.WriteLine($"  {kv.Key}: {kv.Value}");
            Console.WriteLine($"  Нераспознанные: {unknown}");
        }

        static void Main(string[] args)
        {
            EnsureDataDir();

            if (!File.Exists(SettingsPath))
            {
                settings = new Settings();
                settings.Save(SettingsPath);
                Console.WriteLine($"Создан файл настроек: {SettingsPath}");
            }
            else
            {
                settings = Settings.Load(SettingsPath);
            }

            CreatePresetFiles();

            Console.WriteLine("=== Game of Life ===");
            Console.WriteLine("1 - Новая игра");
            Console.WriteLine("2 - Загрузить состояние");
            Console.WriteLine("3 - Загрузить глайдер (glider.txt)");
            Console.WriteLine("4 - Загрузить блинкер (blinker.txt)");
            Console.WriteLine("5 - Загрузить блок (block.txt)");
            Console.WriteLine("6 - Анализ поля");
            Console.WriteLine("7 - Исследование стабилизации");
            Console.WriteLine("Q - Выход");
            Console.Write("> ");

            var choice = Console.ReadLine()?.Trim().ToUpper();
            switch (choice)
            {
                case "1":
                    Reset();
                    RunSimulation();
                    break;
                case "2":
                    if (File.Exists(SavePath))
                    {
                        board = Board.LoadState(SavePath);
                        Console.WriteLine($"Загружено из {SavePath}");
                        Thread.Sleep(400);
                        RunSimulation();
                    }
                    else Console.WriteLine("Файл сохранения не найден.");
                    break;
                case "3": LoadAndRunPreset(Path.Combine("Data", "glider.txt")); break;
                case "4": LoadAndRunPreset(Path.Combine("Data", "blinker.txt")); break;
                case "5": LoadAndRunPreset(Path.Combine("Data", "block.txt")); break;
                case "6":
                    Reset();
                    AnalyzeCurrentBoard();
                    Console.ReadLine();
                    break;
                case "7":
                    RunResearch();
                    Console.ReadLine();
                    break;
                default:
                    Console.WriteLine("До свидания!");
                    break;
            }
        }

        static void LoadAndRunPreset(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {path} не найден.");
                return;
            }
            board = Board.LoadState(path);
            Console.WriteLine($"Загружена фигура из {path}");
            Thread.Sleep(400);
            RunSimulation();
        }

        static void CreatePresetFiles()
        {
            CreatePreset("glider.txt",  20, 20, new (int,int)[] { (1,0),(2,1),(0,2),(1,2),(2,2) });
            CreatePreset("blinker.txt", 20, 20, new (int,int)[] { (9,10),(10,10),(11,10) });
            CreatePreset("block.txt",   20, 20, new (int,int)[] { (9,9),(10,9),(9,10),(10,10) });
        }

        static void CreatePreset(string filename, int cols, int rows, (int c, int r)[] alive)
        {
            string path = Path.Combine("Data", filename);
            if (File.Exists(path)) return;

            var grid = new char[rows, cols];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    grid[r, c] = '0';

            foreach (var (c, r) in alive)
                if (r < rows && c < cols)
                    grid[r, c] = '1';

            var sb = new StringBuilder();
            sb.AppendLine($"{cols} {rows} 1");
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                    sb.Append(grid[r, c]);
                sb.AppendLine();
            }
            File.WriteAllText(path, sb.ToString());
        }
    }
}
