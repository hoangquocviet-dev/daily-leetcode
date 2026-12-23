namespace DailyLeetCode.Problems.P1046;

public class Solution {
    public int LastStoneWeight(int[] stones) {
        var pq = new PriorityQueue<int, int>();
        foreach (int stone in stones) {
            pq.Enqueue(stone, -stone);
        }
        while (pq.Count > 1) {
            int stone1 = pq.Dequeue();
            int stone2 = pq.Dequeue();
            if (stone1 != stone2) {
                int diff = stone1 - stone2;
                pq.Enqueue(diff, -diff);
            }
        }
        return pq.Count == 0 ? 0 : pq.Dequeue();
    }
}
