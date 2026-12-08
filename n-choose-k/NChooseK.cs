using System;
using System.Collections.Generic;

public class NChooseK
{
    public static List<List<int>> GetCombinations(IList<int> nums, int k)
    {
        List<List<int>> results = new List<List<int>>();

        if (nums == null || k <= 0 || k > nums.Count)
        {
            return results;
        }

        List<int> current = new List<int>(k);
        Backtrack(startIndex: 0, nums, k, current, results);
        return results;
    }

    private static void Backtrack(int startIndex, IList<int> nums, int k, List<int> current, List<List<int>> results)
    {
        if (current.Count == k)
        {
            // Add a snapshot copy so later backtracking mutations don't affect it
            results.Add(new List<int>(current));
            return;
        }

        int needed = k - current.Count;
        int maxStart = nums.Count - needed;

        for (int i = startIndex; i <= maxStart; i++)
        {
            current.Add(nums[i]);
            Backtrack(i + 1, nums, k, current, results);
            current.RemoveAt(current.Count - 1);
        }
    }

    public static void Main()
    {
        List<int> nums = new List<int> { 1, 2, 3, 4 };
        int k = 2;

        List<List<int>> combos = GetCombinations(nums, k);

        foreach (var combo in combos)
        {
            Console.WriteLine($"[{string.Join(", ", combo)}]");
        }
    }
}