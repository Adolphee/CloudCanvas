using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace CloudCanvas.Application.Posts.Comments.Commands.EditComment
{
    public sealed record EditCommentRequest
    {   public required string PostId {get; init;}
        public required string NewText { get; init; }
    }

    public sealed record EditCommentResponse
    {
        public required bool Success { get; init; } = false;
        public required HttpStatusCode StatusCode { get; init; } = HttpStatusCode.OK;
        public required CommentDTO Comment { get; init; }
    }

    public sealed record EditCommentCommand: IRequest<EditCommentResponse>
    {
        public required string CommentId {get; init; }
        public required EditCommentRequest Comment { get; init; }
        public required string PostId { get; init; }
        public string? OnBehalfOf { get; set; } // User who is requesting the edit, should be the owner
    }
}