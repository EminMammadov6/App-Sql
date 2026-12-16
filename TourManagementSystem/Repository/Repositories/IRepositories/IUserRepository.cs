using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        User? GetByEmail(string email);
    }
}