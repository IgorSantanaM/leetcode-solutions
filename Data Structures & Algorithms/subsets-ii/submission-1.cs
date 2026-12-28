public class Solution {
    public List<List<int>> SubsetsWithDup(int[] nums) {
        Array.Sort(nums);

        var result = new List<List<int>>();
        var current = new List<int>();

        Backtrack(0, nums, current, result);

        return result;
    }

    private void Backtrack(
        int start,
        int[] nums,
        List<int> current,
        List<List<int>> result)
    {
        result.Add(new List<int>(current));

        for (int i = start; i < nums.Length; i++)
        {
            // Skip duplicates at the same recursion level
            if (i > start && nums[i] == nums[i - 1])
                continue;

            current.Add(nums[i]);

            Backtrack(i + 1, nums, current, result);

            // Backtrack
            current.RemoveAt(current.Count - 1);
        }
    }
}