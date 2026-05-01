using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using cli_life;

class TestRunner
{
    static int passed = 0;
    static int failed = 0;

    static void Assert(bool condition, string name)
    {
        if (condition) { Console.WriteLine($"  [PASS] {name}"); passed++; }
        else           { Console.WriteLine($"  [FAIL] {name}"); failed++; }
    }

    static void Run(string name, Action test)
    {
        try { test(); }
        catch (Exception ex) { Console.WriteLine($"  [FAIL] {name} — {ex.Message}"); failed++; }
    }

    static void Main()
    {
        Console.WriteLine("=== Life Tests ===\n");

        Run("Cell: default state is dead", () =>
        {
            var cell = new Cell();
            Assert(!cell.IsAlive, "Cell: default state is dead");
        });

        Run("Cell: dead cell with 3 live neighbors becomes alive", () =>
        {
            var cell = new Cell();
            cell.IsAlive = false;
            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            cell.DetermineNextLiveState();
            cell.Advance();
            Assert(cell.IsAlive, "Cell: dead cell with 3 live neighbors becomes alive");
        });

        Run("Cell: live cell with 2 neighbors survives", () =>
        {
            var cell = new Cell();
            cell.IsAlive = true;
            cell.neighbors.Add(new Cell { IsAlive = true });
            cell.neighbors.Add(new Cell { IsAlive = true });
            cell.DetermineNextLiveState();
            cell.Advance();
            Assert(cell.IsAlive, "Cell: live cell with 2 neighbors survives");
        });

        Run("Cell: live cell with 3 neighbors survives", () =>
        {
            var cell = new Cell();
            cell.IsAlive = true;
            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            cell.DetermineNextLiveState();
            cell.Advance();
            Assert(cell.IsAlive, "Cell: live cell with 3 neighbors survives");
        });

        Run("Cell: live cell with 1 neighbor dies", () =>
        {
            var cell = new Cell();
            cell.IsAlive = true;
            cell.neighbors.Add(new Cell { IsAlive = true });
            cell.DetermineNextLiveState();
            cell.Advance();
            Assert(!cell.IsAlive, "Cell: live cell with 1 neighbor dies");
        });

        Run("Cell: live cell with 4 neighbors dies", () =>
        {
            var cell = new Cell();
            cell.IsAlive = true;
            for (int i = 0; i < 4; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            cell.DetermineNextLiveState();
            cell.Advance();
            Assert(!cell.IsAlive, "Cell: live cell with 4 neighbors dies");
        });

        Run("Cell: dead cell with 2 neighbors stays dead", () =>
        {
            var cell = new Cell();
            cell.IsAlive = false;
            cell.neighbors.Add(new Cell { IsAlive = true });
            cell.neighbors.Add(new Cell { IsAlive = true });
            cell.DetermineNextLiveState();
            cell.Advance();
            Assert(!cell.IsAlive, "Cell: dead cell with 2 neighbors stays dead");
        });

        Run("Board: dimensions are correct", () =>
        {
            var board = new Board(50, 20, 1, 0.0);
            Assert(board.Columns == 50 && board.Rows == 20, "Board: dimensions are correct");
        });

        Run("Board: density 0 produces empty board", () =>
        {
            var board = new Board(50, 20, 1, 0.0);
            Assert(board.CountAlive() == 0, "Board: density 0 produces empty board");
        });

        Run("Board: density 1 fills board fully", () =>
        {
            var board = new Board(50, 20, 1, 1.0);
            Assert(board.CountAlive() == 50 * 20, "Board: density 1 fills board fully");
        });

        Run("Board: CountAlive matches manual count", () =>
        {
            var board = new Board(10, 10, 1, 0.0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[1, 1].IsAlive = true;
            Assert(board.CountAlive() == 2, "Board: CountAlive matches manual count");
        });

        Run("Board: isolated cells are separate groups", () =>
        {
            var board = new Board(10, 10, 1, 0.0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[5, 5].IsAlive = true;
            var combos = board.GetCombinations();
            Assert(combos.Count == 2, "Board: isolated cells are separate groups");
        });

        Run("Board: adjacent cells form one group", () =>
        {
            var board = new Board(10, 10, 1, 0.0);
            board.Cells[2, 2].IsAlive = true;
            board.Cells[3, 2].IsAlive = true;
            board.Cells[4, 2].IsAlive = true;
            var combos = board.GetCombinations();
            Assert(combos.Count == 1, "Board: adjacent cells form one group");
        });

        Run("Board: SaveState and LoadState roundtrip", () =>
        {
            var board = new Board(10, 10, 1, 0.0);
            board.Cells[1, 2].IsAlive = true;
            board.Cells[3, 4].IsAlive = true;
            string tmp = Path.GetTempFileName();
            board.SaveState(tmp);
            var loaded = Board.LoadState(tmp);
            File.Delete(tmp);
            Assert(loaded.Cells[1, 2].IsAlive && loaded.Cells[3, 4].IsAlive && !loaded.Cells[0, 0].IsAlive,
                "Board: SaveState and LoadState roundtrip");
        });

        Run("Board: LoadState preserves board size", () =>
        {
            var board = new Board(20, 15, 1, 0.0);
            string tmp = Path.GetTempFileName();
            board.SaveState(tmp);
            var loaded = Board.LoadState(tmp);
            File.Delete(tmp);
            Assert(loaded.Columns == 20 && loaded.Rows == 15, "Board: LoadState preserves board size");
        });

        Run("Classify: Block recognized", () =>
        {
            var block = new List<(int, int)> { (0,0),(1,0),(0,1),(1,1) };
            Assert(Board.ClassifyCombination(block) == "Block", "Classify: Block recognized");
        });

        Run("Classify: Tub recognized", () =>
        {
            var tub = new List<(int, int)> { (1,0),(0,1),(2,1),(1,2) };
            Assert(Board.ClassifyCombination(tub) == "Tub", "Classify: Tub recognized");
        });

        Run("Classify: unknown shape returns null", () =>
        {
            var shape = new List<(int, int)> { (0,0),(1,0),(2,0),(3,0),(4,0) };
            Assert(Board.ClassifyCombination(shape) == null, "Classify: unknown shape returns null");
        });

        Run("Settings: default values are sane", () =>
        {
            var s = new Settings();
            Assert(s.Width > 0 && s.Height > 0 && s.CellSize > 0, "Settings: default values are sane");
        });

        Run("Settings: Save and Load roundtrip", () =>
        {
            var s = new Settings { Width = 80, Height = 40, Density = 0.3, DelayMs = 500 };
            string tmp = Path.GetTempFileName();
            s.Save(tmp);
            var loaded = Settings.Load(tmp);
            File.Delete(tmp);
            Assert(loaded.Width == 80 && loaded.Height == 40 && Math.Abs(loaded.Density - 0.3) < 1e-9,
                "Settings: Save and Load roundtrip");
        });

        Run("Researcher: empty board stabilizes immediately", () =>
        {
            int gen = Researcher.GenerationsToStable(20, 20, 1, 0.0, windowSize: 3);
            Assert(gen <= 10, "Researcher: empty board stabilizes immediately");
        });

        Run("Researcher: RunExperiment returns entry for each density", () =>
        {
            double[] densities = { 0.1, 0.5, 0.9 };
            var result = Researcher.RunExperiment(densities, trials: 2, width: 20, height: 20);
            Assert(result.Count == 3, "Researcher: RunExperiment returns entry for each density");
        });

        Console.WriteLine($"\n=== Results: {passed} passed, {failed} failed ===");
        if (failed > 0) Environment.Exit(1);
    }
}
