using Microsoft.EntityFrameworkCore;
using MovieRatingsService.Domain.Domain.Entities;
using MovieRatingsService.Domain.Domain.Enums;
using MovieRatingsService.Domain.Repositories.Abstractions;
using MovieRatingsService.Infrastructure.RepositoriesEF;

namespace MovieRatingsService.Infrastructure.EntityFramework.RepositoriesEF
{
    public class EfReviewRepository(ApplicationDbContext context)
                : EfRepository<Review, Guid>(context), IReviewRepository
    {
        private readonly DbSet<Review> _reviews = context.Set<Review>();

        
        public override async Task<Review?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => await _reviews
                .Include(r => r.User)
                .Include(r => r.Movie)
                .Include(r => r.HiddenByAdmin)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        
        public async Task<Review?> GetByUserAndMovieAsync(Guid userId, Guid movieId, CancellationToken cancellationToken)
            => await _reviews
                .Include(r => r.User)
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(
                    r => r.User.Id == userId && r.Movie.Id == movieId && r.Status == ReviewStatus.Active,
                    cancellationToken);

        public async Task<IEnumerable<Review>> GetActiveByMovieAsync(Guid movieId, CancellationToken cancellationToken)
            => await _reviews
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Movie)
                .Where(r => r.Movie.Id == movieId && r.Status == ReviewStatus.Active)
                .ToListAsync(cancellationToken);

        public async Task<IEnumerable<Review>> GetByUserAsync(Guid userId, CancellationToken cancellationToken)
            => await _reviews
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Movie)
                .Where(r => r.User.Id == userId)
                .ToListAsync(cancellationToken);
    }
}
