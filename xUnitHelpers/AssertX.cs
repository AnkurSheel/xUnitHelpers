using System.Collections.Generic;
using Xunit;
using Xunit.Sdk;
using xUnitHelpers.Exceptions;

namespace xUnitHelpers
{
    public static class AssertX
    {
        public static void Equal<T>(T expected, T actual, string userMessage)
        {
            try
            {
                Assert.Equal(expected, actual);
            }
            catch (EqualException exception)
            {
                throw new EqualException<T>(expected, actual, userMessage, exception.Message);
            }
        }

        public static void Contains<T>(T expectedValue, IReadOnlyCollection<T> collection, string userMessage)
        {
            try
            {
                Assert.Contains(expectedValue, collection);
            }
            catch (ContainsException exception)
            {
                throw new ContainsException<T>(expectedValue, collection, userMessage, exception.Message);
            }
        }
    }
}
