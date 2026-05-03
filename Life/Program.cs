using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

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
        private readonly Random rand = new Random();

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

        public Board(int columns, int rows)
        {
            CellSize = 1;
            Cells = new Cell[columns, rows];
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    Cells[x, y] = new Cell();

            ConnectNeighbors();
        }

        public void Randomize(double liveDensity)
        {
            foreach (var cell in Cells)
            {
                cell.IsAlive = rand.NextDouble() < liveDensity;
            }
        }

        public void Advance()
        {
            foreach (var cell in Cells)
            {
                cell.DetermineNextLiveState();
            }
            foreach (var cell in Cells)
            {
                cell.Advance();
            }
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

        public int GetAliveCount()
        {
            int count = 0;
            foreach (var cell in Cells)
                if (cell.IsAlive) count++;
            return count;
        }

        public void SaveToFile(string filename)
        {
            var state = new BoardState
            {
                Columns = Columns,
                Rows = Rows,
                CellSize = CellSize,
                Cells = new bool[Columns, Rows]
            };

            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    state.Cells[x, y] = Cells[x, y].IsAlive;

            string json = JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filename, json);
        }

        public void LoadFromFile(string filename)
        {
            string json = File.ReadAllText(filename);
            var state = JsonSerializer.Deserialize<BoardState>(json);

            if (state.Columns != Columns || state.Rows != Rows)
                throw new InvalidOperationException("Board dimensions don't match");

            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    Cells[x, y].IsAlive = state.Cells[x, y];
        }

        public void LoadPattern(string[] pattern, int offsetX, int offsetY)
        {
            for (int y = 0; y < pattern.Length; y++)
            {
                for (int x = 0; x < pattern[y].Length; x++)
                {
                    if (offsetX + x < Columns && offsetY + y < Rows)
                    {
                        Cells[offsetX + x, offsetY + y].IsAlive = pattern[y][x] == '*';
                    }
                }
            }
        }

        public List<List<Cell>> FindClusters()
        {
            var visited = new bool[Columns, Rows];
            var clusters = new List<List<Cell>>();

            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (Cells[x, y].IsAlive && !visited[x, y])
                    {
                        var cluster = new List<Cell>();
                        var queue = new Queue<(int, int)>();
                        queue.Enqueue((x, y));
                        visited[x, y] = true;

                        while (queue.Count > 0)
                        {
                            var (cx, cy) = queue.Dequeue();
                            cluster.Add(Cells[cx, cy]);

                            for (int dx = -1; dx <= 1; dx++)
                            {
                                for (int dy = -1; dy <= 1; dy++)
                                {
                                    int nx = cx + dx;
                                    int ny = cy + dy;
                                    if (nx >= 0 && nx < Columns && ny >= 0 && ny < Rows)
                                    {
                                        if (Cells[nx, ny].IsAlive && !visited[nx, ny])
                                        {
                                            visited[nx, ny] = true;
                                            queue.Enqueue((nx, ny));
                                        }
                                    }
                                }
                            }
                        }
                        clusters.Add(cluster);
                    }
                }
            }
            return clusters;
        }

        public string ClassifyCluster(List<Cell> cluster)
        {
            if (cluster.Count == 0) return "Empty";

            var pattern = GetClusterPattern(cluster);

            // Stable figures
            if (cluster.Count == 3 && IsPattern(pattern, new[] { "**", "* " })) return "Block";
            if (cluster.Count == 4 && IsPattern(pattern, new[] { "**", "**" })) return "Block";
            if (cluster.Count == 4 && IsPattern(pattern, new[] { " **", "** " })) return "Tub";
            if (cluster.Count == 6 && IsPattern(pattern, new[] { "***", "* *", "***" })) return "Beehive";

            // Periodic figures
            if (cluster.Count == 4 && IsPattern(pattern, new[] { " * ", "* *", " * " })) return "Blinker (periodic)";
            if (cluster.Count == 12 && IsPattern(pattern, new[] { "  **", " ** ", " ** ", "  **" })) return "Glider (moving)";

            return $"Unknown ({cluster.Count} cells)";
        }

        private string GetClusterPattern(List<Cell> cluster)
        {
            int minX = Columns, minY = Rows, maxX = 0, maxY = 0;
            foreach (var cell in cluster)
            {
                for (int x = 0; x < Columns; x++)
                    for (int y = 0; y < Rows; y++)
                        if (Cells[x, y] == cell)
                        {
                            minX = Math.Min(minX, x);
                            minY = Math.Min(minY, y);
                            maxX = Math.Max(maxX, x);
                            maxY = Math.Max(maxY, y);
                        }
            }

            int width = maxX - minX + 1;
            int height = maxY - minY + 1;
            var pattern = new char[height][];
            for (int i = 0; i < height; i++)
                pattern[i] = new string('.', width).ToCharArray();

            foreach (var cell in cluster)
            {
                for (int x = 0; x < Columns; x++)
                    for (int y = 0; y < Rows; y++)
                        if (Cells[x, y] == cell)
                            pattern[y - minY][x - minX] = '*';
            }

            return string.Join("\n", pattern.Select(row => new string(row)));
        }

        private bool IsPattern(string actual, string[] expected)
        {
            return actual.Trim() == string.Join("\n", expected).Trim();
        }
    }

    public class BoardState
    {
        public int Columns { get; set; }
        public int Rows { get; set; }
        public int CellSize { get; set; }
        public bool[,] Cells { get; set; }
    }

    public class Settings
    {
        public int Width { get; set; } = 50;
        public int Height { get; set; } = 20;
        public int CellSize { get; set; } = 1;
        public double LiveDensity { get; set; } = 0.5;
        public int SleepMs { get; set; } = 500;
    }

    class Program
    {
        static Board board;
        static Settings settings;
        static string settingsFile = "settings.json";
        static int generation = 0;
        static List<int> aliveHistory = new List<int>();

        static void LoadSettings()
        {
            if (File.Exists(settingsFile))
            {
                string json = File.ReadAllText(settingsFile);
                settings = JsonSerializer.Deserialize<Settings>(json);
            }
            else
            {
                settings = new Settings();
                SaveSettings();
            }
        }

        static void SaveSettings()
        {
            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(settingsFile, json);
        }

        static void Reset()
        {
            board = new Board(settings.Width, settings.Height, settings.CellSize, settings.LiveDensity);
            generation = 0;
            aliveHistory.Clear();
        }

        static void Render()
        {
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Columns; col++)
                {
                    var cell = board.Cells[col, row];
                    Console.Write(cell.IsAlive ? '*' : ' ');
                }
                Console.Write('\n');
            }
            Console.WriteLine($"\nGeneration: {generation} | Alive cells: {board.GetAliveCount()}");
        }

        static void AnalyzeAndReport()
        {
            Console.WriteLine("\n=== Analysis Report ===");
            var clusters = board.FindClusters();
            Console.WriteLine($"Total clusters: {clusters.Count}");

            var classification = new Dictionary<string, int>();
            foreach (var cluster in clusters)
            {
                string type = board.ClassifyCluster(cluster);
                if (!classification.ContainsKey(type))
                    classification[type] = 0;
                classification[type]++;
            }

            Console.WriteLine("\nClassification:");
            foreach (var kvp in classification)
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
            }

            Console.WriteLine($"\nTotal alive cells: {board.GetAliveCount()}");
        }

        static void SaveState()
        {
            string filename = $"save_gen_{generation}.json";
            board.SaveToFile(filename);
            Console.WriteLine($"State saved to {filename}");
        }

        static void LoadState()
        {
            Console.Write("Enter filename to load: ");
            string filename = Console.ReadLine();
            if (File.Exists(filename))
            {
                board.LoadFromFile(filename);
                Console.WriteLine($"State loaded from {filename}");
            }
            else
            {
                Console.WriteLine("File not found!");
            }
        }

        static void LoadPattern()
        {
            Console.WriteLine("Available patterns:");
            Console.WriteLine("1. Glider\n2. Blinker\n3. Block\n4. Beehive\n5. Gosper Glider Gun");
            Console.Write("Choose pattern: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": // Glider
                    board.LoadPattern(new[] { " * ", "  *", "***" }, 10, 5);
                    break;
                case "2": // Blinker
                    board.LoadPattern(new[] { "***" }, 20, 10);
                    break;
                case "3": // Block
                    board.LoadPattern(new[] { "**", "**" }, 15, 8);
                    break;
                case "4": // Beehive
                    board.LoadPattern(new[] { " ** ", "*  *", " ** " }, 20, 8);
                    break;
                case "5": // Gosper Glider Gun
                    board.LoadPattern(new[] {
                        "........................*",
                        "......................*.*",
                        "............**......**............**",
                        "...........*...*....**............**",
                        "**........*.....*...**",
                        "**........*...*.**....*.*",
                        "..........*.....*.......*",
                        "...........*...*",
                        "............**"
                    }, 10, 5);
                    break;
            }
        }

        static void RunStabilityExperiment()
        {
            Console.WriteLine("\n=== Stability Experiment ===");
            Console.WriteLine("Testing different densities...");

            var results = new List<(double density, int generationsToStable)>();
            int maxGenerations = 1000;
            int stableThreshold = 5;

            for (double density = 0.1; density <= 0.9; density += 0.1)
            {
                settings.LiveDensity = density;
                Reset();

                int lastStableGen = 0;
                int stableCount = 0;
                int prevAlive = board.GetAliveCount();

                for (int gen = 0; gen < maxGenerations; gen++)
                {
                    board.Advance();
                    int currentAlive = board.GetAliveCount();

                    if (currentAlive == prevAlive)
                    {
                        stableCount++;
                        if (stableCount >= stableThreshold)
                        {
                            lastStableGen = gen - stableThreshold + 1;
                            break;
                        }
                    }
                    else
                    {
                        stableCount = 0;
                        prevAlive = currentAlive;
                    }
                }

                results.Add((density, lastStableGen));
                Console.WriteLine($"Density {density:F1}: Stable after {lastStableGen} generations");
            }

            // Save results
            using (var writer = new StreamWriter("../../../../Data/data.txt"))
            {
                writer.WriteLine("Density\tGenerationsToStable");
                foreach (var r in results)
                {
                    writer.WriteLine($"{r.density:F1}\t{r.generationsToStable}");
                }
            }

            Console.WriteLine("\nResults saved to Data");
        }

        static void Main(string[] args)
        {
            LoadSettings();
            Reset();

            Console.WriteLine("=== Conway's Game of Life ===");
            Console.WriteLine("Controls:");
            Console.WriteLine("  ESC - Exit");
            Console.WriteLine("  R - Reset");
            Console.WriteLine("  S - Save state");
            Console.WriteLine("  L - Load state");
            Console.WriteLine("  P - Load pattern");
            Console.WriteLine("  A - Analyze current state");
            Console.WriteLine("  E - Run stability experiment");
            Console.WriteLine("  Space - Pause/Resume");
            Console.WriteLine("\nPress any key to start...");
            Console.ReadKey();

            bool running = true;
            bool paused = false;

            while (running)
            {
                if (!paused)
                {
                    Console.Clear();
                    Render();
                    board.Advance();
                    generation++;
                }

                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    switch (key)
                    {
                        case ConsoleKey.Escape:
                            running = false;
                            break;
                        case ConsoleKey.R:
                            Reset();
                            generation = 0;
                            break;
                        case ConsoleKey.S:
                            SaveState();
                            break;
                        case ConsoleKey.L:
                            LoadState();
                            break;
                        case ConsoleKey.P:
                            LoadPattern();
                            break;
                        case ConsoleKey.A:
                            AnalyzeAndReport();
                            Console.ReadKey();
                            break;
                        case ConsoleKey.E:
                            RunStabilityExperiment();
                            Console.ReadKey();
                            break;
                        case ConsoleKey.Spacebar:
                            paused = !paused;
                            break;
                    }
                }

                Thread.Sleep(settings.SleepMs);
            }
        }
    }
}