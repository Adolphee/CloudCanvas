using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace CloudCanvas.Application.Common.Exceptions
{
    public class AuthorizationException : Exception {
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.Forbidden;

        public AuthorizationException()
        {
        }

        public AuthorizationException(string? message) : base(message)
        {
        }

        public AuthorizationException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}