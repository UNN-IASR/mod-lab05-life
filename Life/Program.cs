using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Text.Json;
using System.IO;
using ScottPlot;


namespace cli_ife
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

        public Board(int width, int height, int cellSize, bool[,] initialState)
        {
            CellSize = cellSize;
            Cells = new Cell[width / cellSize, height / cellSize];
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    Cells[x, y] = new Cell();
            for (int x = 0; x < Math.Min(Columns, initialState.GetLength(0)); x++)
                for (int y = 0; y < Math.Min(Rows, initialState.GetLength(1)); y++)
                    Cells[x, y].IsAlive = initialState[x, y];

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
        public void SaveToFile(string filename)
        {
            using (var writer =  new StreamWriter(filename, false, Encoding.UTF8))
            {
                for (int row = 0; row < Rows; row++)
                {
                    for (int col =  0; col < Columns; col++)
                    {
                        writer.Write(Cells[col, row].IsAlive ? "1" : "0");
                    }
                    writer.WriteLine();
                }
            }
            Console.WriteLine($"Поколение сохранено в файл: {filename}");
        }
        public static Board LoadFile(string filename, int cellSize = 1)
        {
            if (!File.Exists(filename))
            {
                throw new FileNotFoundException($"Файл {filename} не существует");
            }

            var lines = File.ReadAllLines(filename).Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

            if (lines.Length == 0)
            {
                throw new InvalidDataException("Файл пуст");
            }
            int height = lines.Length;
            int width = lines[0].Length;

            for (int i = 0; i < height; i++)
            {
                if (lines[i].Length != width)
                {
                    throw new InvalidDataException($"Строка {i+1} длиной {lines[i].Length}, а не {width}");
                }
            }
            bool[,] initialState = new bool[width, height];

            for (int row = 0; row < height; row++)
            {
                string line = lines[row].Trim();
                for (int col = 0; col < width && col < line.Length; col++)
                {
                    initialState[col, row] = line[col] == '1';
                }
            }
            var tempBoard = new Board(width, height, cellSize, initialState);
        
            Console.WriteLine($"Загружено состояние из файла {filename} ({width}x{height}, живых клеток: {tempBoard.CountAlive()})");
            return tempBoard;
        }
        public void LoadPattern(string filename, int startX = 0, int startY = 0)
        {
            if (!File.Exists(filename))
            {
                throw new FileNotFoundException($"Файл {filename} не существует");
            }
            var lines = File.ReadAllLines(filename).Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
            if (lines.Length == 0)
            {
                throw new InvalidDataException("Файл пуст");
            }
            int patternHeight = lines.Length;
            int patternWidth = lines[0].Length;
            if (startX +  patternWidth > Columns || startY + patternHeight > Rows)
            {
                throw new InvalidOperationException($"Фигура не помещается в поле с данной позицией");
            }
            for (int row = 0; row < patternHeight; row++)
            {
                for (int col = 0; col <  patternWidth; col++)
                {
                    Cells[startX + col, startY + row].IsAlive = lines[row][col] == '1';
                }
            }
            Console.WriteLine($"Фигура из файла {filename} (размер фигуры {patternWidth} на {patternHeight}) загружена на позицию ({startX}, {startY})");
        }
        public void Clear()
        {
            for (int row = 0;row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    Cells[col, row].IsAlive = false;
                }
            }
        }

        public int CountAlive()
        {
            int count = 0;
            for(int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    if (Cells[col, row].IsAlive) count++;
                }
            }
            return count;
        }
        public List<List<(int x, int y)>> FindCombinations()
        {
            var visited = new bool[Columns, Rows];
            var combinations = new List<List<(int x, int y)>>();
            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (Cells[x,y].IsAlive && !visited[x, y])
                    {
                        var combination = new List<(int x, int y)>();
                        FindConnections(x, y, visited, combination);
                        combinations.Add(combination);
                    }
                }
            }
            return combinations;
        }
        public void FindConnections(int x, int y, bool[,] visited, List<(int x, int y)> combination)
        {
            if (x < 0 || x >= Columns || y < 0 || y >= Rows) return;
            if (visited[x, y] || !Cells[x, y].IsAlive) return;
            visited[x, y] = true;
            combination.Add((x, y));
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx != 0 || dy != 0)
                    {
                        FindConnections(x + dx, y + dy, visited, combination);
                    }
                }
            }
        }
        public string ClassificationFigures(List<(int x, int y)> combination)
        {
            int size = combination.Count;
            int minX = combination.Min(c => c.x);
            int minY = combination.Min(c => c.y);
            var normalized = combination.Select(c => (c.x - minX, c.y - minY))
                                        .OrderBy(c => c.Item2)
                                        .ThenBy(c => c.Item1)
                                        .ToList();
            string pattern = GetPatternString(normalized);

            if (pattern == "0,0;1,0;0,1;1,1")
                return "Блок";

            if (pattern == "1,0;0,1;2,1;1,2")
                return "Ящик";

            if (pattern == "0,0;1,0;2,0" || pattern == "0,0;0,1;0,2")
                return "Мигалка";

            if (pattern == "1,0;2,0;0,1;2,1;0,2;1,2" ||
                pattern == "1,0;0,1;2,1;0,2;2,2;1,3" ||
                pattern == "1,0;2,0;0,1;3,1;1,2;2,2" ||
                pattern == "0,0;1,0;0,1;2,1;1,2;2,2")
                return "Улей";

            if (pattern == "1,0;2,0;0,1;3,1;1,2;3,2;2,3" ||
                pattern == "2,0;1,1;3,1;0,2;3,2;1,3;2,3" ||
                pattern == "1,0;0,1;2,1;0,2;3,2;1,3;2,3" ||
                pattern == "1,0;2,0;0,1;3,1;0,2;2,2;1,3")
                return "Каравай";

            if (pattern == "1,0;2,0;0,1;3,1;0,2;3,2;1,3;2,3")
                return "Пруд";

            return "";
        }
        private string GetPatternString(List<(int x, int y)> normalized)
        {
            return string.Join(";", normalized.Select(c => $"{c.x},{c.y}"));
        }

    }

    public class SimulationSettings
    {
        public int Width { get; set; } = 50;
        public int Height { get; set; } = 20;
        public int CellSize { get; set; } = 1;
        public double LiveDensity { get; set; } = 0.5;

    }



    class Program
    {
        static SimulationSettings settings;
        static int generation = 0;
        static Board board;
        static bool isPaused = false;
        static void LoadSettings()
        {
            string settingsFile = "settings.json";
            if (File.Exists(settingsFile))
            {
                string json = File.ReadAllText(settingsFile);
                settings = JsonSerializer.Deserialize<SimulationSettings>(json);
                Console.WriteLine($"Настройки загружены из settings.json");
            }
            else
            {
                settings = new SimulationSettings();
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true});
                File.WriteAllText("setting.example.json", json);
                Console.WriteLine("Файл settings.json не найден. Используются настройки по умолчанию.");
                Console.WriteLine("Пример настроек сохранен в setting.example.json");
            }
        }
        static private void Reset()
        {
            board = new Board(
                width: settings.Width,
                height: settings.Height,
                cellSize: settings.CellSize,
                liveDensity: settings.LiveDensity);
            generation = 0;
        }
        static void Render()
        {
            Console.Clear();
            Console.WriteLine($"Поколение: {generation}");
            Console.WriteLine($"Число живых клеток: {board.CountAlive()}");
            var comb = board.FindCombinations();
            Console.WriteLine($"Число комбинаций: {comb.Count}");
            var recognizedCombos = new List<string>();
            foreach (var c in comb)
            {
                string classif = board.ClassificationFigures(c);
                if (!string.IsNullOrEmpty(classif))
                {
                    recognizedCombos.Add(classif);
                }
            }
            Console.WriteLine($"Распознано фигур: {recognizedCombos.Count}");
            foreach (string name in recognizedCombos)
            {
                Console.WriteLine($"  - {name}");
            }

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
            Console.WriteLine("S - сохранить | L - загрузить | P - паттерн | C - очистить | E - эксперимент | Пробел - пауза");
        }
        static void KeyHandling()
        {
            if (!Console.KeyAvailable) return;
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.S:
                    string saveFile = $"gen_{generation}.txt";
                    board.SaveToFile(saveFile);
                    break;
                case ConsoleKey.L:
                    Console.Write("Введите название файла для загрузки: ");
                    string loadFile = Console.ReadLine();
                    try
                    {
                        if (!File.Exists(loadFile))
                        {
                            string patternsPath = Path.Combine("Patterns", loadFile);
                            if (File.Exists(patternsPath))
                                loadFile = patternsPath;
                            else
                                throw new FileNotFoundException($"Файл {loadFile} не был найден ни в текущей папке, ни в папке Patterns");
                        }

                        board = Board.LoadFile(loadFile, settings.CellSize);
                        generation = 0;
                        Console.WriteLine("Загрузка выполнена усешно");
                        Console.ReadKey(true);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Ошибка: {e.Message}");
                        Console.ReadKey(true);
                    }
                    break;
                case ConsoleKey.P:
                    Console.Write("Введите имя файла с фигурой: ");
                    string loadPatternFile = Console.ReadLine();
                    try
                    {
                        if (!File.Exists(loadPatternFile))
                        {
                            string patternsPath = Path.Combine("Patterns", loadPatternFile);
                            if (File.Exists(patternsPath))
                                loadPatternFile = patternsPath;
                            else
                                throw new FileNotFoundException($"Файл {loadPatternFile} не был найден ни в текущей папке, ни в папке Patterns");
                        }
                        Console.Write($"Позиция X (0 - {board.Columns - 1}): ");
                        int posX = int.Parse(Console.ReadLine());
                        Console.Write($"Позиция Y (0 - {board.Rows - 1}): ");
                        int posY = int.Parse(Console.ReadLine());
                        board.LoadPattern(loadPatternFile, posX, posY);
                        Console.WriteLine("Фигура успешно загружена. Нажмите любую клавишу.");
                       
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Ошибка: {e.Message}");
                    }
                    Console.ReadKey(true);
                    break;
                case ConsoleKey.C:
                    board.Clear();
                    generation = 0;
                    Console.WriteLine("Поле очищено");
                    break;
                case ConsoleKey.Spacebar:
                    isPaused = !isPaused;
                    Console.WriteLine(isPaused ? "Пауза" : "Продолжение");
                    break;
                case ConsoleKey.E:
                    RunExperiment();
                    break;

            }
        }
        static void RunExperiment()
        {
            Console.Clear();
            Console.WriteLine("Эксперимент");
            Console.WriteLine();

            Directory.CreateDirectory("Data");

            double[] densities = { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9 };

            using (var writer = new StreamWriter("Data/data.txt"))
            {
                writer.WriteLine("Density\tGenerationsToStable\tFinalAliveCount");

                foreach (double density in densities)
                {
                    Console.Write($"{density * 100}% ");

                    var testBoard = new Board(50, 20, 1, density);
                    var history = new List<int>();
                    int maxGenerations = 1000;
                    int stableGeneration = 0;

                    for (int gen = 0; gen <= maxGenerations; gen++)
                    {
                        int alive = testBoard.CountAlive();
                        history.Add(alive);

                        if (history.Count > 20)
                        {
                            var last20 = history.Skip(history.Count - 20).ToList();
                            if (last20.Distinct().Count() == 1)
                            {
                                stableGeneration = gen - 20;
                                break;
                            }
                        }

                        testBoard.Advance();
                    }

                    if (stableGeneration == 0)
                        stableGeneration = maxGenerations;

                    int finalAlive = testBoard.CountAlive();
                    writer.WriteLine($"{density}\t{stableGeneration}\t{finalAlive}");
                    Console.WriteLine($"{stableGeneration} поколений, {finalAlive} клеток");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Эксперимент завершён");
            Console.WriteLine("Данные сохранены в Data/data.txt");
            Console.WriteLine();
            CreatePlotFromData();
            Console.ReadKey(true);
        }

        static void CreatePlotFromData()
        {
            string dataFile = "Data/data.txt";
            if (!File.Exists(dataFile))
            {
                Console.WriteLine("Файл с данными не найден");
                return;
            }

            var lines = File.ReadAllLines(dataFile);
            var densities = new List<double>();
            var generations = new List<double>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                var parts = lines[i].Split('\t');
                if (parts.Length >= 2)
                {
                    double density, generation;

                    if (!double.TryParse(parts[0], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out density))
                        continue;

                    if (!double.TryParse(parts[1], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out generation))
                        continue;

                    densities.Add(density);
                    generations.Add(generation);
                }
            }

            if (densities.Count == 0)
            {
                Console.WriteLine("Не удалось прочитать данные");
                return;
            }

            var plt = new ScottPlot.Plot(800, 600);

            var scatter = plt.AddScatter(densities.ToArray(), generations.ToArray());
            scatter.Color = System.Drawing.Color.FromArgb(255, 220, 80, 80);
            scatter.LineWidth = 2;
            scatter.MarkerSize = 8;

            plt.Title("Переход в стабильную фазу в игре Жизнь");
            plt.XLabel("Плотность заполнения (значение 0.1 означает 10% живых клеток)");
            plt.YLabel("Количество поколений до стабилизации");

            plt.AddText("Значения по оси X: 1 = 0.1, 2 = 0.2, 3 = 0.3, 4 = 0.4, 5 = 0.5, 6 = 0.6, 7 = 0.7, 8 = 0.8, 9 = 0.9", 1, 10, 14, System.Drawing.Color.FromArgb(100, 0, 0, 0));

            plt.SaveFig("Data/plot.png");
            Console.WriteLine("График сохранен в Data/plot.png");
        }
        static void Main(string[] args)
        {
            LoadSettings();
            Reset();
            while (true)
            {
                Console.Clear();
                Render();
                KeyHandling();
                if (!isPaused)
                {
                    board.Advance();
                    generation++;
                }
                Thread.Sleep(1000);
            }
        }
    }
}
