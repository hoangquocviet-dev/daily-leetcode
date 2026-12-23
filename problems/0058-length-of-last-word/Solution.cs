namespace DailyLeetCode.Problems.P0058;

public class Solution {
    public int LengthOfLastWord(string s) {
        int len = 0;
        int i = s.Length - 1;
        while (i >= 0 && s[i] == ' ') i--;
        while (i >= 0 && s[i] != ' ') {
            len++;
            i--;
        }
        return len;
    }
}
