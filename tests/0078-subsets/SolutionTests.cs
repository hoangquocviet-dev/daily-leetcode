using Xunit;
using Solution = DailyLeetCode.Problems.P0078.Solution;
namespace DailyLeetCode.Tests {
    public class SubsetsTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            int[] nums = { 1, 2, 3 };
            var res = sol.Subsets(nums);
            Assert.Equal(8, res.Count);
        }
    }
}
