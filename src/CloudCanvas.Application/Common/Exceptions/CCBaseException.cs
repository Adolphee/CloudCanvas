using System.Net;

namespace CloudCanvas.Application.Common.Exceptions
{
    [Serializable]
    public class CCBaseException : Exception {
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.NotFound;

        public CCBaseException()
        {
        }

        public CCBaseException(string? message) : base(message)
        {
        }

        public CCBaseException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}