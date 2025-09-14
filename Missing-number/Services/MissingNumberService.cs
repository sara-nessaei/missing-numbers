using Interfaces;
using Validations;

namespace Services;

public class MissingNumberService
{
    private readonly IFindMissingNumber _finderStrategy;
    private readonly IValidator _validator;


    public MissingNumberService(IFindMissingNumber finder, IValidator validator)
    {
        _finderStrategy = finder;

        _validator = validator;
    }

    public int FindMissingNumber(int[] nums)
    {
        return
               _validator.IsValid(nums)
               ? _finderStrategy.FindMissingNumber(nums)
               : -1;
    }
}
