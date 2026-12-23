namespace DailyLeetCode.Problems.P0022;

public class Solution {
    public IList<string> GenerateParenthesis(int n) {
        var result = new List<string>();
        Backtrack(result, "", 0, 0, n);
        return result;
    }
    private void Backtrack(List<string> list, string str, int open, int close, int max) {
        if (str.Length == max * 2) {
            list.Add(str);
            return;
        }
        if (open < max) {
            Backtrack(list, str + "(", open + 1, close, max);
        }
        if (close < open) {
            Backtrack(list, str + ")", open, close + 1, max);
        }
    }
}
