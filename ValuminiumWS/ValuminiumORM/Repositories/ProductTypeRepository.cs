using System.Collections.Generic;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public class ProductTypeRepository : Repository, IRepository<ProductType>
    {
        public ProductTypeRepository(IDbContext db) : base(db) { }

        public List<ProductType> GetAll()
        {
            string sql = "SELECT ProductTypeId, Name, Description FROM ProductTypes ORDER BY ProductTypeId ASC;";
            return ExecuteSelect(sql, _creators.ProductTypeCreator);
        }

        public ProductType GetById(int id)
        {
            string sql = $"SELECT ProductTypeId, Name, Description FROM ProductTypes WHERE ProductTypeId = {id};";
            return ExecuteSelectOne(sql, _creators.ProductTypeCreator);
        }

        public bool Insert(ProductType item)
        {
            string sql = $"INSERT INTO ProductTypes (Name, Description) VALUES ('{item.Name}', '{item.Description}');";
            return ExecuteInsert(sql);
        }

        public bool Update(ProductType item)
        {
            string sql = $"UPDATE ProductTypes SET Name = '{item.Name}', Description = '{item.Description}' WHERE ProductTypeId = {item.ProductTypeId};";
            return ExecuteUpdate(sql);
        }

        public bool Delete(int id)
        {
            string sql = $"DELETE FROM ProductTypes WHERE ProductTypeId = {id};";
            return ExecuteDelete(sql);
        }
    }
}