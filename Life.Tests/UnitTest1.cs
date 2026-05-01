using cli_life;

namespace Life.Tests;

public class UnitTest1
{
    [Fact]
    public void CellWithoutLifeNeighbors()
    {
        var cell = new Cell { IsAlive = true };
        var neighbors = new List<Cell>();
        for (int i = 0; i < 8; i++)
        {
            neighbors.Add(new Cell { IsAlive = false });
        }
        cell.neighbors.AddRange(neighbors);
        cell.DetermineNextLiveState();
        cell.Advance();
        Assert.False(cell.IsAlive);
    }
    [Fact]
    public void CellWithOneLifeNeighbor()
    {
        var cell = new Cell { IsAlive = true };
        var neighbors = new List<Cell>();
        for (int i = 0; i < 8; i++)
        {
            neighbors.Add(new Cell { IsAlive = false });
        }
        neighbors[0].IsAlive = true;
        cell.neighbors.AddRange(neighbors);
        cell.DetermineNextLiveState();
        cell.Advance();
        Assert.False(cell.IsAlive);
    }
    [Fact]
    public void CellWithTwoLifeNeighbor()
    {
        var cell = new Cell { IsAlive = true };
        var neighbors = new List<Cell>();
        for (int i = 0; i < 8; i++)
        {
            neighbors.Add(new Cell { IsAlive = false });
        }
        neighbors[0].IsAlive = true;
        neighbors[1].IsAlive = true;
        cell.neighbors.AddRange(neighbors);
        cell.DetermineNextLiveState();
        cell.Advance();
        Assert.True(cell.IsAlive);
    }
    [Fact]
    public void CellWithThreeLifeNeighbor()
    {
        var cell = new Cell { IsAlive = true };
        var neighbors = new List<Cell>();
        for (int i = 0; i < 8; i++)
        {
            neighbors.Add(new Cell { IsAlive = false });
        }
        neighbors[0].IsAlive = true;
        neighbors[1].IsAlive = true;
        neighbors[3].IsAlive = true;
        cell.neighbors.AddRange(neighbors);
        cell.DetermineNextLiveState();
        cell.Advance();
        Assert.True(cell.IsAlive);
    }
    [Fact]
    public void CellWithFourLifeNeighbor()
    {
        var cell = new Cell { IsAlive = true };
        var neighbors = new List<Cell>();
        for (int i = 0; i < 8; i++)
        {
            neighbors.Add(new Cell { IsAlive = false });
        }
        neighbors[0].IsAlive = true;
        neighbors[1].IsAlive = true;
        neighbors[3].IsAlive = true;
        neighbors[4].IsAlive = true;
        cell.neighbors.AddRange(neighbors);
        cell.DetermineNextLiveState();
        cell.Advance();
        Assert.False(cell.IsAlive);
    }
    [Fact]
    public void CellBecomesAlive()
    {
        var cell = new Cell { IsAlive = false };
        var neighbors = new List<Cell>();
        for (int i = 0; i < 8; i++)
        {
            neighbors.Add(new Cell { IsAlive = false });
        }
        neighbors[0].IsAlive = true;
        neighbors[1].IsAlive = true;
        neighbors[3].IsAlive = true;
        cell.neighbors.AddRange(neighbors);
        cell.DetermineNextLiveState();
        cell.Advance();
        Assert.True(cell.IsAlive);
    }
    [Fact]
    public void CellRemainsDeadWithTwoNeighbor()
    {
        var cell = new Cell { IsAlive = false };
        var neighbors = new List<Cell>();
        for (int i = 0; i < 8; i++)
        {
            neighbors.Add(new Cell { IsAlive = false });
        }
        neighbors[0].IsAlive = true;
        neighbors[1].IsAlive = true;
        cell.neighbors.AddRange(neighbors);
        cell.DetermineNextLiveState();
        cell.Advance();
        Assert.False(cell.IsAlive);
    }
    [Fact]
    public void CellRemainsDeadWithOneNeighbor()
    {
        var cell = new Cell { IsAlive = false };
        var neighbors = new List<Cell>();
        for (int i = 0; i < 8; i++)
        {
            neighbors.Add(new Cell { IsAlive = false });
        }
        neighbors[0].IsAlive = true;
        cell.neighbors.AddRange(neighbors);
        cell.DetermineNextLiveState();
        cell.Advance();
        Assert.False(cell.IsAlive);
    }
    [Fact]
    public void BoardConnectNeighborsToroidal()
    {
        var board = new Board(3, 3, 1);
        var cell = board.Cells[0, 0];
        Assert.Equal(8, cell.neighbors.Count);
        Assert.Contains(board.Cells[2, 2], cell.neighbors);
    }
    [Fact]
    public void AliveCellsNotChange()
    {
        var board = new Board(4, 4, 1);
        board.Cells[1, 1].IsAlive = true;
        board.Cells[1, 2].IsAlive = true;
        board.Cells[2, 1].IsAlive = true;
        board.Cells[2, 2].IsAlive = true;
        board.Advance();
        Assert.Equal(4, board.CountALive());
    }
    [Fact]
    public void AliveCellsPlusOne()
    {
        var board = new Board(4, 4, 1);
        board.Cells[1, 1].IsAlive = true;
        board.Cells[1, 2].IsAlive = true;
        board.Cells[2, 1].IsAlive = true;
        board.Advance();
        Assert.Equal(4, board.CountALive());
    }
    [Fact]
    public void BoardBlockIsStable()
    {
        var board = new Board(4, 4, 1);
        board.Cells[1, 1].IsAlive = true;
        board.Cells[1, 2].IsAlive = true;
        board.Cells[2, 1].IsAlive = true;
        board.Cells[2, 2].IsAlive = true;
        board.Advance();
        Assert.True(board.Cells[1, 1].IsAlive);
        Assert.True(board.Cells[1, 2].IsAlive);
        Assert.True(board.Cells[2, 1].IsAlive);
        Assert.True(board.Cells[2, 2].IsAlive);
    }
    [Fact]
    public void EmptyBoard()
    {
        var board = new Board(5, 5, 1);
        Assert.Equal(0, board.CountALive());
    }
    [Fact]
    public void BoardSearchOneComponent()
    {
        var board = new Board(4, 4, 1);
        board.Cells[1, 1].IsAlive = true;
        board.Cells[1, 2].IsAlive = true;
        board.Cells[2, 1].IsAlive = true;
        board.Cells[2, 2].IsAlive = true;

        var components = board.SearchComponents();
        Assert.Single(components);
        Assert.Equal(4, components[0].Count);
    }
    [Fact]
    public void BoardSearchComponents()
    {
        var board = new Board(5, 5, 1);
        board.Cells[1, 1].IsAlive = true;
        board.Cells[1, 3].IsAlive = true;
        board.Cells[3, 1].IsAlive = true;
        board.Cells[3, 2].IsAlive = true;
        board.Cells[3, 3].IsAlive = true;

        var components = board.SearchComponents();
        Assert.Equal(3, components.Count);
        Assert.Contains(components, c => c.Count == 1);
        Assert.Contains(components, c => c.Count == 3);
        int componentsWithSize1 = components.Count(c => c.Count == 1);
        Assert.Equal(2, componentsWithSize1);
    }
    [Fact]
    public void BoardClassifyComponentBlock()
    {
        var board = new Board(2, 2, 1);
        var component = new List<(int x, int y)>
            {
                (0,0), (0,1), (1,0), (1,1)
            };
        string type = board.ClassifyComponent(component);
        Assert.Equal("Block", type);
    }
    [Fact]
    public void BoardClassifyComponentTub()
    {
        var board = new Board(4, 4, 1);
        var component = new List<(int x, int y)>
            {
                (0, 1), (1, 0), (1, 2), (2, 1)
            };
        string type = board.ClassifyComponent(component);
        Assert.Equal("Tub", type);
    }
    [Fact]
    public void BoardClassifyComponentBoat()
    {
        var board = new Board(4, 4, 1);
        var component = new List<(int x, int y)>
            {
                (0,1), (1,0), (1,2), (2,1), (2,2)
            };
        string type = board.ClassifyComponent(component);
        Assert.Equal("Boat", type);
    }
    [Fact]
    public void BoardClassifyComponentBeehive()
    {
        var board = new Board(4, 4, 1);
        var component = new List<(int x, int y)>
            {
                (0,1), (1,0), (1,2), (2,0), (2,2), (3,1)
            };
        string type = board.ClassifyComponent(component);
        Assert.Equal("Beehive", type);
    }
    [Fact]
    public void BoardClassifyComponentLoaf()
    {
        var board = new Board(5, 5, 1);
        var component = new List<(int x, int y)>
            {
                (0, 1), (0, 2), (1, 0), (1, 3), (2, 1), (2, 3), (3, 2)
            };
        string type = board.ClassifyComponent(component);
        Assert.Equal("Loaf", type);
    }
    [Fact]
    public void BoardClassifyComponentPond()
    {
        var board = new Board(5, 5, 1);
        var component = new List<(int x, int y)>
            {
                (0, 1), (0, 2), (1, 0), (1, 3), (2, 0), (2, 3), (3, 1), (3, 2)
            };
        string type = board.ClassifyComponent(component);
        Assert.Equal("Pond", type);
    }
    [Fact]
    public void BoardClassifyComponentUnknown()
    {
        var board = new Board(3, 3, 1);
        var component = new List<(int x, int y)> { (0, 0), (0, 1), (0, 2) };
        string type = board.ClassifyComponent(component);
        Assert.Equal("Unknown", type);
    }
}
