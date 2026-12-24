using Xunit;
using DailyLeetCode.Problems.P0703;
namespace DailyLeetCode.Tests.P0703 {
    public class KthLargestTests {
        [Fact]
        public void Test1() {
            int[] nums = { 4, 5, 8, 2 };
            var kthLargest = new KthLargest(3, nums);
            Assert.Equal(4, kthLargest.Add(3));
            Assert.Equal(5, kthLargest.Add(5));
        }
    }
}
