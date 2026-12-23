using System;

namespace DailyLeetCode.Problems.P0003;

public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int[] lastSeen = new int[128];
        Array.Fill(lastSeen, -1);
        
        int maxLength = 0;
        int left = 0;
        
        for (int right = 0; right < s.Length; right++) {
            char current = s[right];
            if (lastSeen[current] >= left) {
                left = lastSeen[current] + 1;
            }
            lastSeen[current] = right;
            maxLength = Math.Max(maxLength, right - left + 1);
        }
        
        return maxLength;
    }
}
