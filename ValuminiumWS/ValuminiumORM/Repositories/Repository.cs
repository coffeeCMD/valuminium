using System.Collections.Generic;
using System.Data;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public abstract class Repository
    {
        protected readonly IDbContext _db;
        protected readonly UOWModelCreators _creators;

        public Repository(IDbContext db)
        {
            _db = db;
            _creators = new UOWModelCreators();
        }

        protected List<T> ExecuteSelect<T>(string sql, IModelCreater<T> creator)
        {
            List<T> list = new List<T>();

            try
            {
                _db.OpenDb();
                using (IDataReader reader = _db.Select(sql))
                {
                    while (reader.Read())
                    {
                        list.Add(creator.CreateModel(reader));
                    }
                }
            }
            finally
            {
                _db.CloseDb();
            }

            return list;
        }

        protected T ExecuteSelectOne<T>(string sql, IModelCreater<T> creator)
        {
            T item = default(T);

            try
            {
                _db.OpenDb();
                using (IDataReader reader = _db.Select(sql))
                {
                    if (reader.Read())
                    {
                        item = creator.CreateModel(reader);
                    }
                }
            }
            finally
            {
                _db.CloseDb();
            }

            return item;
        }

        protected bool ExecuteInsert(string sql)
        {
            try
            {
                _db.OpenDb();
                return _db.Insert(sql) > 0;
            }
            finally
            {
                _db.CloseDb();
            }
        }

        protected bool ExecuteUpdate(string sql)
        {
            try
            {
                _db.OpenDb();
                return _db.Update(sql) > 0;
            }
            finally
            {
                _db.CloseDb();
            }
        }

        protected bool ExecuteDelete(string sql)
        {
            try
            {
                _db.OpenDb();
                return _db.Delete(sql) > 0;
            }
            finally
            {
                _db.CloseDb();
            }
        }
    }
}