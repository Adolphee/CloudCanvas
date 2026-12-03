using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CloudCanvas.Application.Abstractions.Projection;
using CloudCanvas.Application.Common;
using Microsoft.Extensions.Logging;

namespace CloudCanvas.Application.Posts.Comments.Queries
{
    public sealed record VerifyCommentExistenceByIdQuery(string commentId) : IRequest<bool>;
    public sealed class VerifyCommentExistenceByIdQueryHandler(ICommentRepository commentRepository, ILogger<VerifyCommentExistenceByIdQueryHandler> logger) : IRequestHandler<VerifyCommentExistenceByIdQuery, bool>
    {
        private readonly ICommentRepository _commentRepository = commentRepository;
        private readonly ILogger<VerifyCommentExistenceByIdQueryHandler> _logger = logger;

        public async Task<bool> Handle(VerifyCommentExistenceByIdQuery query, CancellationToken cancellationToken)
        {
            Validate.StringValue(nameof(query.commentId), query.commentId);
            return await _commentRepository.ExistsAsync(query.commentId, cancellationToken);
        }
    }
}