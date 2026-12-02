using System.Collections.Generic;
using Xunit;
using Xunit.Sdk;

namespace xUnitHelpers.Exceptions
{
    public class ContainsException<T> : XunitException
    {
        public ContainsException(T expectedValue, IReadOnlyCollection<T> collection, string userMessage)
            : this(expectedValue, collection, userMessage, GetAssertionMessage(expectedValue, collection))
        {
        }

        internal ContainsException(T expectedValue, IReadOnlyCollection<T> collection, string userMessage, string assertionMessage)
            : base(userMessage + "\n" + assertionMessage)
        {
            UserMessage = userMessage;
        }

        public string UserMessage { get; }

        private static string GetAssertionMessage(T expectedValue, IReadOnlyCollection<T> collection)
        {
            try
            {
                Assert.Contains(expectedValue, collection);
            }
            catch (Xunit.Sdk.ContainsException exception)
            {
                return exception.Message;
            }

            var value = expectedValue is null ? "null" : expectedValue.ToString() ?? "null";
            return Xunit.Sdk.ContainsException.ForCollectionItemNotFound(value, string.Join(", ", collection)).Message;
        }
    }
}
