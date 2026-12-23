using System.Collections.Generic;

namespace DailyLeetCode.Problems.P0207;

public class Solution {
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        List<int>[] adj = new List<int>[numCourses];
        int[] inDegree = new int[numCourses];
        
        for (int i = 0; i < numCourses; i++) {
            adj[i] = new List<int>();
        }
        
        foreach (var req in prerequisites) {
            adj[req[1]].Add(req[0]);
            inDegree[req[0]]++;
        }
        
        Queue<int> queue = new Queue<int>();
        for (int i = 0; i < numCourses; i++) {
            if (inDegree[i] == 0) {
                queue.Enqueue(i);
            }
        }
        
        int visitedCount = 0;
        while (queue.Count > 0) {
            int curr = queue.Dequeue();
            visitedCount++;
            
            foreach (int neighbor in adj[curr]) {
                inDegree[neighbor]--;
                if (inDegree[neighbor] == 0) {
                    queue.Enqueue(neighbor);
                }
            }
        }
        
        return visitedCount == numCourses;
    }
}
