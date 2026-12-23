using Xunit;
using Solution = DailyLeetCode.Problems.P1046.Solution;
namespace DailyLeetCode.Tests {
    public class LastStoneWeightTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            int[] stones = { 2, 7, 4, 1, 8, 1 };
            Assert.Equal(1, sol.LastStoneWeight(stones));
        }
    }
}
