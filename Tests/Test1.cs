using Microsoft.VisualStudio.TestTools.UnitTesting;
using cli_life;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.IO;

namespace Tests
{
    [TestClass]
    public class Test1
    {
        private Board ClearBoard(int w = 10, int h = 10) =>
            new Board(w, h, 1, 0);

        // тесты логику

        [TestMethod]
        public void CellShouldReviveWithThreeNeighbors()
        {
            var board = ClearBoard();
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[0, 2].IsAlive = true;

            board.Advance();
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
        }

        [TestMethod]
        public void LonelyCellShouldDie()
        {
            var board = ClearBoard();
            board.Cells[1, 1].IsAlive = true;
            board.Advance();
            Assert.IsFalse(board.Cells[1, 1].IsAlive);
        }

        [TestMethod]
        public void CellWithOneNeighborShouldDie()
        {
            var board = ClearBoard();
            board.Cells[1, 1].IsAlive = true;
            board.Cells[1, 2].IsAlive = true;
            board.Advance();
            Assert.IsFalse(board.Cells[1, 1].IsAlive);
        }

        [TestMethod]
        public void CellWithTwoNeighborsShouldSurvive()
        {
            var board = ClearBoard();
            board.Cells[1, 1].IsAlive = true;
            board.Cells[1, 0].IsAlive = true;
            board.Cells[1, 2].IsAlive = true;
            board.Advance();
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
        }

        [TestMethod]
        public void CellWithThreeNeighborsShouldSurvive()
        {
            var board = ClearBoard();
            board.Cells[1, 1].IsAlive = true;
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[0, 2].IsAlive = true;
            board.Advance();
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
        }

        [TestMethod]
        public void OvercrowdedCellShouldDie()
        {
            var board = ClearBoard();
            board.Cells[1, 1].IsAlive = true;
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[1, 0].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            board.Advance();
            Assert.IsFalse(board.Cells[1, 1].IsAlive);
        }

        [TestMethod]
        public void MaximumNeighborsShouldKillCell()
        {
            var board = ClearBoard();
            board.Cells[1, 1].IsAlive = true;
            foreach (var n in board.Cells[1, 1].neighbors) n.IsAlive = true;
            board.Advance();
            Assert.IsFalse(board.Cells[1, 1].IsAlive);
        }

        [TestMethod]
        public void GenerationCounterShouldIncrease()
        {
            var board = ClearBoard();
            Assert.AreEqual(0, board.Generation);
            board.Advance();
            Assert.AreEqual(1, board.Generation);
        }

        // тесты на границы

        [TestMethod]
        public void ToroidalBorderCheckHorizontal()
        {
            var board = ClearBoard(10, 10);
            var isNeighbor = board.Cells[0, 5].neighbors.Contains(board.Cells[9, 5]);
            Assert.IsTrue(isNeighbor);
        }

        [TestMethod]
        public void ToroidalBorderCheckVertical()
        {
            var board = ClearBoard(10, 10);
            var isNeighbor = board.Cells[5, 0].neighbors.Contains(board.Cells[5, 9]);
            Assert.IsTrue(isNeighbor);
        }

        [TestMethod]
        public void BoardDimensionsConstructorTest()
        {
            var board = new Board(30, 15, 1, 0);
            Assert.AreEqual(30, board.Columns);
            Assert.AreEqual(15, board.Rows);
        }

        [TestMethod]
        public void ZeroDensityShouldLeaveBoardEmpty()
        {
            var board = new Board(10, 10, 1, 0);
            int aliveCount = board.Cells.Cast<Cell>().Count(c => c.IsAlive);
            Assert.AreEqual(0, aliveCount);
        }

        // тесты функцию поиска фигур

        [TestMethod]
        public void ShouldRecognizeBlockFigure()
        {
            var b = ClearBoard();
            var pts = new List<Point> { new(1, 1), new(1, 2), new(2, 1), new(2, 2) };
            Assert.AreEqual("Блок", b.Classify(pts));
        }

        [TestMethod]
        public void ShouldRecognizeBeehiveFigure()
        {
            var b = ClearBoard();
            var pts = new List<Point> { new(1, 0), new(2, 0), new(0, 1), new(3, 1), new(1, 2), new(2, 2) };
            Assert.AreEqual("Улей", b.Classify(pts));
        }

        [TestMethod]
        public void ShouldRecognizeBoxFigure()
        {
            var b = ClearBoard();
            var pts = new List<Point> { new(1, 0), new(0, 1), new(2, 1), new(1, 2) };
            Assert.AreEqual("Ящик", b.Classify(pts));
        }

        [TestMethod]
        public void UnkownShapeShouldReturnDefaultName()
        {
            var b = ClearBoard();
            var pts = new List<Point> { new(5, 5) };
            Assert.AreEqual("Другие формы", b.Classify(pts));
        }

        // тесты для сохранения и настроек

        [TestMethod]
        public void FileLoadingTestWithStarSymbols()
        {
            var b = ClearBoard(3, 3);
            string testFile = "unit_test_grid.txt";
            File.WriteAllText(testFile, "***\n000\n000");

            b.LoadFromFile(testFile);
            File.Delete(testFile);

            Assert.IsTrue(b.Cells[0, 0].IsAlive);
            Assert.IsTrue(b.Cells[2, 0].IsAlive);
        }

        [TestMethod]
        public void SaveMethodShouldCreateDirectory()
        {
            var b = ClearBoard(5, 5);
            try
            {
                b.SaveToFile("test_run");
                Console.WriteLine("Сохранилось успешно");
            }
            catch (Exception ex)
            {
                Assert.Fail("Сохранилось не успешно: " + ex.Message);
            }
        }

        [TestMethod]
        public void CheckSettingsJsonFormat()
        {
            var settings = new Settings { Width = 120, Height = 60 };
            string json = System.Text.Json.JsonSerializer.Serialize(settings);
            Assert.IsTrue(json.Contains("120") && json.Contains("60"));
        }

        [TestMethod]
        public void StatisticsShouldReturnCorrectCount()
        {
            var b = ClearBoard();
            b.Cells[1, 1].IsAlive = b.Cells[1, 2].IsAlive = b.Cells[2, 1].IsAlive = b.Cells[2, 2].IsAlive = true;

            var stats = b.GetStatistics();
            Assert.IsTrue(stats.ContainsKey("Блок") && stats["Блок"] == 1);
        }
    }
}