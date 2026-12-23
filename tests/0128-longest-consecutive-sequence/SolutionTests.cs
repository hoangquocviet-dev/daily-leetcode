using Xunit;
using Solution = DailyLeetCode.Problems.P0128.Solution;
namespace DailyLeetCode.Tests {
    public class LongestConsecutiveTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            int[] nums = { 100, 4, 200, 1, 3, 2 };
            Assert.Equal(4, sol.LongestConsecutive(nums));
        }
    }
}
