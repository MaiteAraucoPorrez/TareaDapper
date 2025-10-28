using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.QueryFilters;

namespace SocialMedia.Core.Interfaces
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllPostAsync(PostQueryFilter postQueryFilter);
        Task<IEnumerable<Post>> GetAllPostDapperAsync();
        Task<IEnumerable<PostComentariosUsersResponse>> GetPostCommentUserAsync();
        Task<IEnumerable<UsuarioSinComentarioResponse>> GetUsuariosSinComentariosAsync();
        Task<IEnumerable<Comentario3MesesResponse>> GetComentariosUltimos3MesesAsync();
        Task<IEnumerable<UsuarioComentadorResponse>> GetUsuariosComentanPostsDiferentesAsync();
        Task<IEnumerable<PostMenoresResponse>> GetPostsConComentariosMenoresAsync();
        Task<IEnumerable<DensidadComentariosResponse>> GetDensidadComentariosPorDiaAsync();

        Task<Post> GetPostAsync(int id);
        Task InsertPostAsync(Post post);
        Task UpdatePostAsync(Post post);
        Task DeletePostAsync(int id);
    }
}
