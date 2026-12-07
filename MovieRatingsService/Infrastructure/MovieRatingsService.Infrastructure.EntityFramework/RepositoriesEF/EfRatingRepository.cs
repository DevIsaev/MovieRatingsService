using Microsoft.EntityFrameworkCore;
using MovieRatingsService.Domain.Domain.Entities;
using MovieRatingsService.Domain.Repositories.Abstractions;
using MovieRatingsService.Infrastructure.RepositoriesEF;

namespace MovieRatingsService.Infrastructure.EntityFramework.RepositoriesEF
{
    public class EfRatingRepository(ApplicationDbContext context)
                : EfRepository<Rating, Guid>(context), IRatingRepository
    {
        private readonly DbSet<Rating> _ratings = context.Set<Rating>();

        public override async Task<Rating?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => await _ratings
                .Include(r => r.User)
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        
        public async Task<Rating?> GetByUserAndMovieAsync(Guid userId, Guid movieId, CancellationToken cancellationToken)
            => await _ratings
                .Include(r => r.User)
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(
                    r => r.User.Id == userId && r.Movie.Id == movieId && r.DeletedAt == null,
                    cancellationToken);

        public async Task<IEnumerable<Rating>> GetActiveByMovieAsync(Guid movieId, CancellationToken cancellationToken)
            => await _ratings
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Movie)
                .Where(r => r.Movie.Id == movieId && r.DeletedAt == null)
                .ToListAsync(cancellationToken);

        public async Task<IEnumerable<Rating>> GetActiveByUserAsync(Guid userId, CancellationToken cancellationToken)
            => await _ratings
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Movie)
                .Where(r => r.User.Id == userId && r.DeletedAt == null)
                .ToListAsync(cancellationToken);
    }
}
