using System.Collections.Generic;

namespace DailyLeetCode.Problems.P0232;

public class MyQueue {
    private Stack<int> s1 = new Stack<int>();
    private Stack<int> s2 = new Stack<int>();
    
    public void Push(int x) {
        s1.Push(x);
    }
    
    public int Pop() {
        Peek();
        return s2.Pop();
    }
    
    public int Peek() {
        if (s2.Count == 0) {
            while (s1.Count > 0) {
                s2.Push(s1.Pop());
            }
        }
        return s2.Peek();
    }
    
    public bool Empty() {
        return s1.Count == 0 && s2.Count == 0;
    }
}
