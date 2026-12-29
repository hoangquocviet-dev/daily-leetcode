using Xunit;
using DailyLeetCode.Problems.P0101;
using Solution = DailyLeetCode.Problems.P0101.Solution;

namespace DailyLeetCode.Tests.P0101
{
    public class SymmetricTreeTests
    {
        [Fact]
        public void TestSymmetric()
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(2);
            root.left.left = new TreeNode(3);
            root.left.right = new TreeNode(4);
            root.right.left = new TreeNode(4);
            root.right.right = new TreeNode(3);

            Solution sol = new Solution();
            Assert.True(sol.IsSymmetric(root));
        }
    }
}
