using System;

namespace DailyLeetCode.Problems.P0011;

public class Solution {
    public int MaxArea(int[] height) {
        int maxArea = 0;
        int left = 0;
        int right = height.Length - 1;
        
        while (left < right) {
            int hLeft = height[left];
            int hRight = height[right];
            int h = Math.Min(hLeft, hRight);
            maxArea = Math.Max(maxArea, h * (right - left));
            
            while (left < right && height[left] <= h) left++;
            while (left < right && height[right] <= h) right--;
        }
        
        return maxArea;
    }
}
