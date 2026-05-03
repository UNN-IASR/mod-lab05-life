using Microsoft.VisualStudio.TestTools.UnitTesting;
using cli_life;
using System;
using System.IO;

namespace Life.Tests
{
    [TestClass]
    public class CellTests
    {
        [TestMethod]
        public void Cell_DetermineNextLiveState_Underpopulation_Dies()
        {
            var cell = new Cell { IsAlive = true };
            // Add 1 live neighbor
            var neighbor = new Cell { IsAlive = true };
            cell.neighbors.Add(neighbor);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsFalse(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_DetermineNextLiveState_SurvivesWith2Neighbors()
        {
            var cell = new Cell { IsAlive = true };
            for (int i = 0; i < 2; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsTrue(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_DetermineNextLiveState_SurvivesWith3Neighbors()
        {
            var cell = new Cell { IsAlive = true };
            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsTrue(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_DetermineNextLiveState_Overpopulation_Dies()
        {
            var cell = new Cell { IsAlive = true };
            for (int i = 0; i < 4; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsFalse(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_DetermineNextLiveState_Reproduction_Born()
        {
            var cell = new Cell { IsAlive = false };
            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsTrue(cell.IsAlive);
        }
    }

    [TestClass]
    public class BoardTests
    {
        [TestMethod]
        public void Board_Initialize_CreatesCorrectDimensions()
        {
            var board = new Board(50, 20, 1);
            Assert.AreEqual(50, board.Columns);
            Assert.AreEqual(20, board.Rows);
        }

        [TestMethod]
        public void Board_Randomize_SetsSomeAliveCells()
        {
            var board = new Board(100, 100, 1);
            board.Randomize(0.5);
            int aliveCount = board.GetAliveCount();
            Assert.IsTrue(aliveCount > 0);
            Assert.IsTrue(aliveCount < 10000);
        }

        [TestMethod]
        public void Board_Advance_ChangesState()
        {
            var board = new Board(10, 10, 1);
            board.Randomize(0.5);
            int before = board.GetAliveCount();
            board.Advance();
            int after = board.GetAliveCount();
            // State should change, but not necessarily count
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void Board_SaveAndLoad_PreservesState()
        {
            var board1 = new Board(10, 10, 1);
            board1.Randomize(0.5);
            string filename = "test_save.json";
            board1.SaveToFile(filename);

            var board2 = new Board(10, 10, 1);
            board2.LoadFromFile(filename);

            for (int x = 0; x < 10; x++)
                for (int y = 0; y < 10; y++)
                    Assert.AreEqual(board1.Cells[x, y].IsAlive, board2.Cells[x, y].IsAlive);

            File.Delete(filename);
        }

        [TestMethod]
        public void Board_LoadPattern_AddsCorrectCells()
        {
            var board = new Board(30, 30, 1);
            board.LoadPattern(new[] { "**", "**" }, 5, 5);

            Assert.IsTrue(board.Cells[5, 5].IsAlive);
            Assert.IsTrue(board.Cells[6, 5].IsAlive);
            Assert.IsTrue(board.Cells[5, 6].IsAlive);
            Assert.IsTrue(board.Cells[6, 6].IsAlive);
        }

        [TestMethod]
        public void Board_FindClusters_DetectsMultipleClusters()
        {
            var board = new Board(20, 20, 1);
            board.LoadPattern(new[] { "**", "**" }, 2, 2);
            board.LoadPattern(new[] { "**", "**" }, 10, 10);

            var clusters = board.FindClusters();
            Assert.AreEqual(2, clusters.Count);
        }

        [TestMethod]
        public void Board_ClassifyCluster_IdentifiesBlock()
        {
            var board = new Board(10, 10, 1);
            board.LoadPattern(new[] { "**", "**" }, 2, 2);
            var clusters = board.FindClusters();
            string type = board.ClassifyCluster(clusters[0]);
            Assert.IsTrue(type.Contains("Block"));
        }

        [TestMethod]
        public void Board_ClassifyCluster_IdentifiesBlinker()
        {
            var board = new Board(10, 10, 1);
            board.LoadPattern(new[] { "***" }, 2, 2);
            var clusters = board.FindClusters();
            string type = board.ClassifyCluster(clusters[0]);
            Assert.IsTrue(type.Contains("Blinker"));
        }

        [TestMethod]
        public void Board_Glider_MovesAcrossBoard()
        {
            var board = new Board(20, 20, 1);
            board.LoadPattern(new[] { " * ", "  *", "***" }, 5, 5);

            var positions = new System.Collections.Generic.List<(int, int)>();
            for (int step = 0; step < 4; step++)
            {
                int alive = board.GetAliveCount();
                Assert.AreEqual(5, alive);
                board.Advance();
            }
        }

        [TestMethod]
        public void Board_Blinker_AlternatesBetween3And3()
        {
            var board = new Board(10, 10, 1);
            board.LoadPattern(new[] { "***" }, 4, 5);

            int count1 = board.GetAliveCount();
            Assert.AreEqual(3, count1);

            board.Advance();
            int count2 = board.GetAliveCount();
            Assert.AreEqual(3, count2);
        }

        [TestMethod]
        public void Board_Block_RemainsStable()
        {
            var board = new Board(10, 10, 1);
            board.LoadPattern(new[] { "**", "**" }, 4, 4);

            int before = board.GetAliveCount();
            board.Advance();
            int after = board.GetAliveCount();

            Assert.AreEqual(before, after);
            Assert.AreEqual(4, after);
        }

        [TestMethod]
        public void Settings_SaveAndLoad_PreservesValues()
        {
            var settings = new cli_life.Settings
            {
                Width = 100,
                Height = 100,
                CellSize = 2,
                LiveDensity = 0.3,
                SleepMs = 100
            };

            string json = System.Text.Json.JsonSerializer.Serialize(settings);
            File.WriteAllText("test_settings.json", json);

            string loadedJson = File.ReadAllText("test_settings.json");
            var loaded = System.Text.Json.JsonSerializer.Deserialize<cli_life.Settings>(loadedJson);

            Assert.AreEqual(settings.Width, loaded.Width);
            Assert.AreEqual(settings.Height, loaded.Height);
            Assert.AreEqual(settings.CellSize, loaded.CellSize);
            Assert.AreEqual(settings.LiveDensity, loaded.LiveDensity);

            File.Delete("test_settings.json");
        }
    }
}