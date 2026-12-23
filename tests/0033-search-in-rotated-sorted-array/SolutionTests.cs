using Xunit;
using Solution = DailyLeetCode.Problems.P0033.Solution;

namespace DailyLeetCode.Tests {
    public class SearchInRotatedSortedArrayTests {
        [Fact]
        public void Test_TargetFound() {
            var solution = new Solution();
            int[] nums = new int[] { 4, 5, 6, 7, 0, 1, 2 };
            Assert.Equal(4, solution.Search(nums, 0));
        }

        [Fact]
        public void Test_TargetNotFound() {
            var solution = new Solution();
            int[] nums = new int[] { 4, 5, 6, 7, 0, 1, 2 };
            Assert.Equal(-1, solution.Search(nums, 3));
        }

        [Fact]
        public void Test_SingleElement() {
            var solution = new Solution();
            int[] nums = new int[] { 1 };
            Assert.Equal(0, solution.Search(nums, 1));
        }
    }
}
