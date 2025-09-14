using Interfaces;
public class FindMissingNumberXor : IFindMissingNumber
{
    public int FindMissingNumber(int[] nums)
    {
        int xorAll = 0;
        int xorNums = 0;

        for (int i = 0; i <= nums.Length; i++)
            xorAll ^= i;

        foreach (var num in nums)
            xorNums ^= num;

        return xorAll ^ xorNums;
    }
}


