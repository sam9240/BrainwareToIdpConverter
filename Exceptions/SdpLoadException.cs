using System;

namespace BrainwareToIdpConverter.Exceptions
{
    public class SdpLoadException : Exception
    {
        public SdpLoadException(string message) : base(message)
        {
        }

        public SdpLoadException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
