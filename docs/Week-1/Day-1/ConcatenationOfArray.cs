
using System;

    /// <summary>
    /// LeetCode 1929: Concatenation of Array
    /// Problem URL: https://leetcode.com/problems/concatenation-of-array/
    /// 
    /// Problem Understanding:
    /// Given an integer array nums of length n, create an array ans of length 2n where
    /// ans[i] == nums[i] and ans[i + n] == nums[i] for 0 <= i < n (0-indexed).
    /// Specifically, ans is the concatenation of two nums arrays.
    /// 
    /// Example 1:
    /// Input: nums = [1, 2, 1]
    /// Output: [1, 2, 1, 1, 2, 1]
    /// 
    /// Example 2:
    /// Input: nums = [1, 3, 2, 1]
    /// Output: [1, 3, 2, 1, 1, 3, 2, 1]
    /// </summary>

namespace LeetCode.Day01
{
    public class Solution
    {
        public int[] GetConcatenation(int[] nums)
        {
            int n = nums.Length;
            int[] ans = new int[2 * n];

            for (int i = 0; i < n; i++)
            {
                ans[i] = nums[i];
                ans[i + n] = nums[i];
            }

            return ans;
        }

        public static void Main(string[] args)
        {
            int[] nums = { 1, 2, 1 };

            Solution solution = new Solution();

            int[] result = solution.GetConcatenation(nums);

            Console.WriteLine(string.Join(", ", result));
        }
    }
}
