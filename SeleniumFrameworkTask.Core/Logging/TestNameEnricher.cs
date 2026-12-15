using NUnit.Framework;
using Serilog.Core;
using Serilog.Events;

namespace SeleniumFrameworkTask.Core.Logging
{
    public sealed class TestNameEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            string name;
            try
            {
                name = TestContext.CurrentContext.Test.Name;
            }
            catch
            {
                name = "n/a";
            }

            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("TestName", name));
        }
    }
}