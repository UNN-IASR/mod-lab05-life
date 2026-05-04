using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;
using System.Text.Json;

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

        public Board(int width, int height, int cellSize)
        {
            CellSize = cellSize;
            Cells = new Cell[width / cellSize, height / cellSize];
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                {
                    Cells[x, y] = new Cell();
                    Cells[x, y].IsAlive = false;
                }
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

        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine($"{Columns},{Rows},{CellSize}");
                for (int x = 0; x < Columns; x++)
                    for (int y = 0; y < Rows; y++)
                        if (Cells[x, y].IsAlive)
                            writer.WriteLine($"{x},{y}");
            }
        }

        public static Board LoadFromFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            string[] header = lines[0].Split(',');
            int columns = int.Parse(header[0]);
            int rows = int.Parse(header[1]);
            int cellSize = int.Parse(header[2]);

            Board board = new Board(columns * cellSize, rows * cellSize, cellSize);
            for (int x = 0; x < board.Columns; x++)
                for (int y = 0; y < board.Rows; y++)
                    board.Cells[x, y].IsAlive = false;

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                string[] coords = lines[i].Split(',');
                int x = int.Parse(coords[0]);
                int y = int.Parse(coords[1]);
                board.Cells[x, y].IsAlive = true;
            }
            return board;
        }

        public int AliveCount()
        {
            int count = 0;
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    if (Cells[x, y].IsAlive) count++;
            return count;
        }
    }

    public class Cluster
{
    public List<(int x, int y)> Cells { get; set; } = new List<(int x, int y)>();
    public string Classification { get; set; } = "Unknown";
}

    public class LifeAnalyzer
    {
        private static readonly Dictionary<string, List<(int, int)>> Patterns = new Dictionary<string, List<(int, int)>>()
        {
            ["Block"] = new List<(int, int)> { (0,0), (0,1), (1,0), (1,1) },
            ["Beehive"] = new List<(int, int)> { (0,1), (0,2), (1,0), (1,3), (2,1), (2,2) },
            ["Loaf"] = new List<(int, int)> { (0,1), (0,2), (1,0), (1,3), (2,1), (2,3), (3,2) },
            ["Boat"] = new List<(int, int)> { (0,0), (0,1), (1,0), (1,2), (2,1) },
            ["Ship"] = new List<(int, int)> { (0,1), (0,2), (1,0), (1,2), (2,1) },
            ["Tub"] = new List<(int, int)> { (0,1), (1,0), (1,2), (2,1) }
        };

        private Board board;

        public LifeAnalyzer(Board board)
        {
            this.board = board;
        }

        private HashSet<(int, int)> GetAliveCells()
        {
            var alive = new HashSet<(int, int)>();
            for (int x = 0; x < board.Columns; x++)
                for (int y = 0; y < board.Rows; y++)
                    if (board.Cells[x, y].IsAlive)
                        alive.Add((x, y));
            return alive;
        }

        public List<Cluster> FindClusters()
        {
            var alive = GetAliveCells();
            var visited = new HashSet<(int, int)>();
            var clusters = new List<Cluster>();

            foreach (var cell in alive)
            {
                if (visited.Contains(cell)) continue;

                var cluster = new Cluster();
                var queue = new Queue<(int, int)>();
                queue.Enqueue(cell);
                visited.Add(cell);

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    cluster.Cells.Add(current);

                    for (int dx = -1; dx <= 1; dx++)
                    {
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            if (dx == 0 && dy == 0) continue;
                            int nx = current.Item1 + dx;
                            int ny = current.Item2 + dy;
                            nx = (nx + board.Columns) % board.Columns;
                            ny = (ny + board.Rows) % board.Rows;

                            var neighbor = (nx, ny);
                            if (alive.Contains(neighbor) && !visited.Contains(neighbor))
                            {
                                visited.Add(neighbor);
                                queue.Enqueue(neighbor);
                            }
                        }
                    }
                }
                clusters.Add(cluster);
            }
            return clusters;
        }

        private List<(int, int)> Rotate(List<(int, int)> cells)
        {
            return cells.Select(c => (c.Item2, -c.Item1)).ToList();
        }

        private List<(int, int)> FlipHorizontal(List<(int, int)> cells)
        {
            return cells.Select(c => (-c.Item1, c.Item2)).ToList();
        }

        private List<(int, int)> NormalizeCoords(List<(int, int)> cells)
        {
            int minX = cells.Min(c => c.Item1);
            int minY = cells.Min(c => c.Item2);
            return cells.Select(c => (c.Item1 - minX, c.Item2 - minY))
                        .OrderBy(c => c.Item1).ThenBy(c => c.Item2).ToList();
        }

        private bool MatchPattern(List<(int, int)> cells, List<(int, int)> pattern)
        {
            if (cells.Count != pattern.Count) return false;
            var n1 = NormalizeCoords(cells);
            var n2 = NormalizeCoords(pattern);
            return n1.SequenceEqual(n2);
        }

        public string ClassifyCluster(Cluster cluster)
        {
            var cells = cluster.Cells;
            if (cells.Count == 1) return "Single";
            if (cells.Count == 2) return "Pair";

            foreach (var pattern in Patterns)
            {
                var current = new List<(int, int)>(cells);
                for (int rot = 0; rot < 4; rot++)
                {
                    if (MatchPattern(current, pattern.Value))
                        return pattern.Key;

                    var flipped = FlipHorizontal(current);
                    for (int rotF = 0; rotF < 4; rotF++)
                    {
                        if (MatchPattern(flipped, pattern.Value))
                            return pattern.Key;
                        flipped = Rotate(flipped);
                    }
                    current = Rotate(current);
                }
            }

            if (cells.Count == 3) return "Triplet";
            return "Unknown";
        }

        public void ClassifyAllClusters(List<Cluster> clusters)
        {
            foreach (var cluster in clusters)
                cluster.Classification = ClassifyCluster(cluster);
        }

        public string GetStatistics()
        {
            int aliveCount = board.AliveCount();
            var clusters = FindClusters();
            ClassifyAllClusters(clusters);

            var sb = new StringBuilder();
            sb.AppendLine("=== Статистика ===");
            sb.AppendLine($"Живых клеток: {aliveCount}");
            sb.AppendLine($"Комбинаций (кластеров): {clusters.Count}");
            sb.AppendLine("По типам:");

            var grouped = clusters.GroupBy(c => c.Classification);
            foreach (var group in grouped)
                sb.AppendLine($"  {group.Key}: {group.Count()}");

            return sb.ToString();
        }
    }

    public class Settings
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int CellSize { get; set; }
        public double LiveDensity { get; set; }
    }

    class Program
    {
        static Board board;
        static Settings settings;

        static Settings LoadSettings(string filePath)
        {
            string jsonString = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Settings>(jsonString);
        }

        static private void Reset()
        {
            if (settings == null)
                board = new Board(width: 50, height: 20, cellSize: 1, liveDensity: 0.5);
            else
                board = new Board(settings.Width, settings.Height, settings.CellSize, settings.LiveDensity);
        }

        static void Render()
        {
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Columns; col++)
                    Console.Write(board.Cells[col, row].IsAlive ? '*' : ' ');
                Console.Write('\n');
            }
        }

        static bool IsStablePhase(List<int> history, int stabilityPeriod = 20)
        {
            if (history.Count < stabilityPeriod) return false;
            int last = history[history.Count - 1];
            for (int i = history.Count - stabilityPeriod; i < history.Count; i++)
                if (history[i] != last) return false;
            return last > 0;
        }

        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--collect")
            {
                CollectStatistics();
                return;
            }

            try { settings = LoadSettings("config.json"); }
            catch (Exception) { settings = null; }

            if (args.Length > 0 && File.Exists(args[0]))
                board = Board.LoadFromFile(args[0]);
            else
                Reset();

            Console.WriteLine("Ctrl+C - выход | S - сохранить | A - анализ");

            int generation = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Поколение: {generation}");
                Render();

                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.S)
                    {
                        string savePath = $"saved_gen{generation}.txt";
                        board.SaveToFile(savePath);
                        Console.Clear();
                        Console.WriteLine($"Сохранено: {savePath}");
                        Console.ReadKey(true);
                    }
                    else if (key.Key == ConsoleKey.A)
                    {
                        var analyzer = new LifeAnalyzer(board);
                        Console.Clear();
                        Console.WriteLine(analyzer.GetStatistics());
                        Console.WriteLine("Нажмите любую клавишу...");
                        Console.ReadKey(true);
                    }
                }

                board.Advance();
                generation++;
                Thread.Sleep(1000);
            }
        }

        static void CollectStatistics()
        {
            int fieldWidth = 50;
            int fieldHeight = 50;
            int cellSize = 1;
            int maxGenerations = 1000;
            int stabilityPeriod = 20;
            int trialsPerDensity = 15;
            double[] densities = { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9 };

            string dataPath = Path.Combine("..", "Data", "data.txt");
            string plotPath = Path.Combine("..", "Data", "plot.png");

            var results = new List<string>();
            results.Add("Density,Trial,GenerationsToStable");

            Console.WriteLine("=== Сбор статистики ===");
            Console.WriteLine($"Поле: {fieldWidth}x{fieldHeight}, попыток: {trialsPerDensity}");

            foreach (double density in densities)
            {
                Console.WriteLine($"Плотность: {density}");
                for (int trial = 0; trial < trialsPerDensity; trial++)
                {
                    board = new Board(fieldWidth, fieldHeight, cellSize, density);
                    var aliveHistory = new List<int>();
                    int gen = 0;
                    bool stabilized = false;

                    while (gen < maxGenerations && !stabilized)
                    {
                        aliveHistory.Add(board.AliveCount());
                        board.Advance();
                        gen++;
                        if (IsStablePhase(aliveHistory, stabilityPeriod))
                            stabilized = true;
                    }

                    int gensToStable = stabilized ? gen - stabilityPeriod : maxGenerations;
                    results.Add($"{density},{trial},{gensToStable}");
                    Console.WriteLine($"  Попытка {trial + 1}: {gensToStable}");
                }
            }

            File.WriteAllLines(dataPath, results);
            Console.WriteLine($"Данные сохранены: {dataPath}");
            Console.WriteLine("Генерация графика...");
            GeneratePlot(dataPath, plotPath);
            Console.WriteLine("Готово!");
        }

