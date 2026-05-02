using Xunit;
using System.IO;
using System.Linq;
using cli_life;

namespace Life.Tests
{
    public class BoardTests
    {
        private Board CreateBoard(int w = 10, int h = 10, double density = 0) => new Board(w, h, 1, density);

        [Fact] public void T01_InitSize() { var b = CreateBoard(10, 20); Assert.Equal(10, b.Columns); Assert.Equal(20, b.Rows); }
        [Fact] public void T02_InitEmpty() { var b = CreateBoard(5, 5); Assert.Equal(0, b.LiveCount); }
        [Fact] public void T03_RandomizeDensity() { var b = CreateBoard(100, 100); b.Randomize(0.25); Assert.InRange(b.LiveCount, 1500, 3500); }
        [Fact] public void T04_BirthRule() { var b = CreateBoard(3, 3); b.Cells[0, 1].IsAlive = b.Cells[1, 0].IsAlive = b.Cells[2, 1].IsAlive = true; b.Advance(); Assert.True(b.Cells[1, 1].IsAlive); }
        [Fact] public void T05_Survival_2() { var b = CreateBoard(3, 3); b.Cells[0, 0].IsAlive = b.Cells[0, 1].IsAlive = b.Cells[1, 0].IsAlive = true; b.Advance(); Assert.True(b.Cells[0, 0].IsAlive); }
        [Fact] public void T06_Survival_3() { var b = CreateBoard(3, 3); b.Cells[0, 0].IsAlive = b.Cells[0, 1].IsAlive = b.Cells[1, 0].IsAlive = b.Cells[1, 1].IsAlive = true; b.Advance(); Assert.True(b.Cells[0, 0].IsAlive); }
        [Fact] public void T07_Death_1Neighbor() { var b = CreateBoard(3, 3); b.Cells[0, 0].IsAlive = b.Cells[0, 1].IsAlive = true; b.Advance(); Assert.False(b.Cells[0, 0].IsAlive); }
        [Fact] public void T08_Death_Overpop() { var b = CreateBoard(3, 3); b.Cells[0, 0].IsAlive = b.Cells[0, 1].IsAlive = b.Cells[0, 2].IsAlive = b.Cells[1, 1].IsAlive = b.Cells[1, 2].IsAlive = true; b.Advance(); Assert.False(b.Cells[1, 1].IsAlive); }
        [Fact] public void T09_SaveLoadRoundTrip() { var b1 = CreateBoard(5, 5); b1.Randomize(0.5); b1.Save("tmp.txt"); var b2 = CreateBoard(5, 5); b2.Load("tmp.txt"); Assert.Equal(b1.LiveCount, b2.LiveCount); File.Delete("tmp.txt"); }
        [Fact] public void T10_LoadMissing_Throws() => Assert.Throws<FileNotFoundException>(() => CreateBoard(5, 5).Load("no.txt"));
        [Fact] public void T11_FindComponents_Empty() => Assert.Empty(CreateBoard(5, 5).FindComponents());
        [Fact] public void T13_FindComponents_TwoSeparate() { var b = CreateBoard(10, 10); b.Cells[0, 0].IsAlive = b.Cells[0, 1].IsAlive = b.Cells[1, 0].IsAlive = b.Cells[1, 1].IsAlive = true; b.Cells[8, 8].IsAlive = true; Assert.Equal(2, b.FindComponents().Count); }
        [Fact] public void T15_GliderDetection() { var b = CreateBoard(5, 5); b.Cells[1, 0].IsAlive = b.Cells[2, 1].IsAlive = b.Cells[0, 2].IsAlive = b.Cells[1, 2].IsAlive = b.Cells[2, 2].IsAlive = true; Assert.Equal("Glider", b.ClassifyComponent(b.FindComponents()[0])); }
        [Fact] public void T16_UnknownPattern() { var b = CreateBoard(5, 5); b.Cells[0, 0].IsAlive = b.Cells[4, 4].IsAlive = true; Assert.Equal("Unknown", b.ClassifyComponent(b.FindComponents()[0])); }
        [Fact] public void T17_StabilityDetection() { var b = CreateBoard(10, 10); b.Randomize(0.1); for (int i = 0; i < 50; i++) b.Advance(); var hist = new System.Collections.Generic.Queue<int>(); for (int i = 0; i < 15; i++) { hist.Enqueue(b.LiveCount); b.Advance(); } Assert.True(hist.Distinct().Count() == 1 || hist.Count < 15); }
        [Fact] public void T18_ConfigSerialization() { var cfg = new Config { Width = 64 }; var json = System.Text.Json.JsonSerializer.Serialize(cfg); var des = System.Text.Json.JsonSerializer.Deserialize<Config>(json); Assert.Equal(64, des.Width); }
    }
}