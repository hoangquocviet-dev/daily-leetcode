using Xunit;
using Solution = DailyLeetCode.Problems.P0011.Solution;

namespace DailyLeetCode.Tests {
    public class ContainerWithMostWaterTests {
        [Fact]
        public void Test_Example1() {
            var solution = new Solution();
            int[] height = new int[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 };
            int result = solution.MaxArea(height);
            Assert.Equal(49, result);
        }

        [Fact]
        public void Test_TwoElements() {
            var solution = new Solution();
            int[] height = new int[] { 1, 1 };
            int result = solution.MaxArea(height);
            Assert.Equal(1, result);
        }
    }
}
