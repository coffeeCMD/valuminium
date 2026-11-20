using System.Data;

namespace ValuminiumWS.ValuminiumORM
{
    public interface IDbContext
    {
        void OpenDb();
        void CloseDb();

        IDataReader Select(string sql);
        int Insert(string sql);
        int Update(string sql);
        int Delete(string sql);

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}