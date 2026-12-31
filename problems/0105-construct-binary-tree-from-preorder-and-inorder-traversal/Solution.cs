using System.Collections.Generic;

namespace DailyLeetCode.Problems.P0105;

public class Solution {
    private Dictionary<int, int> inorderMap;
    private int preorderIndex;

    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        preorderIndex = 0;
        inorderMap = new Dictionary<int, int>();
        for (int i = 0; i < inorder.Length; i++) {
            inorderMap[inorder[i]] = i;
        }
        return ArrayToTree(preorder, 0, inorder.Length - 1);
    }

    private TreeNode ArrayToTree(int[] preorder, int left, int right) {
        if (left > right) return null;

        int rootValue = preorder[preorderIndex++];
        TreeNode root = new TreeNode(rootValue);

        int index = inorderMap[rootValue];

        root.left = ArrayToTree(preorder, left, index - 1);
        root.right = ArrayToTree(preorder, index + 1, right);

        return root;
    }
}
