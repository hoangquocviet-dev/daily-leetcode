using Xunit;
using DailyLeetCode.Problems.P0542;
using Solution = DailyLeetCode.Problems.P0542.Solution;

namespace DailyLeetCode.Tests.P0542
{
    public class Matrix01Tests
    {
        [Fact]
        public void TestUpdateMatrix()
        {
            int[][] mat = new int[][] {
                new int[] { 0, 0, 0 },
                new int[] { 0, 1, 0 },
                new int[] { 1, 1, 1 }
            };
            int[][] expected = new int[][] {
                new int[] { 0, 0, 0 },
                new int[] { 0, 1, 0 },
                new int[] { 1, 2, 1 }
            };

            Solution sol = new Solution();
            int[][] result = sol.UpdateMatrix(mat);
            Assert.Equal(expected, result);
        }
    }
}
