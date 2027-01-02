using Xunit;
using DailyLeetCode.Problems.P0139;
using Solution = DailyLeetCode.Problems.P0139.Solution;

namespace DailyLeetCode.Tests.P0139
{
    public class WordBreakTests
    {
        [Fact]
        public void TestWordBreak()
        {
            string s = "leetcode";
            var wordDict = new List<string> { "leet", "code" };
            Solution sol = new Solution();
            Assert.True(sol.WordBreak(s, wordDict));
        }
    }
}
