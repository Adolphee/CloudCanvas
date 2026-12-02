using CloudCanvas.Application.Posts.Comments.Commands.AddComment;
using CloudCanvas.Application.Posts.Comments.Commands.EditComment;
using CloudCanvas.Application.Posts.Comments.Commands.RemoveComment;
using CloudCanvas.Application.Posts.Comments.Queries;
using CloudCanvas.Application.Posts.Galleries.Commands.CreateGallery;
using CloudCanvas.Application.Posts.Photos.Commands.CreatePhoto;
using CloudCanvas.Application.Posts.Photos.Commands.UploadFile;
using CloudCanvas.Application.Posts.Photos.Queries.GetAllPhotos;
using CloudCanvas.Application.Posts.Photos.Queries.GetPhotosByUser;
using CloudCanvas.Application.Posts.Queries.Existence;
using CloudCanvas.Application.Users.Commands.EnsureUserExists;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CloudCanvas.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblyContaining<UploadFileCommand>();
                cfg.RegisterServicesFromAssemblyContaining<CreatePhotoCommand>();
                cfg.RegisterServicesFromAssemblyContaining<AddCommentCommand>();
                cfg.RegisterServicesFromAssemblyContaining<CreateGalleryCommand>();
                cfg.RegisterServicesFromAssemblyContaining<EnsureUserExistsCommand>();

                cfg.RegisterServicesFromAssemblyContaining<EditCommentCommand>();
                cfg.RegisterServicesFromAssemblyContaining<RemoveCommentCommand>();
                cfg.RegisterServicesFromAssemblyContaining<GetCommentsByPostIdQuery>();
                cfg.RegisterServicesFromAssemblyContaining<VerifyPostExistsByIdQuery>();
                cfg.RegisterServicesFromAssemblyContaining<GetAllPhotosQuery>();
                cfg.RegisterServicesFromAssemblyContaining<GetUserPhotosQuery>();
            });

            services.Configure<JsonSerializerOptions>(options =>
            {
                options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });

            return services;
        }
    }
}
