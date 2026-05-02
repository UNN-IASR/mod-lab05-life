using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using System.Threading;
using ScottPlot;

namespace cli_life
{
    public class Config
    {
        public int Width { get; set; } = 50;
        public int Height { get; set; } = 20;
        public int CellSize { get; set; } = 1;
        public double DefaultDensity { get; set; } = 0.5;
        public int MaxGenerations { get; set; } = 500;
        public int StabilityWindow { get; set; } = 10;
        public string SavePath { get; set; } = "Data/save.txt";
        public string DataDir { get; set; } = "Data";
        public string PresetsDir { get; set; } = "Data/Presets";
    }

    public class Cell
    {
        public int X, Y;
        public bool IsAlive;
        private bool IsAliveNext;
        public readonly List<Cell> neighbors = new List<Cell>();

        public void DetermineNextLiveState()
        {
            int liveNeighbors = neighbors.Count(n => n.IsAlive);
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
        public int Generation { get; private set; } = 0;

        public int Columns => Cells.GetLength(0);
        public int Rows => Cells.GetLength(1);
        public int Width => Columns * CellSize;
        public int Height => Rows * CellSize;
        public int LiveCount => Cells.Cast<Cell>().Count(c => c.IsAlive);

        public Board(int width, int height, int cellSize, double liveDensity = 0.5)
        {
            CellSize = cellSize;
            Cells = new Cell[width / cellSize, height / cellSize];
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    Cells[x, y] = new Cell { X = x, Y = y };

            ConnectNeighbors();
            Randomize(liveDensity);
        }

        private readonly Random rand = new Random();

        public void Randomize(double liveDensity)
        {
            foreach (var cell in Cells)
                cell.IsAlive = rand.NextDouble() < liveDensity;
            Generation = 0;
        }

        public void Advance()
        {
            foreach (var cell in Cells) cell.DetermineNextLiveState();
            foreach (var cell in Cells) cell.Advance();
            Generation++;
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

                    var c = Cells[x, y];
                    c.neighbors.Add(Cells[xL, yT]); c.neighbors.Add(Cells[x, yT]); c.neighbors.Add(Cells[xR, yT]);
                    c.neighbors.Add(Cells[xL, y]); c.neighbors.Add(Cells[xR, y]);
                    c.neighbors.Add(Cells[xL, yB]); c.neighbors.Add(Cells[x, yB]); c.neighbors.Add(Cells[xR, yB]);
                }
            }
        }

        // Задача 1: Сохранение состояния
        public void Save(string path)
        {
            using var sw = new StreamWriter(path);
            for (int y = 0; y < Rows; y++)
            {
                for (int x = 0; x < Columns; x++)
                    sw.Write(Cells[x, y].IsAlive ? '#' : '.');
                sw.WriteLine();
            }
        }

        // Задача 1: Загрузка состояния
        public void Load(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Файл не найден", path);
            using var sr = new StreamReader(path);
            int y = 0;
            string line;
            while ((line = sr.ReadLine()) != null && y < Rows)
            {
                for (int x = 0; x < Columns && x < line.Length; x++)
                    Cells[x, y].IsAlive = line[x] == '#';
                y++;
            }
            Generation = 0;
        }

        // Задача 1: Загрузка пресета (в центр поля)
        public void LoadPreset(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Пресет не найден", path);
            foreach (var c in Cells) c.IsAlive = false;

            var presetLines = File.ReadAllLines(path).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
            int pH = presetLines.Count;
            int pW = presetLines.Max(l => l.Length);
            int offX = Math.Max(0, (Columns - pW) / 2);
            int offY = Math.Max(0, (Rows - pH) / 2);

            for (int y = 0; y < pH && y + offY < Rows; y++)
                for (int x = 0; x < presetLines[y].Length && x + offX < Columns; x++)
                    Cells[x + offX, y + offY].IsAlive = presetLines[y][x] == '#';
            Generation = 0;
        }

        // Задача 2: Поиск компонент связности (8-окрестность)
        public List<List<(int x, int y)>> FindComponents()
        {
            var visited = new bool[Columns, Rows];
            var components = new List<List<(int x, int y)>>(); // Явно именуем поля
            var stack = new Stack<Cell>();

            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    if (Cells[x, y].IsAlive && !visited[x, y])
                    {
                        var comp = new List<(int x, int y)>(); // Явно именуем поля
                        var start = Cells[x, y];
                        stack.Push(start);
                        visited[x, y] = true;

                        while (stack.Count > 0)
                        {
                            var cur = stack.Pop();
                            comp.Add((cur.X, cur.Y));
                            foreach (var n in cur.neighbors)
                                if (n.IsAlive && !visited[n.X, n.Y])
                                {
                                    visited[n.X, n.Y] = true;
                                    stack.Push(n);
                                }
                        }
                        components.Add(comp);
                    }
            return components;
        }

        // Задача 2: Образцы для классификации (отсортированы по Y, затем X)
        public static readonly Dictionary<string, List<(int x, int y)>> Patterns = new()
        {
            ["Block"] = new() { (0, 0), (1, 0), (0, 1), (1, 1) },
            ["Blinker"] = new() { (0, 0), (1, 0), (2, 0) },
            ["Beehive"] = new() { (1, 0), (2, 0), (0, 1), (3, 1), (1, 2), (2, 2) },
            ["Boat"] = new() { (0, 0), (1, 0), (0, 1), (2, 1), (1, 2) },
            ["Glider"] = new() { (1, 0), (2, 1), (0, 2), (1, 2), (2, 2) }
        };

