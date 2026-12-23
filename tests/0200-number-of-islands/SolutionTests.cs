using Xunit;
using Solution = DailyLeetCode.Problems.P0200.Solution;

namespace DailyLeetCode.Tests {
    public class NumberOfIslandsTests {
        [Fact]
        public void Test_Example1() {
            var solution = new Solution();
            char[][] grid = new char[][] {
                new char[] { '1', '1', '1', '1', '0' },
                new char[] { '1', '1', '0', '1', '0' },
                new char[] { '1', '1', '0', '0', '0' },
                new char[] { '0', '0', '0', '0', '0' }
            };
            Assert.Equal(1, solution.NumIslands(grid));
        }

        [Fact]
        public void Test_MultipleIslands() {
            var solution = new Solution();
            char[][] grid = new char[][] {
                new char[] { '1', '1', '0', '0', '0' },
                new char[] { '1', '1', '0', '0', '0' },
                new char[] { '0', '0', '1', '0', '0' },
                new char[] { '0', '0', '0', '1', '1' }
            };
            Assert.Equal(3, solution.NumIslands(grid));
        }
    }
}
