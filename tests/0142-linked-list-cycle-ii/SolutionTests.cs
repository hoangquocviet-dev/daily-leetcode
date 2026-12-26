using Xunit;
using DailyLeetCode.Problems.P0142;
using Solution = DailyLeetCode.Problems.P0142.Solution;

namespace DailyLeetCode.Tests.P0142
{
    public class LinkedListCycleIITests
    {
        [Fact]
        public void TestCycleDetection()
        {
            ListNode head = new ListNode(3);
            ListNode node2 = new ListNode(2);
            ListNode node0 = new ListNode(0);
            ListNode node4 = new ListNode(-4);
            head.next = node2;
            node2.next = node0;
            node0.next = node4;
            node4.next = node2;

            Solution sol = new Solution();
            Assert.Equal(node2, sol.DetectCycle(head));
        }
    }
}
