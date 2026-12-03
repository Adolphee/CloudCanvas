using System.Net;

namespace CloudCanvas.Application.Common.Exceptions
{
    public class PostNotFoundException: NotFoundException
    {
        public PostNotFoundException(string? message) : base(message)
        {
            StatusCode = HttpStatusCode.NotFound;
        }
    }
}