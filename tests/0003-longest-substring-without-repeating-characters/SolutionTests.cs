using Xunit;
using Solution = DailyLeetCode.Problems.P0003.Solution;

namespace DailyLeetCode.Tests {
    public class LongestSubstringWithoutRepeatingCharactersTests {
        [Fact]
        public void Test_Example1() {
            var solution = new Solution();
            int result = solution.LengthOfLongestSubstring("abcabcbb");
            Assert.Equal(3, result);
        }

        [Fact]
        public void Test_AllSameChar() {
            var solution = new Solution();
            int result = solution.LengthOfLongestSubstring("bbbbb");
            Assert.Equal(1, result);
        }

        [Fact]
        public void Test_EmptyString() {
            var solution = new Solution();
            int result = solution.LengthOfLongestSubstring("");
            Assert.Equal(0, result);
        }
    }
}
