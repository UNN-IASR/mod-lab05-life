using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.IO;
using System.Text.Json;
using System.Drawing;
using ScottPlot;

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
    public class Settings
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int CellSize { get; set; }
        public double LiveDensity { get; set; }
    }
    public class Board
    {
        public int Generation { get; private set; } = 0;
        public readonly Cell[,] Cells;
        public readonly int CellSize;
        public int Columns { get { return Cells.GetLength(0); } }
        public int Rows { get { return Cells.GetLength(1); } }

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

        public void Advance()
        {
            foreach (var cell in Cells)
                cell.DetermineNextLiveState();
            foreach (var cell in Cells)
                cell.Advance();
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
        public void SaveToFile(string fileName)
        {
            string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
            string savesFolder = Path.Combine(projectRoot, "Saves");
            string path = Path.Combine(savesFolder, fileName + "-" + Generation.ToString() + ".txt");

            var sb = new StringBuilder();
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    sb.Append(Cells[col, row].IsAlive ? '1' : '0');
                }
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString());
            Console.WriteLine($"\nСохранено в {path}");
        }

        public void LoadFromFile(string fullPath)
        {
            if (!File.Exists(fullPath))
            {
                Console.WriteLine($"Ошибка: Файл не найден по пути: {fullPath}");
                return;
            }

            try 
            {
                string[] lines = File.ReadAllLines(fullPath);
                
                foreach (var cell in Cells) cell.IsAlive = false;

                for (int row = 0; row < Math.Min(Rows, lines.Length); row++)
                {
                    for (int col = 0; col < Math.Min(Columns, lines[row].Length); col++)
                    {
                        char symbol = lines[row][col];
                        Cells[col, row].IsAlive = (symbol == '1' || symbol == '*');
                    }
                }
                Console.WriteLine($"Поле загружено");
                Generation = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
            }
        }
        public List<List<Point>> GetClusters()
        {
            var clusters = new List<List<Point>>();
            var visited = new bool[Columns, Rows];

            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (Cells[x, y].IsAlive && !visited[x, y])
                    {
                        var cluster = new List<Point>();
                        FindClusterRecursive(x, y, visited, cluster);
                        clusters.Add(cluster);
                    }
                }
            }
            return clusters;
        }
        private void FindClusterRecursive(int x, int y, bool[,] visited, List<Point> cluster)
        {
            if (x < 0 || x >= Columns || y < 0 || y >= Rows || visited[x, y] || !Cells[x, y].IsAlive)
                return;

            visited[x, y] = true;
            cluster.Add(new Point(x, y));

            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    if (dx != 0 || dy != 0)
                        FindClusterRecursive(x + dx, y + dy, visited, cluster);
        }
        public string Classify(List<Point> cluster)
        {
            int minX = cluster.Min(p => p.X);
            int minY = cluster.Min(p => p.Y);
            var normalized = cluster.Select(p => new Point(p.X - minX, p.Y - minY))
                                    .OrderBy(p => p.X).ThenBy(p => p.Y).ToList();

            if (Match(normalized, new[] { (0, 0), (1, 0), (0, 1), (1, 1) })) return "Блок";
            if (Match(normalized, new[] { (1, 0), (2, 0), (0, 1), (3, 1), (1, 2), (2, 2) })) return "Улей";
            if (Match(normalized, new[] { (1, 0), (0, 1), (2, 1), (1, 2) })) return "Ящик";
            if (Match(normalized, new[] { (0, 0), (1, 0), (0, 1), (2, 1), (1, 2) })) return "Лодка";
            if (Match(normalized, new[] { (1, 0), (2, 0), (0, 1), (3, 1), (0, 2), (3, 2), (1, 3), (2, 3) })) return "Пруд";

            return "Другие формы";
        }
        public Dictionary<string, int> GetStatistics()
        {
            var stats = new Dictionary<string, int>();
            var clusters = GetClusters(); 

            foreach (var cluster in clusters)
            {
                string name = Classify(cluster);
                if (stats.ContainsKey(name))
                    stats[name]++;
                else
                    stats[name] = 1;
            }
            return stats;
        }

        private bool Match(List<Point> cluster, (int x, int y)[] pattern)
        {
            if (cluster.Count != pattern.Length) return false;
            var pList = pattern.Select(p => new Point(p.x, p.y)).OrderBy(p => p.X).ThenBy(p => p.Y).ToList();
            for (int i = 0; i < cluster.Count; i++)
                if (cluster[i] != pList[i]) return false;
            return true;
        }
    }
    class Program
    {
        static Board board;
        static Settings settings;
        static void LoadSettings()
        {
            string configPath = "config.json";
            if (File.Exists(configPath))
            {
                string jsonString = File.ReadAllText(configPath);
                settings = JsonSerializer.Deserialize<Settings>(jsonString);
            }
            else
            {
                settings = new Settings { Width = 50, Height = 20, CellSize = 1, LiveDensity = 0.5 };
                string jsonString = JsonSerializer.Serialize(settings);
                File.WriteAllText(configPath, jsonString);
            }
        }

        static private void Reset()
        {
            board = new Board(
                width: settings.Width,
                height: settings.Height,
                cellSize: settings.CellSize,
                liveDensity: settings.LiveDensity);
        }
        static void Render()
        {
            Console.SetCursorPosition(0, 0);
            var sb = new StringBuilder();

            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Columns; col++)
                {
                    sb.Append(board.Cells[col, row].IsAlive ? '*' : ' ');
                }
                sb.AppendLine();
            }
            var stats = board.GetStatistics();
            int totalCells = board.Cells.Cast<Cell>().Count(c => c.IsAlive);

            sb.AppendLine($"\nСтатиска".PadRight(Console.WindowWidth));
            sb.AppendLine($"Поколение: {board.Generation}".PadRight(Console.WindowWidth));
            sb.AppendLine($"Живых клеток: {totalCells}".PadRight(Console.WindowWidth));
            sb.AppendLine($"Островов: {board.GetClusters().Count}".PadRight(Console.WindowWidth));

            sb.AppendLine("Классификация:".PadRight(Console.WindowWidth));
            foreach (var item in stats)
            {
                sb.AppendLine($"- {item.Key}: {item.Value}".PadRight(Console.WindowWidth));
            }

            sb.AppendLine("S: Сохранить | L: Загрузить | A: Анализ | Space: Пауза | Q: Выход".PadRight(Console.WindowWidth));
            Console.Write(sb.ToString());
        }
        static void Analyze()
        {
            string relativePath = Path.Combine("..","..", "..", "..", "Data", "data.txt");
            string fullPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath));

            string directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (StreamWriter sw = new StreamWriter(fullPath))
            {                
                for (double d = 0.1; d <= 0.9; d += 0.1)
                {
                    int totalGens = 0;
                    int trials = 5;

                    for (int t = 0; t < trials; t++)
                    {
                        var testBoard = new Board(settings.Width, settings.Height, settings.CellSize, d);
                        int gen = 0;
                        int lastLiveCount = -1;
                        int stableCount = 0;

                        while (gen < 1000)
                        {
                            int currentLiveCount = testBoard.Cells.Cast<Cell>().Count(c => c.IsAlive);
                            
                            if (currentLiveCount == lastLiveCount) stableCount++;
                            else stableCount = 0;

                            if (stableCount > 10) break; 

                            lastLiveCount = currentLiveCount;
                            testBoard.Advance();
                            gen++;
                        }
                        totalGens += gen;
                    }
                    sw.WriteLine($"{d:F1}\t{totalGens / trials}");
                    Console.WriteLine($"Плотность {d:F1} сохранена");
                }
            }
            Console.WriteLine("Данные сохранены в Data/data.txt");
        }
        static void DrawGraph()
        {
            string dataPath = Path.Combine("..", "..", "..", "..", "Data", "data.txt");
            string fullPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dataPath));

            if (!File.Exists(fullPath))
            {
                Console.WriteLine("Файл данных не найден!");
                return;
            }

            List<double> densities = new List<double>();
            List<double> generations = new List<double>();

            var lines = File.ReadAllLines(fullPath); 
            foreach (var line in lines)
            {
                var parts = line.Split('\t');
                if (parts.Length >= 2)
                {
                    string rawDensity = parts[0].Replace(',', '.');
                    string rawGens = parts[1].Replace(',', '.');

                    if (double.TryParse(rawDensity, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double d) &&
                        double.TryParse(rawGens, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double g))
                    {
                        densities.Add(d);
                        generations.Add(g);
                    }
                }
            }

            if (densities.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
                return;
            }

            var plt = new ScottPlot.Plot();
            var scatter = plt.Add.Scatter(densities.ToArray(), generations.ToArray());
            scatter.Color = ScottPlot.Color.FromHex("#852e80");

            plt.Axes.AutoScale();


            plt.XLabel("Плотность");
            plt.YLabel("Среднее число поколений");

            plt.ShowLegend();

            string plotPath = Path.Combine(Path.GetDirectoryName(fullPath), "stability_plot.png");
            plt.SavePng(plotPath, 800, 600); 

            Console.WriteLine($"\nГрафик успешно сохранен: {plotPath}");
        }
        static void Main(string[] args)
        {
            LoadSettings();
            Reset();
            Console.CursorVisible = false;
            Console.Clear();

            while (true)
            {
                Render();

                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.S)
                    {
                        board.SaveToFile("state");
                    }
                    else if (key == ConsoleKey.L)
                    {
                        Console.SetCursorPosition(0, board.Rows + 15);
                        Console.Write("Введите путь к файлу: ");
                        string fullPath = Console.ReadLine()?.Trim().Replace("\"", "");

                        if (!string.IsNullOrEmpty(fullPath))
                            board.LoadFromFile(fullPath);

                        Console.Clear();
                    }
                    else if (key == ConsoleKey.A)
                    {
                        Analyze();
                        DrawGraph();
                        Console.ReadKey(true);
                        Console.Clear();
                    }
                    else if (key == ConsoleKey.Spacebar)
                    {
                        Render();
                        Console.ReadKey(true);
                        Console.Clear();
                    }
                    else if (key == ConsoleKey.Q) break;
                }

                board.Advance();
                Thread.Sleep(500);
            }
        }
    }
}