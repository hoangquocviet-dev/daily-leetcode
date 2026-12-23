namespace DailyLeetCode.Problems.P0128;

public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>(nums);
        int longestStreak = 0;
        foreach (int num in set) {
            if (!set.Contains(num - 1)) {
                int currentNum = num;
                int currentStreak = 1;
                while (set.Contains(currentNum + 1)) {
                    currentNum++;
                    currentStreak++;
                }
                longestStreak = Math.Max(longestStreak, currentStreak);
            }
        }
        return longestStreak;
    }
}
