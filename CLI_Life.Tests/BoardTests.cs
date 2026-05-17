using Microsoft.VisualStudio.TestTools.UnitTesting;
using cli_life;
using System.IO;

namespace CLI_Life.Tests
{
    [TestClass]
    public class BoardTests
    {
        // --- 1. Проверка правила "живая клетка с 2 соседями остаётся живой"
        [TestMethod]
        public void AliveCellWithTwoNeighborsStaysAlive()
        {
            Board board = new Board(3, 3, 1, 0);
            board.Cells[1, 1].IsAlive = true;
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;

            board.Advance();
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
        }

        // --- 2. Проверка "живая клетка с <2 соседей умирает"
        [TestMethod]
        public void AliveCellWithOneNeighborDies()
        {
            Board board = new Board(3, 3, 1, 0);
            board.Cells[1, 1].IsAlive = true;
            board.Cells[0, 0].IsAlive = true;

            board.Advance();
            Assert.IsFalse(board.Cells[1, 1].IsAlive);
        }

        // --- 3. Проверка "живая клетка с >3 соседями умирает"
        [TestMethod]
        public void AliveCellWithFourNeighborsDies()
        {
            Board board = new Board(3, 3, 1, 0);
            board.Cells[1, 1].IsAlive = true;
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[1, 0].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;

            board.Advance();
            Assert.IsFalse(board.Cells[1, 1].IsAlive);
        }

        // --- 4. Проверка "мёртвая клетка с 3 соседями оживает"
        [TestMethod]
        public void DeadCellWithThreeNeighborsBecomesAlive()
        {
            Board board = new Board(3, 3, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[1, 0].IsAlive = true;

            board.Advance();
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
        }

        // --- 5. Проверка подсчета живых клеток
        [TestMethod]
        public void CountAliveCellsTest()
        {
            Board board = new Board(3, 3, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[1, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;

            Assert.AreEqual(3, board.CountAliveCells());
        }

        // --- 6. Проверка сохранения и загрузки состояния
        [TestMethod]
        public void SaveAndLoadStateTest()
        {
            Board board = new Board(3, 3, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            string filename = "test_save.txt";
            board.SaveState(filename);

            Board board2 = new Board(3, 3, 1, 0);
            board2.LoadState(filename);

            Assert.IsTrue(board2.Cells[0, 0].IsAlive);
            File.Delete(filename);
        }

        // --- 7. Проверка загрузки фигуры из файла
        [TestMethod]
        public void LoadFigureFromFileTest()
        {
            string filename = "test_figure.txt";
            File.WriteAllText(filename, "01\n11");

            Board board = new Board(3, 3, 1, 0);
            board.LoadFigureFromFile(filename, 0, 0);

            Assert.IsFalse(board.Cells[0, 0].IsAlive);
            Assert.IsTrue(board.Cells[1, 0].IsAlive);
            Assert.IsTrue(board.Cells[0, 1].IsAlive);
            Assert.IsTrue(board.Cells[1, 1].IsAlive);

            File.Delete(filename);
        }

        // --- 8. Проверка стабильной фигуры (блок)
        [TestMethod]
        public void BlockIsStable()
        {
            Board board = new Board(4, 4, 1, 0);
            board.Cells[1, 1].IsAlive = true;
            board.Cells[1, 2].IsAlive = true;
            board.Cells[2, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;

            board.Advance();
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
            Assert.IsTrue(board.Cells[1, 2].IsAlive);
            Assert.IsTrue(board.Cells[2, 1].IsAlive);
            Assert.IsTrue(board.Cells[2, 2].IsAlive);
        }

        // --- 9. Проверка случайного заполнения
        [TestMethod]
        public void RandomizeSetsSomeCellsAlive()
        {
            Board board = new Board(10, 10, 1, 0.5);
            int alive = board.CountAliveCells();
            Assert.IsTrue(alive > 0);
        }

        // --- 10. Проверка Advance не изменяет размер поля
        [TestMethod]
        public void AdvanceDoesNotChangeSize()
        {
            Board board = new Board(5, 5, 1, 0.3);
            int rows = board.Rows;
            int cols = board.Columns;

            board.Advance();

            Assert.AreEqual(rows, board.Rows);
            Assert.AreEqual(cols, board.Columns);
        }

        // --- 11. Проверка верхнего левого угла при Advance
        [TestMethod]
        public void CornerCellUpdate()
        {
            Board board = new Board(3, 3, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[1, 0].IsAlive = true;

            board.Advance();
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
        }

        // --- 12. Проверка правого нижнего угла при Advance
        [TestMethod]
        public void BottomRightCornerUpdate()
        {
            Board board = new Board(3, 3, 1, 0);
            board.Cells[2, 2].IsAlive = true;
            board.Cells[1, 2].IsAlive = true;
            board.Cells[2, 1].IsAlive = true;

            board.Advance();
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
        }

        // --- 13. Проверка симметричности соседей
        [TestMethod]
        public void NeighborCountSymmetry()
        {
            Board board = new Board(3, 3, 1, 0);
            Assert.AreEqual(8, board.Cells[1, 1].neighbors.Count);
        }

        // --- 14. Проверка, что поле пустое после Randomize с плотностью 0
        [TestMethod]
        public void RandomizeZeroDensity()
        {
            Board board = new Board(5, 5, 1, 0);
            Assert.AreEqual(0, board.CountAliveCells());
        }

        // --- 15. Проверка, что поле полностью заполнено при плотности 1
        [TestMethod]
        public void RandomizeFullDensity()
        {
            Board board = new Board(5, 5, 1, 1.0);
            Assert.AreEqual(25, board.CountAliveCells());
        }
    }
}
