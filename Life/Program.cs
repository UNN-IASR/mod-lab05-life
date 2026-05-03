using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Text.Json;
using System.IO;
using System.Diagnostics;
using ScottPlot;

namespace cli_life
{
    public class Cell
    {
        public bool IsAlive;
        public readonly List<Cell> neighbors = new List<Cell>();
        private bool IsAliveNext;
        public bool isInCombination;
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
        public char AliveChar { get; set; }
        public char DeadChar { get; set; }

        public Board(int width, int height, int cellSize, char aliveChar, char deadChar, double liveDensity = .1)
        {
            CellSize = cellSize;
            AliveChar = aliveChar;
            DeadChar = deadChar;

            Cells = new Cell[width / cellSize, height / cellSize];
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    Cells[x, y] = new Cell();

            ConnectNeighbors();
            Randomize(liveDensity);
        }


        public void SaveToJson()
        {
            List<List<bool>> cellsState = new();

            for (int i = 0; i < Columns; i++)
            {
                cellsState.Add(new List<bool>());
                for (int j = 0; j < Rows; j++)
                {
                    cellsState[i].Add(Cells[i, j].IsAlive);
                }
            }

            string json = JsonSerializer.Serialize(cellsState);
            File.WriteAllText("../Data/saveState.json", json);
        }

        public void LoadFromJson(string filePath)
        {
            string json = File.ReadAllText(filePath);
            List<List<bool>> cellsState = JsonSerializer.Deserialize<List<List<bool>>>(json);

            if (cellsState == null || cellsState.Count == 0)
            {
                Console.WriteLine("File format error\n");
                return;
            }

            int columnCount = cellsState.Count();
            int rowCount = cellsState[0].Count();
            if (columnCount != Columns || rowCount != Rows)
            {
                for (int i = 0; i < Columns; i++)
                {
                    for (int j = 0; j < Rows; j++)
                    {
                        if (i < columnCount && j < rowCount)
                        {
                            Cells[i, j].IsAlive = cellsState[i][j];
                        }
                        else
                        {
                            Cells[i, j].IsAlive = false;
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < Columns; i++)
                {
                    for (int j = 0; j < Rows; j++)
                    {
                        Cells[i, j].IsAlive = cellsState[i][j];
                    }
                }
            }
        }
        readonly Random rand = new Random();
        public void Randomize(double liveDensity)
        {
            foreach (var cell in Cells)
                cell.IsAlive = rand.NextDouble() < liveDensity;
        }

        public int GetAliveCount() => Cells.Cast<Cell>().Count(x => x.IsAlive);
        public int GetElementsCount()
        {
            for (int i = 0; i < Columns; i++)
                for (int j = 0; j < Rows; j++)
                    Cells[i, j].isInCombination = false;

            int count = 0;
            for (int i = 0; i < Columns; i++)
            {
                for (int j = 0; j < Rows; j++)
                {
                    if (Cells[i, j].IsAlive && !Cells[i, j].isInCombination)
                    {
                        MakeGroup(i, j);
                        count++;
                    }
                }
            }

            return count;
        }
        public void MakeGroup(int i, int j)
        {
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    int ni = (i + x % Columns + Columns) % Columns;
                    int nj = (j + y % Rows + Rows) % Rows;

                    if (Cells[ni, nj].IsAlive && !Cells[ni, nj].isInCombination)
                    {
                        Cells[ni, nj].isInCombination = true;
                        MakeGroup(ni, nj);
                    }
                }
            }
        }
        public bool findClass()
        {
            for (int i = 0; i < Columns; i++)
            {
                for (int j = 0; j < Rows; j++)
                {

                }
            }
            return false;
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
    }

