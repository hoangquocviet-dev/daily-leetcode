using Xunit;
using Solution = DailyLeetCode.Problems.P0203.Solution;
namespace DailyLeetCode.Tests {
    public class RemoveLinkedListElementsTests {
        [Fact]
        public void Test1() {
            var sol = new Solution();
            ListNode head = new ListNode(1, new ListNode(2, new ListNode(6, new ListNode(3))));
            var res = sol.RemoveElements(head, 6);
            Assert.Equal(1, res.val);
            Assert.Equal(2, res.next.val);
            Assert.Equal(3, res.next.next.val);
        }
    }
}
