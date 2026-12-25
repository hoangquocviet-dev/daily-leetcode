using Xunit;
using DailyLeetCode.Problems.P0232;

namespace DailyLeetCode.Tests.P0232
{
    public class ImplementQueueUsingStacksTests
    {
        [Fact]
        public void TestQueueOperations()
        { 
            MyQueue queue = new MyQueue();
            queue.Push(1);
            queue.Push(2);
            Assert.Equal(1, queue.Peek());
            Assert.Equal(1, queue.Pop());
            Assert.False(queue.Empty());
            Assert.Equal(2, queue.Pop());
            Assert.True(queue.Empty());
        }
    }
}
