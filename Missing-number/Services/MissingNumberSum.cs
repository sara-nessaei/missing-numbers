using Interfaces;

public class MissingNumberSum : IFindMissingNumber
{
    public int FindMissingNumber(int[] nums)
    {
        long expectedSum = nums.Length * (nums.Length + 1) / 2;
        long actualSum = 0;

        foreach (var num in nums)
            actualSum += num;

        return (int)(expectedSum - actualSum);
    }
}