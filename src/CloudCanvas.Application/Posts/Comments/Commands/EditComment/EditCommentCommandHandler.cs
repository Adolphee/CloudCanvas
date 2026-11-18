using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CloudCanvas.Application.Abstractions.Persistence;
using CloudCanvas.Application.Common.Exceptions;
using CloudCanvas.Domain.Posts.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace CloudCanvas.Application.Posts.Comments.Commands.EditComment
{
    public sealed class EditCommentCommandHandler: IRequestHandler<EditCommentCommand, EditCommentResponse>
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository<Post> _postRepository;
        private readonly ILogger<EditCommentCommandHandler> _logger;

        public EditCommentCommandHandler(ICommentRepository commentRepository, IPostRepository<Post> postRepository, ILogger<EditCommentCommandHandler> logger)
        {
            _commentRepository = commentRepository;
            _postRepository = postRepository;
            _logger = logger;
        }

        public async Task<EditCommentResponse> Handle(EditCommentCommand cmd, CancellationToken cancellation)
        {
            bool postExists = await _postRepository.ExistsAsync(cmd.PostId, cancellation); // Ensure the post exists before editing a comment
            var cmtExists = await _commentRepository.ExistsAsync(cmd.CommentId, cancellation);
            
            if (!postExists) throw new NotFoundException($"Post with ID '{cmd.PostId}' not found.");
            if (!cmtExists) throw new NotFoundException($"Comment with ID '{cmd.CommentId}' not found.");
            var comment = (await _commentRepository.SingleAsync(cmd.CommentId, cancellation))!;
            if (cmd.OnBehalfOf != comment.UserId) throw new AuthorizationException($"Forbidden: Edit Comment '{cmd.CommentId}' by user '{cmd.OnBehalfOf}'.");
            
            comment.Text = cmd.Comment.NewText;
            comment.SetModifiedOn();

            return new EditCommentResponse
            {
                Success = await _commentRepository.EditCommentAsync(comment, cancellation),
                StatusCode = System.Net.HttpStatusCode.NoContent,
                Comment = comment.ToProjection()
            };
        }
    }
}