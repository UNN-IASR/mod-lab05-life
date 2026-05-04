using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
using cli_life;

namespace LifeTests
{
    public class UnitTest1
    {
        // Тест 1: Мёртвая клетка с 3 соседями оживает
        [Fact]
        public void DeadCell_WithThreeNeighbors_BecomesAlive()
        {
            var cell = new Cell();
            cell.IsAlive = false;
            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 5; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        // Тест 2: Живая клетка с 2 соседями выживает
        [Fact]
        public void AliveCell_WithTwoNeighbors_StaysAlive()
        {
            var cell = new Cell();
            cell.IsAlive = true;
            for (int i = 0; i < 2; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 6; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        // Тест 3: Живая клетка с 3 соседями выживает
        [Fact]
        public void AliveCell_WithThreeNeighbors_StaysAlive()
        {
            var cell = new Cell();
            cell.IsAlive = true;
            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 5; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        // Тест 4: Живая клетка с 1 соседом умирает
        [Fact]
        public void AliveCell_WithOneNeighbor_Dies()
        {
            var cell = new Cell();
            cell.IsAlive = true;
            cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 7; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        // Тест 5: Живая клетка с 4 соседями умирает
        [Fact]
        public void AliveCell_WithFourNeighbors_Dies()
        {
            var cell = new Cell();
            cell.IsAlive = true;
            for (int i = 0; i < 4; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 4; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        // Тест 6: Мёртвая клетка с 2 соседями остаётся мёртвой
        [Fact]
        public void DeadCell_WithTwoNeighbors_StaysDead()
        {
            var cell = new Cell();
            cell.IsAlive = false;
            for (int i = 0; i < 2; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });
            for (int i = 0; i < 6; i++)
                cell.neighbors.Add(new Cell { IsAlive = false });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        // Тест 7: Создание доски правильного размера
        [Fact]
        public void Board_HasCorrectDimensions()
        {
            var board = new Board(100, 50, 10);

            Assert.Equal(10, board.Columns);
            Assert.Equal(5, board.Rows);
            Assert.Equal(10, board.CellSize);
        }

        // Тест 8: Подсчёт живых клеток
        [Fact]
        public void AliveCount_ReturnsCorrectValue()
        {
            var board = new Board(30, 30, 10);
            board.Cells[0, 0].IsAlive = true;
            board.Cells[1, 1].IsAlive = true;
            board.Cells[2, 2].IsAlive = true;

            Assert.Equal(3, board.AliveCount());
        }

        // Тест 9: Сохранение и загрузка доски
        [Fact]
        public void SaveAndLoad_Board_Matches()
        {
            var board = new Board(50, 50, 10);
            board.Cells[1, 2].IsAlive = true;
            board.Cells[3, 4].IsAlive = true;
            board.Cells[0, 0].IsAlive = true;

            string path = "test_save.txt";
            board.SaveToFile(path);

            var loaded = Board.LoadFromFile(path);

            Assert.Equal(board.Columns, loaded.Columns);
            Assert.Equal(board.Rows, loaded.Rows);
            for (int x = 0; x < board.Columns; x++)
                for (int y = 0; y < board.Rows; y++)
                    Assert.Equal(board.Cells[x, y].IsAlive, loaded.Cells[x, y].IsAlive);

            File.Delete(path);
        }

        // Тест 10: Загрузка из файла восстанавливает состояние
        [Fact]
        public void LoadFromFile_RestoresCorrectState()
        {
            string path = "test_load.txt";
            File.WriteAllText(path, "10,10,1\n2,3\n4,5\n6,7\n");

            var board = Board.LoadFromFile(path);

            Assert.True(board.Cells[2, 3].IsAlive);
            Assert.True(board.Cells[4, 5].IsAlive);
            Assert.True(board.Cells[6, 7].IsAlive);
            Assert.False(board.Cells[0, 0].IsAlive);

            File.Delete(path);
        }

                // Тест 11: Блок распознаётся анализатором
        [Fact]
        public void Analyzer_Recognizes_Block()
        {
            var board = new Board(100, 100, 10);
            board.Cells[5, 5].IsAlive = true;
            board.Cells[5, 6].IsAlive = true;
            board.Cells[6, 5].IsAlive = true;
            board.Cells[6, 6].IsAlive = true;

            var analyzer = new LifeAnalyzer(board);
            var clusters = analyzer.FindClusters();

            Assert.Single(clusters);
            Assert.Equal("Block", analyzer.ClassifyCluster(clusters[0]));
        }

        // Тест 12: Улей распознаётся анализатором
        [Fact]
        public void Analyzer_Recognizes_Beehive()
        {
            var board = new Board(100, 100, 10);
            board.Cells[5, 6].IsAlive = true;
            board.Cells[5, 7].IsAlive = true;
            board.Cells[6, 5].IsAlive = true;
            board.Cells[6, 8].IsAlive = true;
            board.Cells[7, 6].IsAlive = true;
            board.Cells[7, 7].IsAlive = true;

            var analyzer = new LifeAnalyzer(board);
            var clusters = analyzer.FindClusters();

            Assert.Single(clusters);
            Assert.Equal("Beehive", analyzer.ClassifyCluster(clusters[0]));
        }

        // Тест 13: Лодка распознаётся
        [Fact]
        public void Analyzer_Recognizes_Boat()
        {
            var board = new Board(100, 100, 10);
            board.Cells[2, 2].IsAlive = true;
            board.Cells[2, 3].IsAlive = true;
            board.Cells[3, 2].IsAlive = true;
            board.Cells[3, 4].IsAlive = true;
            board.Cells[4, 3].IsAlive = true;

            var analyzer = new LifeAnalyzer(board);
            var clusters = analyzer.FindClusters();

            Assert.Single(clusters);
            Assert.Equal("Boat", analyzer.ClassifyCluster(clusters[0]));
        }

        // Тест 14: Два отдельных кластера находятся
        [Fact]
        public void Analyzer_FindsTwoClusters()
        {
            var board = new Board(100, 100, 10);
            board.Cells[2, 2].IsAlive = true;
            board.Cells[2, 3].IsAlive = true;
            board.Cells[3, 2].IsAlive = true;
            board.Cells[3, 3].IsAlive = true;
            board.Cells[7, 7].IsAlive = true;
            board.Cells[7, 8].IsAlive = true;
            board.Cells[8, 7].IsAlive = true;
            board.Cells[8, 8].IsAlive = true;

            var analyzer = new LifeAnalyzer(board);
            var clusters = analyzer.FindClusters();

            Assert.Equal(2, clusters.Count);
        }

        // Тест 15: Одиночная клетка классифицируется как Single
        [Fact]
        public void Analyzer_SingleCell_ClassifiedAsSingle()
        {
            var board = new Board(100, 100, 10);
            board.Cells[5, 5].IsAlive = true;

            var analyzer = new LifeAnalyzer(board);
            var clusters = analyzer.FindClusters();

            Assert.Single(clusters);
            Assert.Equal("Single", analyzer.ClassifyCluster(clusters[0]));
        }

        // Тест 16: Стабильная фаза определяется верно
        [Fact]
        public void IsStablePhase_DetectsStability()
        {
            var history = new List<int> { 10, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12 };

            bool result = IsStablePhasePublic(history, 15);

            Assert.True(result);
        }

        // Тест 17: Нестабильная фаза не определяется как стабильная
        [Fact]
        public void IsStablePhase_DetectsInstability()
        {
            var history = new List<int> { 10, 12, 10, 12, 10, 12, 10, 12, 10, 12, 10, 12, 10, 12, 10, 12, 10, 12, 10, 12, 10 };

            bool result = IsStablePhasePublic(history, 5);

            Assert.False(result);
        }

        // Тест 18: Пустая доска даёт 0 кластеров
        [Fact]
        public void Analyzer_EmptyBoard_ZeroClusters()
        {
            var board = new Board(100, 100, 10);
            var analyzer = new LifeAnalyzer(board);
            var clusters = analyzer.FindClusters();

            Assert.Empty(clusters);
        }
    
            private bool IsStablePhasePublic(List<int> history, int period)
        {
            if (history.Count < period) return false;
            int last = history[history.Count - 1];
            for (int i = history.Count - period; i < history.Count; i++)
                if (history[i] != last) return false;
            return last > 0;
        }
    }
}