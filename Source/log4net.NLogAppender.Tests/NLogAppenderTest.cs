using NUnit.Framework;
using System;
using System.Linq;

namespace log4net.Tests
{
    [TestFixture]
    public class NLogAppenderTest
    {
        private const string TestLoggerName = "TestLogger";
        private const string TestMessage = "Test Message";

        private readonly NLog.Targets.MemoryTarget _memoryTarget = new NLog.Targets.MemoryTarget();

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            NLog.Config.SimpleConfigurator.ConfigureForTargetLogging(_memoryTarget, NLog.LogLevel.Trace);

            log4net.NLogAppender.Initialize();

            // Enable Trace level logging in Log4Net
            var hierarchy = (log4net.Repository.Hierarchy.Hierarchy)log4net.LogManager.GetRepository();
            hierarchy.Root.Level = log4net.Core.Level.Trace;
        }

        [SetUp]
        public void Setup()
        {
            _memoryTarget.Logs.Clear();
        }

        [Test]
        public void When_LogTrace_Then_Success()
            => TestLog(
                (log, message) => log.Logger.Log(typeof(NLogAppenderTest), log4net.Core.Level.Trace, message, null),
                "TRACE");

        [Test]
        public void When_LogDebug_Then_Success()
            => TestLog((log, message) => log.Debug(message), "DEBUG");

        [Test]
        public void When_LogInfo_Then_Success()
            => TestLog((log, message) => log.Info(message), "INFO");

        [Test]
        public void When_LogWarn_Then_Success()
            => TestLog((log, message) => log.Warn(message), "WARN");

        [Test]
        public void When_LogError_Then_Success()
            => TestLog((log, message) => log.Error(message), "ERROR");

        [Test]
        public void When_LogFatal_Then_Success()
            => TestLog((log, message) => log.Fatal(message), "FATAL");

        public void TestLog(Action<ILog, string> writeLogMessage, string logLevel)
        {
            var log = log4net.LogManager.GetLogger(TestLoggerName);

            writeLogMessage.Invoke(log, TestMessage);

            Assert.That(_memoryTarget.Logs.Count, Is.EqualTo(1));
            Assert.That(_memoryTarget.Logs.Single(), Does.Contain($"|{logLevel}|{TestLoggerName}|{TestMessage}"));
        }
    }
}