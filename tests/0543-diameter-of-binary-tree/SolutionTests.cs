using Xunit;
using DailyLeetCode.Problems.P0543;
using Solution = DailyLeetCode.Problems.P0543.Solution;

namespace DailyLeetCode.Tests.P0543
{
    public class DiameterOfBinaryTreeTests
    {
        [Fact]
        public void TestDiameter()
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(3);
            root.left.left = new TreeNode(4);
            root.left.right = new TreeNode(5);

            Solution sol = new Solution();
            Assert.Equal(3, sol.DiameterOfBinaryTree(root));
        }
    }
}
