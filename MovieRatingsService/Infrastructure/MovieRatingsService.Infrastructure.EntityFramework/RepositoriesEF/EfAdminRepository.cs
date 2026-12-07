using Microsoft.EntityFrameworkCore;
using MovieRatingsService.Domain.Domain.Entities;
using MovieRatingsService.Domain.Repositories.Abstractions;
using MovieRatingsService.Infrastructure.RepositoriesEF;

namespace MovieRatingsService.Infrastructure.EntityFramework.RepositoriesEF
{
    public class EfAdminRepository(ApplicationDbContext context)
            : EfRepository<Admin, Guid>(context), IAdminRepository
    {
        private readonly DbSet<Admin> _admins = context.Set<Admin>();

       
        public override async Task<Admin?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => await _admins
                .Include("CreatedMovies")
                .Include("DeletedRatings")
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task<Admin?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
        {
            var admins = await _admins
                .Include("CreatedMovies")
                .Include("DeletedRatings")
                .ToListAsync(cancellationToken);

            return admins.FirstOrDefault(a => a.Username.Value == username);
        }
    }
}
