using Xunit;
using cli_life;

namespace Life.Tests
{
    public class LifeTests
    {
        [Fact]
        public void EmptyBoard_ShouldHaveZeroAlive()
        {
            var board = new Board(10, 10, 1, 0.0);
            Assert.Equal(0, board.CountAlive());
        }

        [Fact]
        public void FullBoard_ShouldHaveAllAlive()
        {
            var board = new Board(10, 10, 1, 1.0);
            Assert.Equal(100, board.CountAlive());
        }

        [Fact]
        public void CellDies_FromUnderpopulation()
        {
            var board = new Board(3, 3, 1, 0.0);
            board.Cells[1,1].IsAlive = true;

            board.Advance();

            Assert.False(board.Cells[1,1].IsAlive);
        }

        [Fact]
        public void CellSurvives_WithTwoNeighbors()
        {
            var board = new Board(3, 3, 1, 0.0);

            board.Cells[1,1].IsAlive = true;
            board.Cells[0,1].IsAlive = true;
            board.Cells[2,1].IsAlive = true;

            board.Advance();

            Assert.True(board.Cells[1,1].IsAlive);
        }

        [Fact]
        public void CellSurvives_WithThreeNeighbors()
        {
            var board = new Board(3, 3, 1, 0.0);

            board.Cells[1,1].IsAlive = true;
            board.Cells[0,1].IsAlive = true;
            board.Cells[2,1].IsAlive = true;
            board.Cells[1,0].IsAlive = true;

            board.Advance();

            Assert.True(board.Cells[1,1].IsAlive);
        }

        [Fact]
        public void CellDies_FromOverpopulation()
        {
            var board = new Board(3, 3, 1, 0.0);

            board.Cells[1,1].IsAlive = true;

            board.Cells[0,1].IsAlive = true;
            board.Cells[2,1].IsAlive = true;
            board.Cells[1,0].IsAlive = true;
            board.Cells[1,2].IsAlive = true;

            board.Advance();

            Assert.False(board.Cells[1,1].IsAlive);
        }

        [Fact]
        public void DeadCellBecomesAlive_WithThreeNeighbors()
        {
            var board = new Board(3, 3, 1, 0.0);

            board.Cells[0,1].IsAlive = true;
            board.Cells[2,1].IsAlive = true;
            board.Cells[1,0].IsAlive = true;

            board.Advance();

            Assert.True(board.Cells[1,1].IsAlive);
        }

        [Fact]
        public void DeadCellStaysDead_WithTwoNeighbors()
        {
            var board = new Board(3, 3, 1, 0.0);

            board.Cells[0,1].IsAlive = true;
            board.Cells[2,1].IsAlive = true;

            board.Advance();

            Assert.False(board.Cells[1,1].IsAlive);
        }

        [Fact]
        public void Block_ShouldStayStable()
        {
            var board = new Board(4, 4, 1, 0.0);

            board.Cells[1,1].IsAlive = true;
            board.Cells[1,2].IsAlive = true;
            board.Cells[2,1].IsAlive = true;
            board.Cells[2,2].IsAlive = true;

            board.Advance();

            Assert.True(board.Cells[1,1].IsAlive);
            Assert.True(board.Cells[2,2].IsAlive);
        }

        [Fact]
        public void Blinker_ShouldOscillate()
        {
            var board = new Board(5, 5, 1, 0.0);

            board.Cells[2,1].IsAlive = true;
            board.Cells[2,2].IsAlive = true;
            board.Cells[2,3].IsAlive = true;

            board.Advance();

            Assert.True(board.Cells[1,2].IsAlive);
            Assert.True(board.Cells[2,2].IsAlive);
            Assert.True(board.Cells[3,2].IsAlive);
        }

        [Fact]
        public void RandomBoard_ShouldChange()
        {
            var board = new Board(10, 10, 1, 0.5);
            int before = board.CountAlive();

            board.Advance();

            int after = board.CountAlive();

            Assert.NotEqual(before, after);
        }

        [Fact]
        public void Board_Size_IsCorrect()
        {
            var board = new Board(20, 10, 1, 0.0);

            Assert.Equal(20, board.Columns);
            Assert.Equal(10, board.Rows);
        }

        [Fact]
        public void SaveAndLoad_ShouldRestoreState()
        {
            var board = new Board(5, 5, 1, 0.0);

            board.Cells[2,2].IsAlive = true;
            board.SaveToFile("test.txt");

            var newBoard = new Board(5, 5, 1, 0.0);
            newBoard.LoadFromFile("test.txt");

            Assert.True(newBoard.Cells[2,2].IsAlive);
        }

        [Fact]
        public void MultipleSteps_ShouldNotCrash()
        {
            var board = new Board(10, 10, 1, 0.3);

            for (int i = 0; i < 50; i++)
                board.Advance();

            Assert.True(true);
        }

        [Fact]
        public void NeighborsCount_ShouldBeEight()
        {
            var board = new Board(5, 5, 1, 0.0);

            var cell = board.Cells[2,2];

            Assert.Equal(8, cell.neighbors.Count);
        }
    }
}
