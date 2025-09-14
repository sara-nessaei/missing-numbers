using System.ComponentModel.DataAnnotations;
using Interfaces;
using Services;
using Validations;

int[] nums = { 9, 6, 4, 2, 3, 5, 7, 0, 1 };
IFindMissingNumber finder = new MissingNumberSum();
IValidator validator = new Validations.Validator();
var service = new MissingNumberService(finder, validator);

Console.WriteLine("with using SumMissingNumberFinder , Missing: " + service.FindMissingNumber(nums));

service = new MissingNumberService(new FindMissingNumberXor(), validator);
Console.WriteLine("with using XOR method , Missing: " + service.FindMissingNumber(nums));

service = new MissingNumberService(new MissingNumberHashset(), validator);
Console.WriteLine("with using MissingNumberHashset , Missing: " + service.FindMissingNumber(nums));

Console.WriteLine("with using MissingNumberHashset , Missing: " + service.FindMissingNumber(null));
