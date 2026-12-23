using Xunit;
using Solution = DailyLeetCode.Problems.P0739.Solution;
namespace DailyLeetCode.Tests {
    public class DailyTemperaturesTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            int[] temps = { 73, 74, 75, 71, 69, 72, 76, 73 };
            int[] expected = { 1, 1, 4, 2, 1, 1, 0, 0 };
            Assert.Equal(expected, sol.DailyTemperatures(temps));
        }
    }
}
