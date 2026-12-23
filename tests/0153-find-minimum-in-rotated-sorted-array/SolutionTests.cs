using Xunit;
using Solution = DailyLeetCode.Problems.P0153.Solution;

namespace DailyLeetCode.Tests {
    public class FindMinimumInRotatedSortedArrayTests {
        [Fact]
        public void Test_Example1() {
            var solution = new Solution();
            int[] nums = new int[] { 3, 4, 5, 1, 2 };
            Assert.Equal(1, solution.FindMin(nums));
        }

        [Fact]
        public void Test_Example2() {
            var solution = new Solution();
            int[] nums = new int[] { 4, 5, 6, 7, 0, 1, 2 };
            Assert.Equal(0, solution.FindMin(nums));
        }

        [Fact]
        public void Test_NotRotated() {
            var solution = new Solution();
            int[] nums = new int[] { 11, 13, 15, 17 };
            Assert.Equal(11, solution.FindMin(nums));
        }
    }
}
