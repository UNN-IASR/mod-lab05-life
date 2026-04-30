using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace Life
{
    public class Cell
    {
        public bool IsAlive;
        public readonly List<Cell> Neighbors = [];
        private bool _isAliveNext;

        public void DetermineNextLiveState()
        {
            int liveNeighbors = Neighbors.Where(x => x.IsAlive).Count();
            if (IsAlive)
            {
                _isAliveNext = liveNeighbors == 2 || liveNeighbors == 3;
            }
            else
            {
                _isAliveNext = liveNeighbors == 3;
            }
        }

        public void Advance()
        {
            IsAlive = _isAliveNext;
        }
    }

    public class Board
    {
        private const string DEFAULT_SAVE_FILE_NAME = "State.txt";
        private readonly Random _random = new();
        public readonly Cell[,] Cells;
        public readonly int CellSize;

        public int Columns => Cells.GetLength(0);
        public int Rows => Cells.GetLength(1);
        public int Width => Columns * CellSize;
        public int Height => Rows * CellSize;

        public Board(int columns, int rows, int cellSize, double liveDensity = 0.1)
        {
            CellSize = cellSize;
            Cells = new Cell[columns, rows];

            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    Cells[x, y] = new Cell();
                }
            }

            ConnectNeighbors();
            Randomize(liveDensity);
        }

        public Board(Cell[,] cells, int cellSize)
        {
            Cells = new Cell[cells.GetLength(0), cells.GetLength(1)];
            Array.Copy(cells, Cells, cells.Length);

            CellSize = cellSize;

            ConnectNeighbors();
        }

        public void Randomize(double liveDensity)
        {
            foreach (Cell cell in Cells)
            {
                cell.IsAlive = _random.NextDouble() < liveDensity;
            }
        }

        public void Advance()
        {
            foreach (Cell cell in Cells)
            {
                cell.DetermineNextLiveState();
            }

            foreach (Cell cell in Cells)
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

                    Cells[x, y].Neighbors.Add(Cells[xL, yT]);
                    Cells[x, y].Neighbors.Add(Cells[x, yT]);
                    Cells[x, y].Neighbors.Add(Cells[xR, yT]);
                    Cells[x, y].Neighbors.Add(Cells[xL, y]);
                    Cells[x, y].Neighbors.Add(Cells[xR, y]);
                    Cells[x, y].Neighbors.Add(Cells[xL, yB]);
                    Cells[x, y].Neighbors.Add(Cells[x, yB]);
                    Cells[x, y].Neighbors.Add(Cells[xR, yB]);
                }
            }
        }

        public void Save(string filename = DEFAULT_SAVE_FILE_NAME)
        {
            using var writer = new StreamWriter(filename);

            writer.WriteLine($"{Columns};{Rows};{CellSize}");

            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    writer.Write(Cells[column, row].IsAlive ? '1' : '0');
                }

                writer.WriteLine();
            }
        }

        public static Board Load(string filename = DEFAULT_SAVE_FILE_NAME)
        {
            if (!File.Exists(filename))
            {
                return new Board(new Cell[0, 0], 1);
            }

            string[] lines = File.ReadAllLines(filename);
            string[] dimentions = lines[0].Split(';');

            int columns = int.Parse(dimentions[0]);
            int rows = int.Parse(dimentions[1]);
            int cellSize = int.Parse(dimentions[2]);

            var cells = new Cell[columns, rows];

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    cells[column, row] = new Cell()
                    {
                        IsAlive = lines[row + 1][column] == '1'
                    };
                }
            }

            return new Board(cells, cellSize);
        }

        private List<(int x, int y)> GetStructure(int initialX, int initialY, bool[,] visited)
        {
            var structure = new List<(int x, int y)>();
            var queue = new Queue<(int x, int y)>();

            visited[initialX, initialY] = true;
            queue.Enqueue((initialX, initialY));

            while (queue.Count > 0)
            {
                var (x, y) = queue.Dequeue();
                structure.Add((x, y));

                for (int deltaX = -1; deltaX <= 1; deltaX++)
                {
                    for (int deltaY = -1; deltaY <= 1; deltaY++)
                    {
                        if (deltaX == 0 && deltaY == 0)
                        {
                            continue;
                        }

                        int neighborX = (x + deltaX + Columns) % Columns;
                        int neighborY = (y + deltaY + Rows) % Rows;

                        if (Cells[neighborX, neighborY].IsAlive && !visited[neighborX, neighborY])
                        {
                            visited[neighborX, neighborY] = true;
                            queue.Enqueue((neighborX, neighborY));
                        }
                    }
                }
            }

            return structure;
        }

        public List<List<(int x, int y)>> GetAllStructures()
        {
            bool[,] visited = new bool[Columns, Rows];
            var structures = new List<List<(int x, int y)>>();

            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (Cells[x, y].IsAlive && !visited[x, y])
                    {
                        structures.Add(GetStructure(x, y, visited));
                    }
                }
            }

            return structures;
        }

        public int CountAliveCells()
        {
            int aliveCellsCount = 0;

            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (Cells[x, y].IsAlive)
                    {
                        aliveCellsCount++;
                    }
                }
            }

            return aliveCellsCount;
        }
    }

    public class StructureClassifier
    {
        public enum StructureNames
        {
            Blinker,
            Block,
            Boat,
            Glider,
            Hive,
            Loaf
        }

        public static readonly Dictionary<StructureNames, HashSet<(int x, int y)>> Patterns = new()
        {
            [StructureNames.Blinker] = [(0, 0), (1, 0), (2, 0)],
            [StructureNames.Block] = [(0, 0), (1, 0), (0, 1), (1, 1)],
            [StructureNames.Boat] = [(0, 0), (1, 0), (0, 1), (2, 1), (1, 2)],
            [StructureNames.Glider] = [(1, 0), (2, 1), (0, 2), (1, 2), (2, 2)],
            [StructureNames.Hive] = [(1, 0), (2, 0), (0, 1), (3, 1), (1, 2), (2, 2)],
            [StructureNames.Loaf] = [(1, 0), (2, 0), (0, 1), (3, 1), (1, 2), (3, 2), (2, 3)]
        };

        public static string GetStructureName(StructureNames name)
        {
            return name switch
            {
                StructureNames.Blinker => "Blinker",
                StructureNames.Block => "Block",
                StructureNames.Boat => "Boat",
                StructureNames.Glider => "Glider",
                StructureNames.Hive => "Hive",
                StructureNames.Loaf => "Loaf",
                _ => string.Empty,
            };
        }

        public static string Classify(List<(int x, int y)> structure)
        {
            HashSet<(int x, int y)> structureNormalized = Normalize(structure);

            foreach (var (name, pattern) in Patterns)
            {
                if (pattern.SetEquals(structureNormalized))
                {
                    return GetStructureName(name);
                }
            }

            return "Unknown";
        }

        static HashSet<(int x, int y)> Normalize(List<(int x, int y)> structure)
        {
            int minX = structure.Min(c => c.x);
            int minY = structure.Min(c => c.y);

            var norm = new HashSet<(int, int)>();

            foreach (var (x, y) in structure)
            {
                _ = norm.Add((x - minX, y - minY));
            }

            return norm;
        }
    }

    public class StabilityAnilizer(int consecutiveIdenticalGenerations, int maxGenerations)
    {
        private readonly int _consecutiveIdenticalGenerations = consecutiveIdenticalGenerations;
        private readonly int _maxGenerations = maxGenerations;

        private int SimulateUntilStable(Settings settings)
        {
            var board = new Board(settings.Columns, settings.Rows, settings.CellSize, settings.Density);
            int aliveCellsPrevious = board.CountAliveCells();

            int stableGenerationCount = 0;

            for (int generation = 0; generation < _maxGenerations; generation++)
            {
                board.Advance();

                int aliveCells = board.CountAliveCells();

                if (aliveCells == aliveCellsPrevious)
                {
                    stableGenerationCount++;

                    if (stableGenerationCount >= _consecutiveIdenticalGenerations)
                    {
                        return generation - _consecutiveIdenticalGenerations + 1;
                    }
                }
                else
                {
                    stableGenerationCount = 0;
                    aliveCellsPrevious = aliveCells;
                }
            }

            return -1;
        }

        public double RunTest(Settings settings, int runs)
        {
            List<int> generations = [];

            for (int i = 0; i < runs; i++)
            {
                int generation = SimulateUntilStable(settings);

                if (generation > 0)
                {
                    generations.Add(generation);
                }
            }

            return generations.Count > 0 ? generations.Average() : 0;
        }
    }

    public class Program
    {
        private const string DATA_DIRECTORY = "../Data";
        private const string DATA_PATH = DATA_DIRECTORY + "/data.txt";
        private const string PLOT_PATH = DATA_DIRECTORY + "/plot.png";

        private static Board _board;
        private static Settings _settings;

        private static void Reset()
        {
            _board = new Board(_settings.Columns, _settings.Rows, _settings.CellSize, _settings.Density);
        }

        private static void Render()
        {
            var screen = new StringBuilder();

            for (int row = 0; row < _board.Rows; row++)
            {
                for (int col = 0; col < _board.Columns; col++)   
                {
                    _ = screen.Append(_board.Cells[col, row].IsAlive ? '*' : ' ');
                }

                _ = screen.AppendLine();
            }

            Console.Write(screen);
        }

        private static void AdvanceSimulation()
        {
            Console.Clear();
            Render();
            _board.Advance();
            Thread.Sleep(_settings.Delay);
        }

        private static void ConsoleSave()
        {
            string filename = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(filename))
            {
                _board.Save();
                return;
            }

            _board.Save(filename);
        }

        private static void ConsoleLoad()
        {
            string filename = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(filename))
            {
                _board = Board.Load();
                return;
            }

            _board = Board.Load(filename);
        }

        private static void AnalizeBoard()
        {
            List<List<(int x, int y)>> structures = _board.GetAllStructures();

            Console.Clear();

            Console.WriteLine($"Alive cells count: {_board.CountAliveCells()}");
            Console.WriteLine($"Structures count: {structures.Count}");

            foreach (var structure in structures)
            {
                string name = StructureClassifier.Classify(structure);
                Console.WriteLine($"{name}");
            }

            _ = Console.ReadKey();
        }

        private static void RunStabilityTests()
        {
            var anilizer = new StabilityAnilizer(5, 500);

            var testResults = new Dictionary<double, double>();

            for (double density = 0.05; density < 0.8; density += 0.05)
            {
                var currentSetting = new Settings(60, 60, 1, 0, density);
                testResults.Add(density, anilizer.RunTest(currentSetting, 20));
            }

            _ = Directory.CreateDirectory(DATA_DIRECTORY);

            try
            {
                using var writer = new StreamWriter(DATA_PATH);

                writer.WriteLine("Density\tAverage generations");

                foreach (var result in testResults.OrderBy(kv => kv.Key))
                {
                    writer.WriteLine($"{Math.Round(result.Key, 2)}\t{Math.Round(result.Value, 2)}");
                }

                Console.WriteLine($"Saved test results to {DATA_PATH}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to save data: {ex.Message}");
            }

            try
            {
                double[] xAxis = [.. testResults.Keys.OrderBy(k => k)];
                double[] yAxis = [.. xAxis.Select(k => testResults[k])];

                var plot = new ScottPlot.Plot();
                _ = plot.Add.Scatter(xAxis, yAxis);

                plot.Axes.Bottom.Label.Text = "Density";
                plot.Axes.Left.Label.Text = "Average generations until stabilization";

                _ = plot.SavePng(PLOT_PATH, 800, 600);

                Console.WriteLine($"Saved plot to {PLOT_PATH}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to save plot image: {ex.Message}");
            }
        }

        private static void Menu()
        {
            bool paused = false;
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    switch (Console.ReadKey(true).Key)
                    {
                        case ConsoleKey.RightArrow:
                            AdvanceSimulation();
                            break;
                        case ConsoleKey.Spacebar:
                            paused = !paused;
                            break;
                        case ConsoleKey.S:
                            ConsoleSave();
                            break;
                        case ConsoleKey.L:
                            ConsoleLoad();
                            break;
                        case ConsoleKey.R:
                            Reset();
                            break;
                        case ConsoleKey.F1:
                            AnalizeBoard();
                            break;
                        case ConsoleKey.F2:
                            RunStabilityTests();
                            break;
                    }
                }

                if (!paused)
                {
                    AdvanceSimulation();
                }
            }
        }

        private static void Main()
        {
            _settings = Settings.Load();
            _settings.Save();

            Reset();
            Menu();
        }
    }

    public class Settings
    {
        public const string DEFAULT_NAME = "Settings.json";
        public static JsonSerializerOptions DefaultOptions { get; set; } = new()
        {
            WriteIndented = true
        };

        public int Columns { get; }
        public int Rows { get; }

        public int CellSize { get; set; }

        public int Delay { get; set; }
        public double Density { get; set; }

        public Settings()
        {
            Columns = 100;
            Rows = 60;
            CellSize  = 1;
            Delay = 200;
            Density = 0.1;
        }

        public Settings(int columns, int rows, int cellSize, int delay, double density)
        {
            Columns = columns;
            Rows = rows;
            CellSize = cellSize;
            Delay = delay;
            Density = density;
        }

        public static Settings Load(string filename = DEFAULT_NAME)
        {
            if (File.Exists(filename))
            {
                string settingsDeserialized = File.ReadAllText(filename);
                return JsonSerializer.Deserialize<Settings>(settingsDeserialized);
            }

            return new Settings();
        }

        public void Save(string filename = DEFAULT_NAME)
        {
            string settingsSerialized = JsonSerializer.Serialize(this, DefaultOptions);
            File.WriteAllText(filename, settingsSerialized);
        }
    }
}