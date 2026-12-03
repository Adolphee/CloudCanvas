using System.Net;
using CloudCanvas.Application.Common;
using CloudCanvas.Application.Common.Exceptions;
using CloudCanvas.Application.Posts.Comments.Commands.AddComment;
using CloudCanvas.Application.Posts.Comments.Commands.EditComment;
using CloudCanvas.Application.Posts.Comments.Commands.RemoveComment;
using CloudCanvas.Application.Posts.Comments.Queries;
using CloudCanvas.Application.Posts.Queries.Existence;
using CloudCanvas.Application.Posts.Queries.GetPostById;
using CloudCanvas.Application.Users.Commands.EnsureUserExists;

namespace CloudCanvas.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class CommentsController(ISender sender, ILogger<PhotosController> logger) : ControllerBase
    {
        private readonly ISender _sender = sender;
        private readonly ILogger<PhotosController> _logger = logger;

        [HttpGet("{postId:guid}")]
        public async Task<ActionResult<List<string>>> GetComments([FromRoute] Guid postId)
        {
            if (await _sender.Send(new VerifyPostExistsByIdQuery(postId.ToString())))
            {
                var comments = await _sender.Send(new GetCommentsByPostIdQuery(postId.ToString()));
                return Ok(comments);
            }
            return NotFound($"Post with ID '{postId}' not found.");
        }

        [HttpPost("{postId:guid}")]
        public async Task<ActionResult<string>> AddComment([FromRoute] Guid postId, [FromBody] string commentText, CancellationToken cancellationToken)
        {
            Validate.StringValue(nameof(postId), postId.ToString());
            Validate.StringValue(nameof(commentText), commentText);
            commentText = commentText.Trim();
            var post = await _sender.Send(new GetPostByIdRequest(postId.ToString())); // Ensure the post exists before adding a comment
            if (!post.Exists) return NotFound($"Post with ID '{postId}' not found.");

            var appUser = (await _sender.Send(new EnsureUserExistsCommand(User.ToAppUser()), cancellationToken)).User;
            AddCommentCommand command = new()
            {
                UserId = appUser.Id,
                PostId = postId.ToString(),
                Text = commentText,
                Creator = appUser.ToCreator()
            };
            var res = await _sender.Send(command);
            return res.Success ? Created() : BadRequest(); // could use more clarification
        }

        [HttpPut("{commentId:guid}")]
        public async Task<ActionResult<EditCommentResponse>> EditComment([FromRoute] Guid commentId, [FromBody] EditCommentRequest req, CancellationToken cancellationToken)
        {
            var normal_id = commentId.ToString();
            string normal_newText = req.NewText.Trim();
            try
            {
                Validate.StringValue(nameof(req.NewText), normal_newText);
                Validate.StringValue(nameof(commentId), normal_id);
            } catch (InvalidArgumentException e){ return BadRequest($"Comment ID and/or newText are invalid for this operation.{e.Message}"); }

            try
            {
                var res = await _sender.Send(new EditCommentCommand()
                { 
                    CommentId = commentId.ToString(),
                    PostId = req.PostId,
                    Comment = new()
                    {
                        PostId = req.PostId.Trim(),
                        NewText = normal_newText
                    },
                    OnBehalfOf = User.GetObjectId() // EDIT on behalf of current user
                });
                return ProcessReturn(res.StatusCode);
            } catch (CCBaseException e) { return ProcessException(e); }
        }

        [HttpDelete("{commentId:guid}")]
        public async Task<ActionResult> DeleteComment([FromRoute] Guid commentId)
        {
            var res = await _sender.Send(new RemoveCommentCommand { CommentId = commentId.ToString(), OnBehalfOf = User.ToAppUser().Id });
            return ProcessReturn(res.StatusCode); // Assuming the deletion was successful
        }

        private ActionResult ProcessException(CCBaseException e)
        {
            switch(e.StatusCode)
            {
                case HttpStatusCode.NotFound: return NotFound(e.Message);
                case HttpStatusCode.Unauthorized: return Unauthorized(e.Message);
                case HttpStatusCode.Forbidden: return Forbid("You have no right to perform this operation.");
            }
            return BadRequest(e.Message); // Can be misleading, should come up with better
        }

        private ActionResult ProcessReturn(HttpStatusCode code, string message = "")
        {
            switch(code)
            {
                case HttpStatusCode.NotFound: return NotFound(message);
                case HttpStatusCode.Unauthorized: return Unauthorized("You have no right to perform this operation.");
                case HttpStatusCode.Forbidden: return Forbid("Forbidden operation.");
                case HttpStatusCode.NoContent: return NoContent();
                case HttpStatusCode.BadRequest: return BadRequest(message);
                case HttpStatusCode.Created: return Created();
                case HttpStatusCode.OK: return Ok(message);
            }
            return BadRequest(message); // Can be misleading, should come up with better
        }

    }

}