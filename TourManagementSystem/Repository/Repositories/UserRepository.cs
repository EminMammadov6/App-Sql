using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository() : base(new Data.AppDbContext())
        {
        }

        public User? GetByEmail(string email)
        {
            string normalizedEmail = email.Trim().ToLowerInvariant();

            return _dbSet
                .FirstOrDefault(u => u.Email == normalizedEmail);
        }
    }
}