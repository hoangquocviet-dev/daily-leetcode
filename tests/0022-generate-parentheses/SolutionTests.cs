using Xunit;
using Solution = DailyLeetCode.Problems.P0022.Solution;
namespace DailyLeetCode.Tests {
    public class GenerateParenthesesTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            var res = sol.GenerateParenthesis(1);
            Assert.Single(res);
            Assert.Equal("()", res[0]);
        }
    }
}
