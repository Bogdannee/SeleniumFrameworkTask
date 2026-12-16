using NUnit.Framework;
using NUnit.Framework.Constraints;
using Serilog;
using SeleniumFrameworkTask.Core.Reporting;

namespace SeleniumFrameworkTask.Core.Assertions
{
    public static class Verify
    {
        private static readonly ILogger Logger = Log.ForContext(typeof(Verify));

        public static void That<T>(T actual, IResolveConstraint constraint, string message)
        {
            var expected = constraint.Resolve().Description;

            try
            {
                Assert.That(actual, constraint, message);
            }
            catch (AssertionException ex)
            {
                Logger.Error("FAIL: {Message} | expected: {Expected} | actual: {Actual}", message, expected, actual);
                ReportManager.Fail($"{message} | expected: {expected} | actual: {actual}");
                throw;
            }

            Logger.Information("PASS: {Message} | expected: {Expected} | actual: {Actual}", message, expected, actual);
            ReportManager.Pass($"{message} | expected: {expected} | actual: {actual}");
        }
    }
}