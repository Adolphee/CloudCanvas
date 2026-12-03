using CloudCanvas.Application.Abstractions.Persistence;
using CloudCanvas.Application.Common;
using CloudCanvas.Domain.Posts.Entities;
using Microsoft.Extensions.Logging;

namespace CloudCanvas.Application.Posts.Queries.Existence
{
    public sealed record VerifyPostExistsByIdQuery(string postId) : IRequest<bool>;
    public sealed class VerifyPostExistsByIdQueryHandler(IPostRepository<Post> postRepository, ILogger<VerifyPostExistsByIdQueryHandler> logger) : IRequestHandler<VerifyPostExistsByIdQuery, bool>
    {
        public readonly IPostRepository<Post> _postRepository = postRepository;
        public readonly ILogger<VerifyPostExistsByIdQueryHandler> _logger = logger;
        public Task<bool> Handle(VerifyPostExistsByIdQuery request, CancellationToken cancellationToken)
        {
            Validate.StringValue(nameof(request.postId), request.postId);
            return _postRepository.ExistsAsync(request.postId, cancellationToken);
        }
    }
}