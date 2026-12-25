using System.Collections.Generic;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public class MaterialRepository : Repository, IRepository<Material>
    {
        public MaterialRepository(IDbContext db) : base(db) { }

        public List<Material> GetAll()
        {
            string sql = "SELECT MaterialId, SupplierId, Name, MaterialType, Unit FROM Materials ORDER BY MaterialId ASC;";
            return ExecuteSelect(sql, _creators.MaterialCreator);
        }

        public Material GetById(int id)
        {
            string sql = $"SELECT MaterialId, SupplierId, Name, MaterialType, Unit FROM Materials WHERE MaterialId = {id};";
            return ExecuteSelectOne(sql, _creators.MaterialCreator);
        }

        public bool Insert(Material item)
        {
            string sql = $"INSERT INTO Materials (SupplierId, Name, MaterialType, Unit) VALUES ({item.SupplierId}, '{item.Name}', '{item.MaterialType}', '{item.Unit}');";
            return ExecuteInsert(sql);
        }

        public bool Update(Material item)
        {
            string sql = $"UPDATE Materials SET SupplierId = {item.SupplierId}, Name = '{item.Name}', MaterialType = '{item.MaterialType}', Unit = '{item.Unit}' WHERE MaterialId = {item.MaterialId};";
            return ExecuteUpdate(sql);
        }

        public bool Delete(int id)
        {
            string sql = $"DELETE FROM Materials WHERE MaterialId = {id};";
            return ExecuteDelete(sql);
        }
    }
}   