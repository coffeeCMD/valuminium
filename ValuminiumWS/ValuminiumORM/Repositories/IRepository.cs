using System.Collections.Generic;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public interface IRepository<T>
    {
        List<T> GetAll();
        T GetById(int id);
        bool Insert(T item);
        bool Update(T item);
        bool Delete(int id);
    }
}