namespace Missing_Number.Tests;

using Interfaces;
using Services;
using Validations;
using Moq;

file sealed class FakeFinder : IFindMissingNumber
{
    public int FindMissingNumber(int[] nums) => 42; //stub
}

file sealed class InValidValidator : IValidator
{
    public bool IsValid(int[] nums) => false;
}

[TestClass]
public class MissingNumbersTests
{
    private Mock<IFindMissingNumber> _finder;
    private Mock<IValidator> _validator;


    [TestInitialize]
    public void Setup()
    {
        _finder = new Mock<IFindMissingNumber>();
        _validator = new Mock<IValidator>();
    }

    private static IFindMissingNumber[] All() =>
        [
        new MissingNumberSum(),
        new FindMissingNumberXor(),
        new MissingNumberHashset()
        ];

    //strategies test
    [TestMethod]
    public void All_MissingNumber_Finders_Find_Missing_Number_Correctly()
    {
        var nums = new[] { 9, 6, 4, 2, 3, 5, 7, 0, 1 };
        foreach (var f in All())
            Assert.AreEqual(8, f.FindMissingNumber(nums), f.GetType().Name);
    }

    //in case consumers have access to strategeis , we will have different results from service 
    // [TestMethod]
    // public void Finders_Return_Zero_For_Empty_Array()
    // {
    //     var nums = System.Array.Empty<int>();
    //     foreach (var f in All())
    //         Assert.AreEqual(0, f.FindMissingNumber(nums), f.GetType().Name);
    // }

    [TestMethod]
    public void MissingNumberService_Returns_Minus_One_For_Null_Invalid_Case_1()
    {
        _validator.Setup(v => v.IsValid(null)).Returns(false);
        var svc = new MissingNumberService(_finder.Object, _validator.Object);
        Assert.AreEqual(-1, svc.FindMissingNumber(null));
    }

    [TestMethod]
    public void MissingNumberService_Returns_Minus_One_For_Empty_Invalid_Case_2()
    {
        var nums = Array.Empty<int>();
        _validator.Setup(v => v.IsValid(new int[0])).Returns(false);
        var svc = new MissingNumberService(_finder.Object, _validator.Object);
        Assert.AreEqual(-1, svc.FindMissingNumber(nums));
    }

    [TestMethod]
    public void Delegates_To_Finder_When_Valid()
    {
        var nums = new[] { 0, 1, 3 };
        _validator.Setup(v => v.IsValid(nums)).Returns(true);
        _finder.Setup(f => f.FindMissingNumber(nums)).Returns(2);
        var svc = new MissingNumberService(_finder.Object, _validator.Object);
        var result = svc.FindMissingNumber(nums);
        Assert.AreEqual(2, result);
    }
}