using Xunit;
namespace DailyLeetCode.Tests {
    public class HouseRobberTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            int[] nums = { 2, 7, 9, 3, 1 };
            Assert.Equal(12, sol.Rob(nums));
        }
    }
}