# missing-numbers-app

1:applying solid principles
2:we have different versions of this project . possible improvememnts are :

- we can have fluent validator instead of manual checking in caller service (MissingNumberService)
- we can use Built-in Keyed dependency injection (.net 8+) and combination of (strategy + facyory)

3:I assume empty array should return -1 . in this case , the validation is being checked in service and does not delegated to strategies . actually its a business decision. but for real scenarios,we should not call the strategies directly. the strategies are internal details. and service defines the contract for all consumers. (we still can have strategy level of validatios also )
