namespace DailyLeetCode.Problems.P0049;

public class Solution {
    public IList<IList<string>> GroupAnagrams(string[] strs) {
        var map = new Dictionary<string, List<string>>();
        foreach (var s in strs) {
            char[] ca = s.ToCharArray();
            Array.Sort(ca);
            string key = new string(ca);
            if (!map.ContainsKey(key)) {
                map[key] = new List<string>();
            }
            map[key].Add(s);
        }
        return new List<IList<string>>(map.Values);
    }
}
