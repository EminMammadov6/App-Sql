

using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        void Create(T entity);
        List<T> GetAll(params string[] includes);
        T? GetById(int id,params string[] includes);
        void Delete(T entity);
        void Update(T entity);



    }
}
