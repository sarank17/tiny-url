using Microsoft.EntityFrameworkCore;
using tiny_url.Models;

namespace tiny_url.Repositories
{
    public class UrlRepository : IUrlRepository
    {
        private readonly AppDbContext _context;
        public UrlRepository(AppDbContext context) => _context = context;

        public async Task<TinyUrl?> GetByCodeAsync(int code) =>
            await _context.Urls.FirstOrDefaultAsync(u => u.Id == code);

        public async Task<IEnumerable<TinyUrl>> GetAllPublicAsync() =>
            await _context.Urls.Where(u => !u.IsPrivate).OrderByDescending(u => u.CreatedAt).ToListAsync();

        public async Task AddAsync(TinyUrl url)
        {
            _context.Urls.Add(url);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int code)
        {
            var urrr = await _context.Urls.ToListAsync();
            var url = await GetByCodeAsync(code);
            if (url != null)
            {
                _context.Urls.Remove(url);
                await _context.SaveChangesAsync();
            }
        }

        public async Task IncrementClickAsync(int code)
        {
            var url = await GetByCodeAsync(code);
            if (url != null)
            {
                url.ClickCount++;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TinyUrl>> SearchAsync(string query) =>
            await _context.Urls.Where(u => u.OriginalUrl.Contains(query) || u.ShortCode.Contains(query)).ToListAsync();

        public async Task<TinyUrl> GetByShortenCode(string code) =>
            await _context.Urls.FirstOrDefaultAsync(u => u.ShortCode == code);
   
    }
}
