using System.Net;

namespace CloudCanvas.Application.Common.Exceptions
{
    [Serializable]
    public class NotFoundException : CCBaseException {
        public NotFoundException()
        {
        }

        public NotFoundException(string? message) : base(message)
        {
        }

        public NotFoundException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}