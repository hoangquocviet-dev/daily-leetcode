using System.Collections.Generic;

namespace DailyLeetCode.Problems.P0542;

public class Solution {
    public int[][] UpdateMatrix(int[][] mat) {
        int m = mat.Length;
        int n = mat[0].Length;
        Queue<(int, int)> queue = new Queue<(int, int)>();
        
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (mat[i][j] == 0) {
                    queue.Enqueue((i, j));
                } else {
                    mat[i][j] = -1;
                }
            }
        }
        
        int[] dirs = new int[] { 0, 1, 0, -1, 0 };
        
        while (queue.Count > 0) {
            var (r, c) = queue.Dequeue();
            for (int i = 0; i < 4; i++) {
                int nr = r + dirs[i];
                int nc = c + dirs[i + 1];
                
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && mat[nr][nc] == -1) {
                    mat[nr][nc] = mat[r][c] + 1;
                    queue.Enqueue((nr, nc));
                }
            }
        }
        
        return mat;
    }
}
