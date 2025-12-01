Tests and quality summary:
- Line coverage:			99.7% (1721 of 1726)
- Branch coverage			89.7% (79 of 88)
- Cyclomatic complexity:	30
- Crap score:				15
- NPath complexity:			200

Could be improved:
- Include current hourly rate in time report to avoid mess if employee returns with different salary;
- Check if employee has open contract on time reporting
- Hourly rate is more applicable to contract rather than employee
- Avoid double conversion in SDK
- Add in-memory database
- Add environment variables as appsettings (respecting 12 factor app)
- XML docs for public DTOs to make OpenAPI doc more exhaustive

KNOWN ISSUES:
- Forgot that starting from C# 7.0 async may have any return type so could get rid 
  of adapter in SDK and ugly AwaitAsyncTask() and double conversion at once
- Minimal APIs could be used but as it is a test task left it maximum informative
