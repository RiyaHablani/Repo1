using Microsoft.Extensions.Logging;
using Moq;

namespace WordWell.Tests.Utilities
{
    /// <summary>
    /// Helper class to create mock loggers for unit tests
    /// This makes it easy to create mock loggers without writing boilerplate code
    /// </summary>
    public static class MockLoggerHelper
    {
        /// <summary>
        /// Creates a mock logger for any type T
        /// </summary>
        public static Mock<ILogger<T>> CreateMockLogger<T>()
        {
            return new Mock<ILogger<T>>();
        }

        /// <summary>
        /// Creates a mock logger that verifies no errors were logged
        /// </summary>
        public static Mock<ILogger<T>> CreateMockLoggerWithNoErrors<T>()
        {
            var mockLogger = new Mock<ILogger<T>>();
            
            // Verify that no error logs were called
            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Never);

            return mockLogger;
        }

        /// <summary>
        /// Creates a mock logger that verifies an error was logged
        /// </summary>
        public static Mock<ILogger<T>> CreateMockLoggerWithError<T>()
        {
            var mockLogger = new Mock<ILogger<T>>();
            
            // Verify that at least one error log was called
            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);

            return mockLogger;
        }
    }
}