static void GeneratePlot(string dataPath, string outputPath)
{
    var lines = File.ReadAllLines(dataPath);
    var densities = new List<double>();
    var generations = new List<int>();

    for (int i = 1; i < lines.Length; i++)
    {
        var parts = lines[i].Split(',');
        if (parts.Length == 3)
        {
            densities.Add(double.Parse(parts[0]));
            generations.Add(int.Parse(parts[2]));
        }
    }

    var uniqueDensities = densities.Distinct().OrderBy(d => d).ToList();
    var means = new List<double>();
    var mins = new List<int>();
    var maxs = new List<int>();

    foreach (var d in uniqueDensities)
    {
        var vals = new List<int>();
        for (int i = 0; i < densities.Count; i++)
            if (Math.Abs(densities[i] - d) < 0.001)
                vals.Add(generations[i]);
        means.Add(vals.Average());
        mins.Add(vals.Min());
        maxs.Add(vals.Max());
    }

    int width = 900;
    int height = 600;
    int marginLeft = 100;
    int marginRight = 50;
    int marginTop = 60;
    int marginBottom = 80;
    int plotWidth = width - marginLeft - marginRight;
    int plotHeight = height - marginTop - marginBottom;

    byte[] pixels = new byte[width * height * 3];
    for (int i = 0; i < pixels.Length; i += 3)
    {
        pixels[i] = 255;
        pixels[i + 1] = 255;
        pixels[i + 2] = 255;
    }

    void SetPixel(int x, int y, byte r, byte g, byte b)
    {
        if (x < 0 || x >= width || y < 0 || y >= height) return;
        int idx = (y * width + x) * 3;
        pixels[idx] = r;
        pixels[idx + 1] = g;
        pixels[idx + 2] = b;
    }

    void DrawLine(int x1, int y1, int x2, int y2, byte r, byte g, byte b, int thickness = 1)
    {
        int dx = Math.Abs(x2 - x1);
        int dy = Math.Abs(y2 - y1);
        int sx = x1 < x2 ? 1 : -1;
        int sy = y1 < y2 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            for (int tx = -thickness/2; tx <= thickness/2; tx++)
                for (int ty = -thickness/2; ty <= thickness/2; ty++)
                    SetPixel(x1 + tx, y1 + ty, r, g, b);
            
            if (x1 == x2 && y1 == y2) break;
            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x1 += sx; }
            if (e2 < dx) { err += dx; y1 += sy; }
        }
    }

    void DrawText(string text, int startX, int startY, byte r, byte g, byte b, int scale = 1)
    {
        // Упрощённый пиксельный шрифт 5x7 для цифр и букв
        var font = new Dictionary<char, string[]>
        {
            ['0'] = new[] { " ### ", "#   #", "#  ##", "# # #", "##  #", "#   #", " ### " },
            ['1'] = new[] { "  #  ", " ##  ", "# #  ", "  #  ", "  #  ", "  #  ", "#####" },
            ['2'] = new[] { " ### ", "#   #", "    #", "   # ", "  #  ", " #   ", "#####" },
            ['3'] = new[] { " ### ", "#   #", "    #", "  ## ", "    #", "#   #", " ### " },
            ['4'] = new[] { "   # ", "  ## ", " # # ", "#  # ", "#####", "   # ", "   # " },
            ['5'] = new[] { "#####", "#    ", "#### ", "    #", "    #", "#   #", " ### " },
            ['6'] = new[] { " ### ", "#   #", "#    ", "#### ", "#   #", "#   #", " ### " },
            ['7'] = new[] { "#####", "    #", "   # ", "  #  ", " #   ", " #   ", " #   " },
            ['8'] = new[] { " ### ", "#   #", "#   #", " ### ", "#   #", "#   #", " ### " },
            ['9'] = new[] { " ### ", "#   #", "#   #", " ####", "    #", "#   #", " ### " },
            ['.'] = new[] { "     ", "     ", "     ", "     ", "     ", "     ", "  #  " },
            [' '] = new[] { "     ", "     ", "     ", "     ", "     ", "     ", "     " },
            ['П'] = new[] { "#####", "#   #", "#   #", "#   #", "#   #", "#   #", "#   #" },
            ['л'] = new[] { "     ", "     ", " ### ", "#   #", "#   #", "#   #", "#   #" },
            ['о'] = new[] { "     ", "     ", " ### ", "#   #", "#   #", "#   #", " ### " },
            ['т'] = new[] { "#####", "  #  ", "  #  ", "  #  ", "  #  ", "  #  ", "  #  " },
            ['н'] = new[] { "#   #", "#   #", "#   #", "#####", "#   #", "#   #", "#   #" },
            ['с'] = new[] { "     ", "     ", " ####", "#    ", "#    ", "#    ", " ####" },
            ['ь'] = new[] { "#    ", "#    ", "#    ", "#### ", "#   #", "#   #", "#### " },
        };

        int cx = startX;
        int cy = startY;
        foreach (char c in text)
        {
            if (font.ContainsKey(c))
            {
                for (int row = 0; row < 7; row++)
                {
                    for (int col = 0; col < 5; col++)
                    {
                        if (font[c][row][col] != ' ')
                        {
                            for (int sx = 0; sx < scale; sx++)
                                for (int sy = 0; sy < scale; sy++)
                                    SetPixel(cx + col * scale + sx, cy + row * scale + sy, r, g, b);
                        }
                    }
                }
                cx += 6 * scale;
            }
            else
            {
                cx += 6 * scale;
            }
        }
    }

    // Фон графика (светло-серый)
    for (int x = marginLeft; x < width - marginRight; x++)
        for (int y = marginTop; y < height - marginBottom; y++)
            SetPixel(x, y, 245, 245, 245);

    // Сетка
    double maxGen = maxs.Max();
    double xScale = plotWidth / (uniqueDensities.Count - 1.0);
    double yScale = plotHeight / maxGen;

    // Горизонтальные линии сетки
    for (int i = 0; i <= 10; i++)
    {
        int y = height - marginBottom - (int)(i * plotHeight / 10.0);
        DrawLine(marginLeft, y, width - marginRight, y, 220, 220, 220);
    }

    // Вертикальные линии сетки
    for (int i = 0; i < uniqueDensities.Count; i++)
    {
        int x = marginLeft + (int)(i * xScale);
        DrawLine(x, marginTop, x, height - marginBottom, 220, 220, 220);
    }

    // Оси (чёрные, толщина 2)
    DrawLine(marginLeft, marginTop, marginLeft, height - marginBottom, 0, 0, 0, 2);
    DrawLine(marginLeft, height - marginBottom, width - marginRight, height - marginBottom, 0, 0, 0, 2);

    // Подписи оси Y (числа поколений)
    for (int i = 0; i <= 10; i++)
    {
        int val = (int)(i * maxGen / 10.0);
        int y = height - marginBottom - (int)(i * plotHeight / 10.0);
        DrawLine(marginLeft - 5, y, marginLeft, y, 0, 0, 0);
        string label = val.ToString();
        DrawText(label, marginLeft - 7 - label.Length * 6, y - 4, 0, 0, 0);
    }

    // Подписи оси X (плотность)
    for (int i = 0; i < uniqueDensities.Count; i++)
    {
        int x = marginLeft + (int)(i * xScale);
        DrawLine(x, height - marginBottom, x, height - marginBottom + 5, 0, 0, 0);
        string label = uniqueDensities[i].ToString("F1");
        int textX = x - label.Length * 3;
        DrawText(label, textX, height - marginBottom + 10, 0, 0, 0);
    }

    // Заголовок
    DrawText("Plot", marginLeft + plotWidth/2 - 50, 15, 0, 0, 0);

    // Подписи осей
    DrawText("Generations", 15, marginTop + plotHeight/2 - 20, 0, 0, 0);
    DrawText("Density", marginLeft + plotWidth/2 - 30, height - 25, 0, 0, 0);

    // Данные
    int prevX = 0, prevY = 0;
    for (int i = 0; i < uniqueDensities.Count; i++)
    {
        int x = marginLeft + (int)(i * xScale);
        int yMean = height - marginBottom - (int)(means[i] * yScale);
        int yMin = height - marginBottom - (int)(mins[i] * yScale);
        int yMax = height - marginBottom - (int)(maxs[i] * yScale);

        // Точка среднего (синий кружок)
        for (int dx = -4; dx <= 4; dx++)
            for (int dy = -4; dy <= 4; dy++)
                if (dx*dx + dy*dy <= 16)
                    SetPixel(x + dx, yMean + dy, 0, 70, 200);

        // Разброс (красная линия)
        DrawLine(x, yMin, x, yMax, 200, 50, 50, 2);
        DrawLine(x - 6, yMin, x + 6, yMin, 200, 50, 50, 2);
        DrawLine(x - 6, yMax, x + 6, yMax, 200, 50, 50, 2);

        // Соединительная линия средних (синяя)
        if (i > 0)
            DrawLine(prevX, prevY, x, yMean, 0, 70, 200, 2);

        prevX = x;
        prevY = yMean;
    }

    // Рамка
    DrawLine(0, 0, width - 1, 0, 100, 100, 100);
    DrawLine(0, 0, 0, height - 1, 100, 100, 100);
    DrawLine(width - 1, 0, width - 1, height - 1, 100, 100, 100);
    DrawLine(0, height - 1, width - 1, height - 1, 100, 100, 100);

    SavePng(outputPath, pixels, width, height);
    Console.WriteLine($"График сохранён: {outputPath}");
}
        static void SavePng(string filePath, byte[] pixels, int width, int height)
        {
            using (var fs = new FileStream(filePath, FileMode.Create))
            using (var bw = new BinaryWriter(fs))
            {
                byte[] signature = { 137, 80, 78, 71, 13, 10, 26, 10 };
                bw.Write(signature);

                WritePngChunk(bw, "IHDR", writer =>
                {
                    writer.Write(ToBigEndian(width));
                    writer.Write(ToBigEndian(height));
                    writer.Write((byte)8);
                    writer.Write((byte)2);
                    writer.Write((byte)0);
                    writer.Write((byte)0);
                    writer.Write((byte)0);
                });

                byte[] rawData = new byte[height * (1 + width * 3)];
                for (int y = 0; y < height; y++)
                {
                    rawData[y * (1 + width * 3)] = 0;
                    for (int x = 0; x < width; x++)
                    {
                        int srcIdx = (y * width + x) * 3;
                        int dstIdx = y * (1 + width * 3) + 1 + x * 3;
                        rawData[dstIdx] = pixels[srcIdx];
                        rawData[dstIdx + 1] = pixels[srcIdx + 1];
                        rawData[dstIdx + 2] = pixels[srcIdx + 2];
                    }
                }

                byte[] compressed = Deflate(rawData);
                WritePngChunk(bw, "IDAT", writer => writer.Write(compressed));
                WritePngChunk(bw, "IEND", writer => { });
            }
        }

        static void WritePngChunk(BinaryWriter bw, string type, Action<BinaryWriter> writeData)
        {
            using (var ms = new MemoryStream())
            using (var dataWriter = new BinaryWriter(ms))
            {
                writeData(dataWriter);
                byte[] data = ms.ToArray();
                bw.Write(ToBigEndian(data.Length));
                bw.Write(Encoding.ASCII.GetBytes(type));
                bw.Write(data);
                bw.Write(new byte[4]);
            }
        }

        static byte[] ToBigEndian(int value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes);
            return bytes;
        }

        static byte[] Deflate(byte[] data)
        {
            using (var ms = new MemoryStream())
            {
                using (var deflate = new System.IO.Compression.DeflateStream(ms, System.IO.Compression.CompressionLevel.Optimal, true))
                    deflate.Write(data, 0, data.Length);
                return ms.ToArray();
            }
        }
    }
}