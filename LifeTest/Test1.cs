using cli_ife;
namespace LifeTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[1,1].IsAlive = true;
            board.Advance();
            Assert.IsFalse(board.Cells[1, 1].IsAlive);
        }
        [TestMethod]
        public void TestMethod2()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[1, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            board.Cells[1, 3].IsAlive = true;
            board.Advance();
            Assert.IsTrue(board.Cells[2, 2].IsAlive);
            Assert.IsFalse(board.Cells[1, 1].IsAlive);
            Assert.IsFalse(board.Cells[1, 3].IsAlive);
            board.Advance();
            Assert.IsFalse(board.Cells[2, 2].IsAlive);
        }
        [TestMethod]
        public void TestMethod3()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[1, 0].IsAlive = true;
            board.Cells[2, 1].IsAlive = true;
            board.Cells[3, 0].IsAlive = true;
            board.Cells[2, 4].IsAlive = true;
            board.Advance();
            Assert.IsTrue(board.Cells[1, 0].IsAlive);
            Assert.IsTrue(board.Cells[2, 1].IsAlive);
            Assert.IsTrue(board.Cells[3, 0].IsAlive);
            Assert.IsTrue(board.Cells[2, 4].IsAlive);
        }
        [TestMethod]
        public void TestMethod4()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[2, 0].IsAlive = true;
            board.Cells[1, 1].IsAlive = true;
            board.Cells[2, 1].IsAlive = true;
            board.Cells[3, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            board.Advance();
            Assert.IsTrue(board.Cells[2, 0].IsAlive);
            Assert.IsTrue(board.Cells[1, 1].IsAlive);
            Assert.IsTrue(board.Cells[3, 1].IsAlive);
            Assert.IsTrue(board.Cells[2, 2].IsAlive);
            Assert.IsFalse(board.Cells[2, 1].IsAlive);
        }
        [TestMethod]
        public void TestMethod5()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[1, 0].IsAlive = true;
            board.Cells[2, 0].IsAlive = true;
            board.Cells[3, 0].IsAlive = true;
            board.Advance();
            Assert.IsTrue(board.Cells[2, 1].IsAlive);
        }
        [TestMethod]
        public void TestMethod6()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[1, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;

            string testFile = "test_save.txt";
            board.SaveToFile(testFile);

            Board loadedBoard = Board.LoadFile(testFile);
            Assert.AreEqual(board.CountAlive(), loadedBoard.CountAlive());

            File.Delete(testFile);
        }
        [TestMethod]
        public void TestMethod7()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Clear();
            Assert.AreEqual(0, board.CountAlive());
        }
        [TestMethod]
        public void TestMethod8()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[1, 0].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            Assert.AreEqual(4, board.CountAlive());
        }
        [TestMethod]
        public void TestMethod9()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[2, 0].IsAlive = true;
            board.Cells[1, 1].IsAlive = true;
            board.Cells[3, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            board.Cells[4, 4].IsAlive = true;
            board.Cells[4, 3].IsAlive = true;
            board.Cells[3, 4].IsAlive = true;
            var combos = board.FindCombinations();
            Assert.AreEqual(2, combos.Count);
        }
        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void TestMethod10()
        {
            Board.LoadFile("not_exist_file.txt");
        }
        [TestMethod]
        public void TestMethod11()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[2, 0].IsAlive = true;
            board.Cells[1, 1].IsAlive = true;
            board.Cells[3, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            var combos = board.FindCombinations();
            string result = board.ClassificationFigures(combos[0]);
            Assert.IsTrue(result.Contains("Ящик"));
        }
        [TestMethod]
        public void TestMethod12()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[0, 2].IsAlive = true;
            var combos = board.FindCombinations();
            string result = board.ClassificationFigures(combos[0]);
            Assert.IsTrue(result.Contains("Мигалка"));
        }
        [TestMethod]
        public void TestMethod13()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[1, 0].IsAlive = true;
            board.Cells[1, 1].IsAlive = true;
            var combos = board.FindCombinations();
            string result = board.ClassificationFigures(combos[0]);
            Assert.IsTrue(result.Contains("Блок"));
        }
        [TestMethod]
        public void TestMethod14()
        {
            Board board = new Board(10, 10, 1, 0);
            int cols = board.Columns;
            int rows = board.Rows;
            if (File.Exists("Patterns/block.txt"))
                board.LoadPattern("Patterns/block.txt", 5, 5);
            Assert.AreEqual(cols, board.Columns);
            Assert.AreEqual(rows, board.Rows);
        }
        [TestMethod]
        public void TestMethod15()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[1, 1].IsAlive = true;
            board.Cells[1, 2].IsAlive = true;
            board.Cells[2, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            var combos = board.FindCombinations();
            Assert.AreEqual(1, combos.Count);
            Assert.AreEqual(4, combos[0].Count);
        }
        [TestMethod]
        public void TestMethod16()
        {
            Board board = new Board(10, 10, 1, 0);
            var combos = board.FindCombinations();
            Assert.AreEqual(0, combos.Count);
        }
        [TestMethod]
        public void TestMethod17()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[1, 2].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            board.Cells[3, 2].IsAlive = true;
            board.Advance();
            Assert.IsTrue(board.Cells[2, 1].IsAlive);
            Assert.IsTrue(board.Cells[2, 2].IsAlive);
            Assert.IsTrue(board.Cells[2, 3].IsAlive);
            Assert.IsFalse(board.Cells[1, 2].IsAlive);
            Assert.IsFalse(board.Cells[3, 2].IsAlive);
        }
        [TestMethod]
        public void TestMethod18()
        {
            Board board = new Board(5, 5, 1, 0);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;
            board.Advance();
            Assert.IsFalse(board.Cells[0, 0].IsAlive);
            Assert.IsFalse(board.Cells[2, 2].IsAlive);
        }
    }
}
