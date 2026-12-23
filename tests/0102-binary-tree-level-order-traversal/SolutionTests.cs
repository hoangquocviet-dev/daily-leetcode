using System.Collections.Generic;
using Xunit;
using Solution = DailyLeetCode.Problems.P0102.Solution;

namespace DailyLeetCode.Tests {
    public class BinaryTreeLevelOrderTraversalTests {
        [Fact]
        public void Test_Example1() {
            var solution = new Solution();
            TreeNode root = new TreeNode(3,
                new TreeNode(9),
                new TreeNode(20, new TreeNode(15), new TreeNode(7))
            );
            
            var result = solution.LevelOrder(root);
            Assert.Equal(3, result.Count);
            Assert.Equal(new List<int> { 3 }, result[0]);
            Assert.Equal(new List<int> { 9, 20 }, result[1]);
            Assert.Equal(new List<int> { 15, 7 }, result[2]);
        }

        [Fact]
        public void Test_NullRoot() {
            var solution = new Solution();
            var result = solution.LevelOrder(null);
            Assert.Empty(result);
        }
    }
}
