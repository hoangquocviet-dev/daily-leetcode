using Xunit;
using Solution = DailyLeetCode.Problems.P0207.Solution;

namespace DailyLeetCode.Tests {
    public class CourseScheduleTests {
        [Fact]
        public void Test_Possible() {
            var solution = new Solution();
            int[][] prereqs = new int[][] { new int[] { 1, 0 } };
            Assert.True(solution.CanFinish(2, prereqs));
        }

        [Fact]
        public void Test_ImpossibleCycle() {
            var solution = new Solution();
            int[][] prereqs = new int[][] { new int[] { 1, 0 }, new int[] { 0, 1 } };
            Assert.False(solution.CanFinish(2, prereqs));
        }
    }
}
