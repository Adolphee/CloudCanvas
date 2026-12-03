using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;

namespace CloudCanvas.Application.Posts.Comments.Commands.RemoveComment
{
    public sealed record RemoveCommentResponse: IRequest
    {
        public required bool Success {get; init; } = true;
        public required HttpStatusCode StatusCode {get; init; } = HttpStatusCode.NoContent;
    }

    public sealed record RemoveCommentCommand: IRequest<RemoveCommentResponse> {
        public required string CommentId { get; init; }
        public required string OnBehalfOf { get; init; }        
    }

    public class RemoveCommentCommandHandler(ICommentRepository commentRepo, ILogger<RemoveCommentCommand> logger) : IRequestHandler<RemoveCommentCommand, RemoveCommentResponse>
    {
        private readonly ICommentRepository _commentRepo = commentRepo;
        private readonly ILogger _logger = logger;
        public async Task<RemoveCommentResponse> Handle(RemoveCommentCommand req, CancellationToken cancellation)
        {
            var canDelete = await _commentRepo.SingleAsync(req.CommentId, cancellation);
            var res = await _commentRepo.DeleteCommentAsync(req.CommentId, default, cancellation);
            return new()
            {
                Success = res,
                StatusCode = res? HttpStatusCode.NoContent : HttpStatusCode.NotFound
            };
        }
    }
}