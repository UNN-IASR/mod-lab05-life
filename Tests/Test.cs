using Microsoft.VisualStudio.TestTools.UnitTesting;
using cli_life;
using System.Collections.Generic;
using System.IO;

namespace Life.Tests
{
    [TestClass]
    public class CellTests
    {
        [TestMethod]
        public void Cell_DefaultIsAlive_False()
        {
            var cell = new Cell();
            Assert.IsFalse(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_LiveCellWith2Neighbors_Survives()
        {
            var cell = new Cell { IsAlive = true };
            for (int i = 0; i < 2; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 6; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsTrue(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_LiveCellWith3Neighbors_Survives()
        {
            var cell = new Cell { IsAlive = true };
            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 5; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsTrue(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_LiveCellWith1Neighbor_Dies()
        {
            var cell = new Cell { IsAlive = true };
            cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 7; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsFalse(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_LiveCellWith4Neighbors_Dies()
        {
            var cell = new Cell { IsAlive = true };
            for (int i = 0; i < 4; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 4; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsFalse(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_DeadCellWith3Neighbors_BecomesAlive()
        {
            var cell = new Cell { IsAlive = false };
            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 5; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsTrue(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_DeadCellWith2Neighbors_StaysDead()
        {
            var cell = new Cell { IsAlive = false };
            for (int i = 0; i < 2; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 6; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsFalse(cell.IsAlive);
        }

        [TestMethod]
        public void Cell_LiveCellWith0Neighbors_Dies()
        {
            var cell = new Cell { IsAlive = true };
            for (int i = 0; i < 8; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.IsFalse(cell.IsAlive);
        }
    }

    [TestClass]
    public class BoardTests
    {
        private Board CreateBoard(double density = 0)
        {
            return new Board(10, 10, 1, '#', '-', density);
        }

        [TestMethod]
        public void Board_Dimensions_Correct()
        {
            var board = CreateBoard();
            Assert.AreEqual(10, board.Columns);
            Assert.AreEqual(10, board.Rows);
        }

        [TestMethod]
        public void Board_ZeroDensity_NoAliveCells()
        {
            var board = CreateBoard(0);
            Assert.AreEqual(0, board.GetAliveCount());
        }

        [TestMethod]
        public void Board_FullDensity_AllCellsAlive()
        {
            var board = CreateBoard(1.0);
            Assert.AreEqual(100, board.GetAliveCount());
        }

        [TestMethod]
        public void Board_GetElementsCount_EmptyBoard_Zero()
        {
            var board = CreateBoard(0);
            Assert.AreEqual(0, board.GetElementsCount());
        }

        [TestMethod]
        public void Board_Advance_EmptyBoard_StaysEmpty()
        {
            var board = CreateBoard(0);
            board.Advance();
            Assert.AreEqual(0, board.GetAliveCount());
        }

        [TestMethod]
        public void Board_Advance_FullBoard_CellsDie()
        {
            var board = CreateBoard(1.0);
            board.Advance();
            Assert.AreEqual(0, board.GetAliveCount());
        }

        [TestMethod]
        public void Board_GetElementsCount_SingleCell_ReturnsOne()
        {
            var board = CreateBoard(0);
            board.Cells[5, 5].IsAlive = true;
            Assert.AreEqual(1, board.GetElementsCount());
        }

        [TestMethod]
        public void Board_GetElementsCount_TwoSeparateGroups_ReturnsTwo()
        {
            var board = CreateBoard(0);
            board.Cells[2, 2].IsAlive = true;
            board.Cells[9, 9].IsAlive = true;
            Assert.AreEqual(2, board.GetElementsCount());
        }

        [TestMethod]
        public void Board_GetElementsCount_AdjacentCells_ReturnsOne()
        {
            var board = CreateBoard(0);
            board.Cells[5, 5].IsAlive = true;
            board.Cells[5, 6].IsAlive = true;
            board.Cells[5, 7].IsAlive = true;
            Assert.AreEqual(1, board.GetElementsCount());
        }

        [TestMethod]
        public void Board_Randomize_ChangesAliveCount()
        {
            var board = CreateBoard(0);
            board.Randomize(1.0);
            Assert.AreEqual(100, board.GetAliveCount());
        }

        [TestMethod]
        public void Board_GetAliveCount_AfterRandomize_InRange()
        {
            var board = CreateBoard(0.5);
            int alive = board.GetAliveCount();
            Assert.IsTrue(alive >= 0 && alive <= 100);
        }

        [TestMethod]
        public void Board_Block_IsStable()
        {
            // блок — стабильная фигура, не меняется
            var board = CreateBoard(0);
            board.Cells[1, 1].IsAlive = true;
            board.Cells[1, 2].IsAlive = true;
            board.Cells[2, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;

            int before = board.GetAliveCount();
            board.Advance();
            int after = board.GetAliveCount();

            Assert.AreEqual(before, after);
        }

        [TestMethod]
        public void Board_Blinker_OscillatesPeriod2()
        {
            // blinker — осциллятор с периодом 2
            var board = CreateBoard(0);
            board.Cells[5, 4].IsAlive = true;
            board.Cells[5, 5].IsAlive = true;
            board.Cells[5, 6].IsAlive = true;

            int before = board.GetAliveCount();
            board.Advance();
            board.Advance();
            int after = board.GetAliveCount();

            Assert.AreEqual(before, after);
        }

        [TestMethod]
        public void Board_GetElementsCount_CalledTwice_SameResult()
        {
            var board = CreateBoard(0.3);
            int first = board.GetElementsCount();
            int second = board.GetElementsCount();
            Assert.AreEqual(first, second);
        }
    }

    [TestClass]
    public class DataFileTests
    {
        private static string dataPath = "../../../../Data/data.txt";

        [TestMethod]
        public void DataFile_Exists()
        {
            Assert.IsTrue(File.Exists(dataPath), "data.txt не найден");
        }

        [TestMethod]
        public void DataFile_NotEmpty()
        {
            Assert.IsTrue(new FileInfo(dataPath).Length > 0, "data.txt пустой");
        }

        [TestMethod]
        public void DataFile_HasHeader()
        {
            var lines = File.ReadAllLines(dataPath);
            Assert.AreEqual("density\tgenerations", lines[0]);
        }

        [TestMethod]
        public void DataFile_HasMoreThanOneRow()
        {
            var lines = File.ReadAllLines(dataPath);
            Assert.IsTrue(lines.Length > 1, "data.txt содержит только заголовок");
        }

        [TestMethod]
        public void DataFile_GenerationsPositive()
        {
            var lines = File.ReadAllLines(dataPath).Skip(1);
            foreach (var line in lines)
            {
                var parts = line.Split('\t');
                int generations = int.Parse(parts[1]);
                Assert.IsTrue(generations > 0, $"Количество поколений <= 0: {generations}");
            }
        }

        [TestMethod]
        public void DataFile_CorrectColumnCount()
        {
            var lines = File.ReadAllLines(dataPath).Skip(1);
            foreach (var line in lines)
            {
                var parts = line.Split('\t');
                Assert.AreEqual(2, parts.Length, $"Неверное количество столбцов в строке: {line}");
            }
        }
    }
}