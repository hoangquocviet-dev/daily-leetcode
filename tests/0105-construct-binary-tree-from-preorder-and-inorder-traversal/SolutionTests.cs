using Xunit;
using DailyLeetCode.Problems.P0105;
using Solution = DailyLeetCode.Problems.P0105.Solution;

namespace DailyLeetCode.Tests.P0105
{
    public class ConstructBinaryTreeTests
    {
        [Fact]
        public void TestBuildTree()
        {
            int[] preorder = new int[] { 3, 9, 20, 15, 7 };
            int[] inorder = new int[] { 9, 3, 15, 20, 7 };

            Solution sol = new Solution();
            TreeNode root = sol.BuildTree(preorder, inorder);
            Assert.Equal(3, root.val);
            Assert.Equal(9, root.left.val);
            Assert.Equal(20, root.right.val);
        }
    }
}
