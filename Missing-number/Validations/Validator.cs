namespace Validations;

public sealed class Validator : IValidator
{
    public bool IsValid(int[] nums) => nums is not null || nums.Length == 0;
}