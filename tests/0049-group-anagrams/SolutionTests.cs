using Xunit;
using Solution = DailyLeetCode.Problems.P0049.Solution;
namespace DailyLeetCode.Tests {
    public class GroupAnagramsTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            string[] input = { "eat", "tea", "tan", "ate", "nat", "bat" };
            var result = sol.GroupAnagrams(input);
            Assert.Equal(3, result.Count);
        }
    }
}
