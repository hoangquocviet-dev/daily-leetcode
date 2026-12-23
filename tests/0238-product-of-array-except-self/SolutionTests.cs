using Xunit;
using Solution = DailyLeetCode.Problems.P0238.Solution;
namespace DailyLeetCode.Tests {
    public class ProductExceptSelfTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            int[] nums = { 1, 2, 3, 4 };
            int[] expected = { 24, 12, 8, 6 };
            Assert.Equal(expected, sol.ProductExceptSelf(nums));
        }
    }
}
