using tiny_url.Models;

namespace tiny_url.Repositories
{
    public interface IUrlRepository
    {
        Task<TinyUrl?> GetByCodeAsync(int code);
        Task<TinyUrl> GetByShortenCode(string code);
        Task<IEnumerable<TinyUrl>> GetAllPublicAsync();
        Task AddAsync(TinyUrl url);
        Task DeleteAsync(int code);
        Task IncrementClickAsync(int code);
        Task<IEnumerable<TinyUrl>> SearchAsync(string query);
    }
}
