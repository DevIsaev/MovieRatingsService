using Microsoft.EntityFrameworkCore;
using MovieRatingsService.Domain.Domain.Entities;
using MovieRatingsService.Domain.Repositories.Abstractions;
using MovieRatingsService.Infrastructure.RepositoriesEF;

namespace MovieRatingsService.Infrastructure.EntityFramework.RepositoriesEF
{
    public class EfMovieRepository(ApplicationDbContext context)
                : EfRepository<Movie, Guid>(context), IMovieRepository
    {
        private readonly DbSet<Movie> _movies = context.Set<Movie>();

       
        public override async Task<Movie?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => await _movies
                .Include(m => m.CreatedByAdmin)
                .Include("Ratings.User")
                .Include("Reviews.User")
                .AsSplitQuery()
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        
        public async Task<IEnumerable<Movie>> GetActiveMoviesAsync(CancellationToken cancellationToken)
            => await _movies
                .AsNoTracking()
                .Include(m => m.CreatedByAdmin)
                .Include("Ratings")
                .Where(m => !m.IsDeleted)
                .ToListAsync(cancellationToken);

        
        public async Task<IEnumerable<Movie>> SearchByTitleAsync(string title, CancellationToken cancellationToken)
        {
            var movies = await GetActiveMoviesAsync(cancellationToken);

            return movies
                .Where(m => m.Title.Value.Contains(title, StringComparison.OrdinalIgnoreCase))
                .OrderBy(m => m.Title.Value)
                .ToList();
        }

        public async Task<IEnumerable<Movie>> GetByAdminAsync(Guid adminId, CancellationToken cancellationToken)
            => await _movies
                .AsNoTracking()
                .Include(m => m.CreatedByAdmin)
                .Include("Ratings")
                .Where(m => m.CreatedByAdmin.Id == adminId)
                .ToListAsync(cancellationToken);
    }
}
