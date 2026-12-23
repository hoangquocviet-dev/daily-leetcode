using System.Collections.Generic;
using Xunit;
using Solution = DailyLeetCode.Problems.P0015.Solution;

namespace DailyLeetCode.Tests {
    public class ThreeSumTests {
        [Fact]
        public void Test_Example1() {
            var solution = new Solution();
            int[] nums = new int[] { -1, 0, 1, 2, -1, -4 };
            var result = solution.ThreeSum(nums);
            Assert.Equal(2, result.Count);
            Assert.Contains(new List<int> { -1, -1, 2 }, result);
            Assert.Contains(new List<int> { -1, 0, 1 }, result);
        }

        [Fact]
        public void Test_NoTriplets() {
            var solution = new Solution();
            int[] nums = new int[] { 0, 1, 1 };
            var result = solution.ThreeSum(nums);
            Assert.Empty(result);
        }
    }
}
