# LeetCode Daily Practice

Repository theo dõi quá trình luyện tập thuật toán LeetCode hàng ngày bằng C# (.NET) kèm bộ kiểm thử xUnit thực thi được và GitHub Actions CI.

## Công nghệ & Kiểm thử
- **Ngôn ngữ chính:** C# (.NET 10)
- **Kiểm thử tự động:** xUnit Test Suite (`dotnet test DailyLeetCode.sln`)
- **CI:** GitHub Actions tự động chạy `dotnet build` & `dotnet test` trên mỗi Push / Pull Request

```bash
dotnet test DailyLeetCode.sln --configuration Release
```

## Danh sách bài tập đã giải (Solutions)

| # | Bài toán | Độ khó | Ngôn ngữ | Unit Test | Trạng thái |
|:---:|---|:---:|:---:|:---:|:---:|
| 0001 | [Two Sum](problems/0001-two-sum/) | Easy | C# | [xUnit](tests/0001-two-sum/) | Accepted |
| 0003 | [Longest Substring Without Repeating Characters](problems/0003-longest-substring-without-repeating-characters/) | Medium | C# | [xUnit](tests/0003-longest-substring-without-repeating-characters/) | Accepted |
| 0011 | [Container With Most Water](problems/0011-container-with-most-water/) | Medium | C# | [xUnit](tests/0011-container-with-most-water/) | Accepted |
| 0015 | [3Sum](problems/0015-3sum/) | Medium | C# | [xUnit](tests/0015-3sum/) | Accepted |
| 0020 | [Valid Parentheses](problems/0020-valid-parentheses/) | Easy | C# | [xUnit](tests/0020-valid-parentheses/) | Accepted |
| 0021 | [Merge Two Sorted Lists](problems/0021-merge-two-sorted-lists/) | Easy | C# | [xUnit](tests/0021-merge-two-sorted-lists/) | Accepted |
| 0022 | [Generate Parentheses](problems/0022-generate-parentheses/) | Medium | C# | [xUnit](tests/0022-generate-parentheses/) | Accepted |
| 0026 | [Remove Duplicates from Sorted Array](problems/0026-remove-duplicates-from-sorted-array/) | Easy | C# | [xUnit](tests/0026-remove-duplicates-from-sorted-array/) | Accepted |
| 0033 | [Search in Rotated Sorted Array](problems/0033-search-in-rotated-sorted-array/) | Medium | C# | [xUnit](tests/0033-search-in-rotated-sorted-array/) | Accepted |
| 0035 | [Search Insert Position](problems/0035-search-insert-position/) | Easy | C# | [xUnit](tests/0035-search-insert-position/) | Accepted |
| 0049 | [Group Anagrams](problems/0049-group-anagrams/) | Medium | C# | [xUnit](tests/0049-group-anagrams/) | Accepted |
| 0053 | [Maximum Subarray](problems/0053-maximum-subarray/) | Medium | C# | [xUnit](tests/0053-maximum-subarray/) | Accepted |
| 0057 | [Insert Interval](problems/0057-insert-interval/) | Medium | C# | [xUnit](tests/0057-insert-interval/) | Accepted |
| 0058 | [Length of Last Word](problems/0058-length-of-last-word/) | Easy | C# | [xUnit](tests/0058-length-of-last-word/) | Accepted |
| 0066 | [Plus One](problems/0066-plus-one/) | Easy | C# | [xUnit](tests/0066-plus-one/) | Accepted |
| 0070 | [Climbing Stairs](problems/0070-climbing-stairs/) | Easy | C# | [xUnit](tests/0070-climbing-stairs/) | Accepted |
| 0075 | [Sort Colors](problems/0075-sort-colors/) | Medium | C# | [xUnit](tests/0075-sort-colors/) | Accepted |
| 0078 | [Subsets](problems/0078-subsets/) | Medium | C# | [xUnit](tests/0078-subsets/) | Accepted |
| 0100 | [Same Tree](problems/0100-same-tree/) | Easy | C# | [xUnit](tests/0100-same-tree/) | Accepted |
| 0101 | [Symmetric Tree](problems/0101-symmetric-tree/) | Easy | C# | [xUnit](tests/0101-symmetric-tree/) | Accepted |
| 0102 | [Binary Tree Level Order Traversal](problems/0102-binary-tree-level-order-traversal/) | Medium | C# | [xUnit](tests/0102-binary-tree-level-order-traversal/) | Accepted |
| 0104 | [Maximum Depth of Binary Tree](problems/0104-maximum-depth-of-binary-tree/) | Easy | C# | [xUnit](tests/0104-maximum-depth-of-binary-tree/) | Accepted |
| 0105 | [Construct Binary Tree from Preorder and Inorder Traversal](problems/0105-construct-binary-tree-from-preorder-and-inorder-traversal/) | Medium | C# | [xUnit](tests/0105-construct-binary-tree-from-preorder-and-inorder-traversal/) | Accepted |
| 0121 | [Best Time to Buy and Sell Stock](problems/0121-best-time-to-buy-and-sell-stock/) | Easy | C# | [xUnit](tests/0121-best-time-to-buy-and-sell-stock/) | Accepted |
| 0125 | [Valid Palindrome](problems/0125-valid-palindrome/) | Easy | C# | [xUnit](tests/0125-valid-palindrome/) | Accepted |
| 0128 | [Longest Consecutive Sequence](problems/0128-longest-consecutive-sequence/) | Medium | C# | [xUnit](tests/0128-longest-consecutive-sequence/) | Accepted |
| 0136 | [Single Number](problems/0136-single-number/) | Easy | C# | [xUnit](tests/0136-single-number/) | Accepted |
| 0139 | [Word Break](problems/0139-word-break/) | Medium | C# | [xUnit](tests/0139-word-break/) | Accepted |
| 0141 | [Linked List Cycle](problems/0141-linked-list-cycle/) | Easy | C# | [xUnit](tests/0141-linked-list-cycle/) | Accepted |
| 0142 | [Linked List Cycle II](problems/0142-linked-list-cycle-ii/) | Medium | C# | [xUnit](tests/0142-linked-list-cycle-ii/) | Accepted |
| 0153 | [Find Minimum in Rotated Sorted Array](problems/0153-find-minimum-in-rotated-sorted-array/) | Medium | C# | [xUnit](tests/0153-find-minimum-in-rotated-sorted-array/) | Accepted |
| 0169 | [Majority Element](problems/0169-majority-element/) | Easy | C# | [xUnit](tests/0169-majority-element/) | Accepted |
| 0191 | [Number of 1 Bits](problems/0191-number-of-1-bits/) | Easy | C# | [xUnit](tests/0191-number-of-1-bits/) | Accepted |
| 0198 | [House Robber](problems/0198-house-robber/) | Medium | C# | [xUnit](tests/0198-house-robber/) | Accepted |
| 0200 | [Number of Islands](problems/0200-number-of-islands/) | Medium | C# | [xUnit](tests/0200-number-of-islands/) | Accepted |
| 0203 | [Remove Linked List Elements](problems/0203-remove-linked-list-elements/) | Easy | C# | [xUnit](tests/0203-remove-linked-list-elements/) | Accepted |
| 0206 | [Reverse Linked List](problems/0206-reverse-linked-list/) | Easy | C# | [xUnit](tests/0206-reverse-linked-list/) | Accepted |
| 0207 | [Course Schedule](problems/0207-course-schedule/) | Medium | C# | [xUnit](tests/0207-course-schedule/) | Accepted |
| 0217 | [Contains Duplicate](problems/0217-contains-duplicate/) | Easy | C# | [xUnit](tests/0217-contains-duplicate/) | Accepted |
| 0226 | [Invert Binary Tree](problems/0226-invert-binary-tree/) | Easy | C# | [xUnit](tests/0226-invert-binary-tree/) | Accepted |
| 0232 | [Implement Queue using Stacks](problems/0232-implement-queue-using-stacks/) | Easy | C# | [xUnit](tests/0232-implement-queue-using-stacks/) | Accepted |
| 0238 | [Product of Array Except Self](problems/0238-product-of-array-except-self/) | Medium | C# | [xUnit](tests/0238-product-of-array-except-self/) | Accepted |
| 0242 | [Valid Anagram](problems/0242-valid-anagram/) | Easy | C# | [xUnit](tests/0242-valid-anagram/) | Accepted |
| 0268 | [Missing Number](problems/0268-missing-number/) | Easy | C# | [xUnit](tests/0268-missing-number/) | Accepted |
| 0283 | [Move Zeroes](problems/0283-move-zeroes/) | Easy | C# | [xUnit](tests/0283-move-zeroes/) | Accepted |
| 0344 | [Reverse String](problems/0344-reverse-string/) | Easy | C# | [xUnit](tests/0344-reverse-string/) | Accepted |
| 0392 | [Is Subsequence](problems/0392-is-subsequence/) | Easy | C# | [xUnit](tests/0392-is-subsequence/) | Accepted |
| 0462 | [Minimum Moves To Equal Array Elements Ii](problems/0462-minimum-moves-to-equal-array-elements-ii/) | Easy | C# | [xUnit](tests/0462-minimum-moves-to-equal-array-elements-ii/) | Accepted |
| 0542 | [01 Matrix](problems/0542-01-matrix/) | Medium | C# | [xUnit](tests/0542-01-matrix/) | Accepted |
| 0543 | [Diameter of Binary Tree](problems/0543-diameter-of-binary-tree/) | Easy | C# | [xUnit](tests/0543-diameter-of-binary-tree/) | Accepted |
| 0703 | [Kth Largest Element in a Stream](problems/0703-kth-largest-element-in-a-stream/) | Easy | C# | [xUnit](tests/0703-kth-largest-element-in-a-stream/) | Accepted |
| 0704 | [Binary Search](problems/0704-binary-search/) | Easy | C# | [xUnit](tests/0704-binary-search/) | Accepted |
| 0739 | [Daily Temperatures](problems/0739-daily-temperatures/) | Medium | C# | [xUnit](tests/0739-daily-temperatures/) | Accepted |
| 1046 | [Last Stone Weight](problems/1046-last-stone-weight/) | Easy | C# | [xUnit](tests/1046-last-stone-weight/) | Accepted |