    class Program
    {
        static Board board;
        static Config config;
        static private void Reset()
        {
            board = new Board(
                width: config.fieldWidth,
                height: config.fieldHeight,
                cellSize: config.cellSize,
                aliveChar: config.aliveChar,
                deadChar: config.deadChar,
                liveDensity: config.liveDensity
            );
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
                        Console.Write(board.AliveChar);
                    }
                    else
                    {
                        Console.Write(board.DeadChar);
                    }
                }
                Console.Write('\n');
            }
        }
        static void Main(string[] args)
        {
            string json = File.ReadAllText("../Data/config.json");
            config = JsonSerializer.Deserialize<Config>(json);
            int startsAmount = config.startsAmount; //количество запусков "игры в жизнь"

            int[] generationsAmount = new int[startsAmount]; //количество поколений для стабилизации            
            List<double> density = new();

            for (double i = 0.0; i < 1.0; i += 1.0 / startsAmount) 
                density.Add(i);

            for (int i = 0; i < startsAmount; i++) 
                generationsAmount[i] = Function(density[i]);

            var plot = new ScottPlot.Plot();

            var x = density.ToArray();
            plot.Add.Scatter(x, generationsAmount);

            plot.SavePng("../Data/plot.png", 600, 400);

            using StreamWriter writer = new("../Data/data.txt");
            writer.WriteLine("density\tgenerations");
            for (int i = 0; i < startsAmount; i++)
            {
                writer.WriteLine($"{density[i]:F2}\t{generationsAmount[i]}");
            }

            Console.WriteLine("Data has written to data.txt and plot.png (../Data/)");    
        }

        public static int Function(double? liveDensity)
        {
            if (liveDensity != null) config.liveDensity = (double)liveDensity;

            Patterns patterns = new();
            patterns.LoadPatterns(config.patternsPaths);

            List<int> lastBrosAmount = new(); // for stable states
            int generationsAmount = 0;

            Reset();
            while (!isStablePhase(lastBrosAmount))
            {
                generationsAmount++;
                board.Advance(); //если включать интерактивную часть это закомментить
                /*
                Console.Clear();
                Render();

                Console.WriteLine($"Elements count: {board.GetElementsCount()}");

                var found = patterns.PatternChecker(board.Cells);
                Console.WriteLine("Patterns: \n" + (found == null ? "No patterns found" :
                    string.Concat(found.Select(p => $"{p.Item1} count: {p.Item2}\t"))));

                board.Advance();
                Console.WriteLine("Press key to:\nContinue - Spacebar \t Save State - S \t Load State from file - L \t Exit - E");
                var key = Console.ReadKey();
                if (key.KeyChar == ' ') { }
                else if (key.KeyChar == 'S' || key.KeyChar == 's')
                {
                    board.SaveToJson();
                }
                else if (key.KeyChar == 'L' || key.KeyChar == 'l')
                {
                    Console.Write("\nEnter file path:\n");
                    board.LoadFromJson(Console.ReadLine().Trim());
                }
                else if (key.KeyChar == 'E' || key.KeyChar == 'e')
                {
                    break;
                }
                */
                lastBrosAmount.Add(board.GetAliveCount());
            }

            Console.Clear();
            return generationsAmount;
            //Console.WriteLine($"Generations amount: {generationsAmount}");
        }

        public static bool isStablePhase(List<int> lastStateCount) // количество живых в предыдущих состояниях
        {
            if (lastStateCount.Count < config.stableAmount || lastStateCount.Count < 1) return false;
            int start = lastStateCount.Count - config.stableAmount;
            for (int i = start; i < lastStateCount.Count - 1; i++)
            {
                if (lastStateCount[i] != lastStateCount[i + 1])
                {
                    return false;
                }
            }
            return true;
        }

        class Config
        {
            public int startsAmount { get; set; }
            public int fieldWidth { get; set; }
            public int fieldHeight { get; set; }
            public int cellSize { get; set; }
            public double liveDensity { get; set; }
            public char aliveChar { get; set; }
            public char deadChar { get; set; }
            public Dictionary<string, string> patternsPaths { get; set; } //<name, path>
            public int stableAmount { get; set; }
        }

        class Patterns
        {
            private Dictionary<string, List<List<bool>>> _patterns = new();
            public void LoadPatterns(Dictionary<string, string> patternsPaths)
            {
                foreach (var (name, path) in patternsPaths)
                {
                    _patterns.Add(name, patternMaker(path));
                }
            }
            private List<List<bool>> patternMaker(string filePath)
            {
                if (!File.Exists(filePath)) { Console.WriteLine("File not found"); return null; }

                string json = File.ReadAllText(filePath);
                List<List<bool>> pattern = JsonSerializer.Deserialize<List<List<bool>>>(json);

                return pattern;
            }

            private List<List<bool>> Transpose(List<List<bool>> pattern)
            {
                int rows = pattern.Count;
                int cols = pattern[0].Count;
                List<List<bool>> transposed = new();

                for (int col = 0; col < cols; col++)
                {
                    List<bool> rowRight = new();
                    for (int row = 0; row < rows; row++)
                    {
                        rowRight.Add(pattern[row][col]);
                    }
                    transposed.Add(rowRight);
                }
                return transposed;
            }

            private bool GetCell(Cell[,] cells, int col, int row)
            {
                int cols = cells.GetLength(0);
                int rows = cells.GetLength(1);
                return cells[(col % cols + cols) % cols, (row % rows + rows) % rows].IsAlive;
            }
            private int CountMatches(Cell[,] cells, List<List<bool>> pattern)
            {
                int cellCols = cells.GetLength(0);
                int cellRows = cells.GetLength(1);
                int patternCols = pattern[0].Count;
                int patternRows = pattern.Count;
                int count = 0;

                for (int startCol = 0; startCol < cellCols; startCol++)
                {
                    for (int startRow = 0; startRow < cellRows; startRow++)
                    {
                        bool match = true;
                        for (int col = 0; col < patternCols && match; col++)
                        {
                            for (int row = 0; row < patternRows && match; row++)
                            {
                                if (GetCell(cells, startCol + col, startRow + row) != pattern[row][col])
                                    match = false;
                            }
                        }
                        if (match) { count++; }
                    }
                }
                return count;
            }
            private bool PatternEquals(List<List<bool>> a, List<List<bool>> b)
            {
                if (a.Count != b.Count || a[0].Count != b[0].Count) return false;
                for (int i = 0; i < a.Count; i++)
                    for (int j = 0; j < a[0].Count; j++)
                        if (a[i][j] != b[i][j]) return false;
                return true;
            }

            public List<(string, int)>? PatternChecker(Cell[,] cells)
            {
                List<(string, int)> patternList = new();

                foreach (var pattern in _patterns)
                {
                    var transposed = Transpose(pattern.Value);
                    int count = CountMatches(cells, pattern.Value);

                    if (!PatternEquals(pattern.Value, transposed))
                        count += CountMatches(cells, transposed);

                    if (count > 0) { patternList.Add((pattern.Key, count)); }
                }

                return (patternList.Count > 0) ? patternList : null;
            }
        }
    }

}