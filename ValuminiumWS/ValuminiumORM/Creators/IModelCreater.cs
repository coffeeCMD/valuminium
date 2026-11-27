using System.Data;

namespace ValuminiumWS.ValuminiumORM
{
    public interface IModelCreater<T>
    {
        T CreateModel(IDataReader reader);
    }
}