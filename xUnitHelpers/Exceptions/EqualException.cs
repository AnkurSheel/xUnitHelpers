using Xunit.Sdk;

namespace xUnitHelpers.Exceptions
{
    public class EqualException<T> : XunitException
    {
        public EqualException(T expected, T actual, string userMessage)
            : this(expected, actual, userMessage, Xunit.Sdk.EqualException.ForMismatchedValues(expected, actual, null).Message)
        {
        }

        internal EqualException(T expected, T actual, string userMessage, string assertionMessage)
            : base(userMessage + "\n" + assertionMessage)
        {
            UserMessage = userMessage;
        }

        public string UserMessage { get; }
    }
}