        public string ClassifyComponent(List<(int x, int y)> comp)
        {
            int minX = comp.Min(c => c.x);
            int minY = comp.Min(c => c.y);

            // Используем Item1/Item2 для гарантированной совместимости компилятора
            var normalized = comp.Select(c => (c.x - minX, c.y - minY))
                                 .OrderBy(t => t.Item2)
                                 .ThenBy(t => t.Item1)
                                 .ToList();

            foreach (var pat in Patterns)
            {
                if (pat.Value.Count == normalized.Count &&
                    pat.Value.SequenceEqual(normalized))
                    return pat.Key;
            }
            return "Unknown";
        }
    }

    class Program
    {
        static Board board;
        static void Reset(Config cfg) => board = new Board(cfg.Width, cfg.Height, cfg.CellSize, cfg.DefaultDensity);

        static void Render()
        {
            Console.Clear();
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Columns; col++)
                    Console.Write(board.Cells[col, row].IsAlive ? '*' : ' ');
                Console.WriteLine();
            }
            Console.WriteLine($"Поколение: {board.Generation} | Живых: {board.LiveCount}");
        }

        static void Main(string[] args)
        {
            // 1. Загрузка/создание конфига
            string configPath = "config.json";
            Config cfg = File.Exists(configPath)
                ? JsonSerializer.Deserialize<Config>(File.ReadAllText(configPath))!
                : new Config();
            File.WriteAllText(configPath, JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true }));

            Directory.CreateDirectory(cfg.DataDir);
            Directory.CreateDirectory(cfg.PresetsDir);

            // Создание демо-пресетов
            string blockPath = Path.Combine(cfg.PresetsDir, "block.txt");
            if (!File.Exists(blockPath)) File.WriteAllLines(blockPath, new[] { "##", "##" });

            // === Задача 1: Демонстрация ===
            Console.WriteLine("=== Задача 1: Файлы и пресеты ===");
            board = new Board(cfg.Width, cfg.Height, cfg.CellSize);
            board.LoadPreset(blockPath);
            Console.WriteLine($"Загружен 'block'. Живых: {board.LiveCount}");
            Render(); Thread.Sleep(500);

            board.Save(cfg.SavePath);
            Console.WriteLine($"Сохранено в {cfg.SavePath}");
            board.Load(cfg.SavePath);
            for (int i = 0; i < 3; i++) board.Advance();
            Console.WriteLine("После загрузки и 3 шагов:");
            Render(); Thread.Sleep(1000);

            // === Задача 2: Анализ компонент ===
            Console.WriteLine("\n=== Задача 2: Анализ и классификация ===");
            var components = board.FindComponents();
            Console.WriteLine($"Найдено компонент: {components.Count}");
            foreach (var comp in components)
                Console.WriteLine($"- Размер: {comp.Count}, Тип: {board.ClassifyComponent(comp)}");
            Thread.Sleep(1000);

            // === Задача 2: Исследование стабильности ===
            Console.WriteLine("\n=== Задача 2: Расчёт стабильности и график ===");
            RunStabilityAnalysis(cfg);
            Console.WriteLine("Готово. График: Data/plot.png | Данные: Data/data.txt");
            Console.WriteLine("Нажмите Enter для запуска непрерывной симуляции...");
            Console.ReadLine();

            // Запуск основной симуляции
            Reset(cfg);
            while (true)
            {
                Render();
                board.Advance();
                Thread.Sleep(200);
            }
        }

        static void RunStabilityAnalysis(Config cfg)
        {
            var data = new List<(double density, int avgGen)>();
            string dataPath = Path.Combine(cfg.DataDir, "data.txt");
            using var sw = new StreamWriter(dataPath);
            sw.WriteLine("Density,AvgGenerationsToStable");

            double[] densities = { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9 };
            int trials = 12;

            foreach (var d in densities)
            {
                int totalGens = 0, stableCount = 0;
                for (int t = 0; t < trials; t++)
                {
                    var b = new Board(cfg.Width, cfg.Height, cfg.CellSize);
                    b.Randomize(d);
                    var history = new Queue<int>();
                    int gens = 0;

                    while (gens < cfg.MaxGenerations)
                    {
                        history.Enqueue(b.LiveCount);
                        if (history.Count > cfg.StabilityWindow) history.Dequeue();
                        if (history.Count >= cfg.StabilityWindow && history.Distinct().Count() == 1) break;
                        b.Advance(); gens++;
                    }

                    if (history.Count >= cfg.StabilityWindow && history.Distinct().Count() == 1)
                    { totalGens += gens; stableCount++; }
                }

                int avg = stableCount > 0 ? totalGens / stableCount : cfg.MaxGenerations;
                data.Add((d, avg));
                sw.WriteLine($"{d},{avg}");
                Console.WriteLine($"Плотность {d:F1}: ~{avg} поколений ({stableCount}/{trials} успешных)");
            }

            // Построение графика (ScottPlot v5)
            var xs = data.Select(x => x.density).ToArray();
            var ys = data.Select(x => x.avgGen).ToArray();
            var plt = new ScottPlot.Plot();
            plt.Add.Scatter(xs, ys);
            plt.XLabel("Плотность заполнения поля");
            plt.YLabel("Среднее число поколений");
            plt.Title("Переход в стабильную фазу КЛА 'Жизнь'");
            plt.SavePng(Path.Combine(cfg.DataDir, "plot.png"), 1024, 768);
        }
    }
}