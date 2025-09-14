using Interfaces;

public class MissingNumberHashset : IFindMissingNumber
{
    public int FindMissingNumber(int[] nums)
    {
        HashSet<int> map = new(nums);

        for (int i = 0; i <= nums.Length; i++)
        {
            if (!map.Contains(i)) return i;
        }

        return -1;
    }
}