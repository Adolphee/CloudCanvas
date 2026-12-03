using CloudCanvas.Application.Posts.Comments;
using CloudCanvas.Application.Posts.Comments.Commands.EditComment;
using CloudCanvas.Domain.Posts.Entities;

namespace CloudCanvas.Application.Common.Mapping
{
    public static class CommentMappings
    {
        public static CommentDTO ToProjection(this Comment comment, string AuthorDisplayName = Unknown.DisplayName)
        {
            return new()
            {
                Id = comment.Id,
                Text = comment.Text,
                Username = comment.UserDisplayName ?? AuthorDisplayName,
                UserId = comment.UserId,
                CreatedOn = comment.CreatedOn,
                ModifiedOn = comment.ModifiedOn
            };
        }

        public static EditCommentCommand ToEditCommentCommand(this EditCommentRequest req, string commentId, string onBehalfOf)
        {
            var modifications = new EditCommentRequest()
            {
                PostId = req.PostId.Trim().Normalize(),
                NewText = req.NewText.Trim().Normalize()
            };

            return new EditCommentCommand()
            { 
                CommentId = commentId.Trim().Normalize(),
                PostId = req.PostId.Trim().Normalize(),
                Comment = modifications,
                OnBehalfOf = onBehalfOf // EDIT on behalf of current user
            };
        }
    }
}