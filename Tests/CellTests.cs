using Life;

namespace Tests
{
    public class CellTests
    {
        [Fact]
        public void Advance_AliveWith1Neighbors_Survives()
        {
            var neighbor1 = new Cell()
            {
                IsAlive = true
            };

            var cell = new Cell()
            {
                IsAlive = true
            };
            cell.Neighbors.Add(neighbor1);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        [Fact]
        public void Advance_AliveWith2Neighbors_Survives()
        {
            var neighbor1 = new Cell()
            {
                IsAlive = true
            };
            var neighbor2 = new Cell()
            {
                IsAlive = true
            };

            var cell = new Cell()
            {
                IsAlive = true
            };
            cell.Neighbors.Add(neighbor1);
            cell.Neighbors.Add(neighbor2);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        [Fact]
        public void Advance_AliveWith3Neighbors_Survives()
        {
            var neighbor1 = new Cell()
            {
                IsAlive = true
            };
            var neighbor2 = new Cell()
            {
                IsAlive = true
            };
            var neighbor3 = new Cell()
            {
                IsAlive = true
            };

            var cell = new Cell()
            {
                IsAlive = true
            };
            cell.Neighbors.Add(neighbor1);
            cell.Neighbors.Add(neighbor2);
            cell.Neighbors.Add(neighbor3);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        [Fact]
        public void Advance_AliveWith4Neighbors_Survives()
        {
            var neighbor1 = new Cell()
            {
                IsAlive = true
            };
            var neighbor2 = new Cell()
            {
                IsAlive = true
            };
            var neighbor3 = new Cell()
            {
                IsAlive = true
            };
            var neighbor4 = new Cell()
            {
                IsAlive = true
            };

            var cell = new Cell()
            {
                IsAlive = true
            };
            cell.Neighbors.Add(neighbor1);
            cell.Neighbors.Add(neighbor2);
            cell.Neighbors.Add(neighbor3);
            cell.Neighbors.Add(neighbor4);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        [Fact]
        public void Advance_DeadWith1Neighbors_StaysDead()
        {
            var neighbor1 = new Cell()
            {
                IsAlive = true
            };

            var cell = new Cell()
            {
                IsAlive = false
            };
            cell.Neighbors.Add(neighbor1);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        [Fact]
        public void Advance_DeadWith2Neighbors_StaysDead()
        {
            var neighbor1 = new Cell()
            {
                IsAlive = true
            };
            var neighbor2 = new Cell()
            {
                IsAlive = true
            };

            var cell = new Cell()
            {
                IsAlive = false
            };
            cell.Neighbors.Add(neighbor1);
            cell.Neighbors.Add(neighbor2);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        [Fact]
        public void Advance_DeadWith3Neighbors_BecomesAlive()
        {
            var neighbor1 = new Cell()
            {
                IsAlive = true
            };
            var neighbor2 = new Cell()
            {
                IsAlive = true
            };
            var neighbor3 = new Cell()
            {
                IsAlive = true
            };

            var cell = new Cell()
            {
                IsAlive = false
            };
            cell.Neighbors.Add(neighbor1);
            cell.Neighbors.Add(neighbor2);
            cell.Neighbors.Add(neighbor3);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        [Fact]
        public void Advance_DeadWith4Neighbors_StaysDead()
        {
            var neighbor1 = new Cell()
            {
                IsAlive = true
            };
            var neighbor2 = new Cell()
            {
                IsAlive = true
            };
            var neighbor3 = new Cell()
            {
                IsAlive = true
            };
            var neighbor4 = new Cell()
            {
                IsAlive = true
            };

            var cell = new Cell()
            {
                IsAlive = false
            };
            cell.Neighbors.Add(neighbor1);
            cell.Neighbors.Add(neighbor2);
            cell.Neighbors.Add(neighbor3);
            cell.Neighbors.Add(neighbor4);

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }
    }

    public class BoardTests
    {
        [Fact]
        public void Constructor_With0Dencity_AllCellsDead()
        {
            var board = new Board(100, 60, 1, 0);

            foreach (var cell in board.Cells)
            {
                Assert.False(cell.IsAlive);
            }
        }

        [Fact]
        public void Constructor_With1Dencity_AllCellsAlive()
        {
            var board = new Board(100, 60, 1, 1);

            foreach (var cell in board.Cells)
            {
                Assert.True(cell.IsAlive);
            }
        }

        [Fact]
        public void ConnectNeighbors_EachCellHas8Neighbors()
        {
            var board = new Board(100, 60, 1, 0);

            foreach (var cell in board.Cells)
            {
                Assert.Equal(8, cell.Neighbors.Count);
            }
        }

        [Fact]
        public void CountAliveCells_ReturnsCorrectValue()
        {
            var board = new Board(5, 5, 1, 0);

            board.Cells[0, 0].IsAlive = true;
            board.Cells[0, 1].IsAlive = true;
            board.Cells[0, 2].IsAlive = true;
            board.Cells[0, 3].IsAlive = true;
            board.Cells[0, 4].IsAlive = true;

            Assert.Equal(5, board.CountAliveCells());
        }

        [Fact]
        public void Load_LoadsBlockStructure()
        {
            var cells = new Cell[4, 4]
            {
                { new Cell() { IsAlive = true }, new Cell() { IsAlive = true }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = true }, new Cell() { IsAlive = true }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
            };
            var createdBoard = new Board(cells, 1);

            var loadedBoard = Board.Load("Structures/Block.txt");

            for (int row = 0; row < loadedBoard.Rows; row++)
            {
                for (int column = 0; row < loadedBoard.Columns; column++)
                {
                    Assert.Equal(createdBoard.Cells[column, row], loadedBoard.Cells[column, row]);
                }
            }
        }

        [Fact]
        public void Load_LoadsBlinkerStructure()
        {
            var cells = new Cell[4, 4]
            {
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = true }, new Cell() { IsAlive = true }, new Cell() { IsAlive = true }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
            };
            var createdBoard = new Board(cells, 1);

            var loadedBoard = Board.Load("Structures/Blinker.txt");

            for (int row = 0; row < loadedBoard.Rows; row++)
            {
                for (int column = 0; row < loadedBoard.Columns; column++)
                {
                    Assert.Equal(createdBoard.Cells[column, row], loadedBoard.Cells[column, row]);
                }
            }
        }

        [Fact]
        public void Advance_BlinkerStructure_Oscillates()
        {
            var cells = new Cell[4, 4]
            {
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = true }, new Cell() { IsAlive = true }, new Cell() { IsAlive = true }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
            };
            var board = new Board(cells, 1);

            Assert.True(board.Cells[1, 0].IsAlive);
            Assert.True(board.Cells[1, 1].IsAlive);
            Assert.True(board.Cells[1, 2].IsAlive);

            Assert.False(board.Cells[0, 1].IsAlive);
            Assert.False(board.Cells[2, 1].IsAlive);

            board.Advance();

            Assert.True(board.Cells[0, 1].IsAlive);
            Assert.True(board.Cells[1, 1].IsAlive);
            Assert.True(board.Cells[2, 1].IsAlive);

            Assert.False(board.Cells[1, 2].IsAlive);
            Assert.False(board.Cells[3, 2].IsAlive);
        }

        [Fact]
        public void Advance_BlockStructure_RemainsTheSame()
        {
            var cells = new Cell[3, 3]
            {
                { new Cell() { IsAlive = true }, new Cell() { IsAlive = true }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = true }, new Cell() { IsAlive = true }, new Cell() { IsAlive = false } },
                { new Cell() { IsAlive = false }, new Cell() { IsAlive = false }, new Cell() { IsAlive = false } },
            };
            var board = new Board(cells, 1);

            Assert.True(board.Cells[0, 0].IsAlive);
            Assert.True(board.Cells[0, 1].IsAlive);
            Assert.True(board.Cells[1, 0].IsAlive);
            Assert.True(board.Cells[1, 1].IsAlive);

            board.Advance();

            Assert.True(board.Cells[0, 0].IsAlive);
            Assert.True(board.Cells[0, 1].IsAlive);
            Assert.True(board.Cells[1, 0].IsAlive);
            Assert.True(board.Cells[1, 1].IsAlive);
        }
    }
}