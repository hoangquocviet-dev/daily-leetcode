using System;

namespace DailyLeetCode.Problems.P0543;

public class Solution {
    private int maxDiameter = 0;

    public int DiameterOfBinaryTree(TreeNode root) {
        CalculateHeight(root);
        return maxDiameter;
    }

    private int CalculateHeight(TreeNode node) {
        if (node == null) return 0;
        int leftHeight = CalculateHeight(node.left);
        int rightHeight = CalculateHeight(node.right);
        
        maxDiameter = Math.Max(maxDiameter, leftHeight + rightHeight);
        
        return Math.Max(leftHeight, rightHeight) + 1;
    }
}
