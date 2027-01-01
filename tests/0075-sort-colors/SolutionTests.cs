using Xunit;
using DailyLeetCode.Problems.P0075;
using Solution = DailyLeetCode.Problems.P0075.Solution;

namespace DailyLeetCode.Tests.P0075
{
    public class SortColorsTests
    {
        [Fact]
        public void TestSortColors()
        {
            int[] nums = new int[] { 2, 0, 2, 1, 1, 0 };
            int[] expected = new int[] { 0, 0, 1, 1, 2, 2 };
            Solution sol = new Solution();
            sol.SortColors(nums);
            Assert.Equal(expected, nums);
        }
    }
}
