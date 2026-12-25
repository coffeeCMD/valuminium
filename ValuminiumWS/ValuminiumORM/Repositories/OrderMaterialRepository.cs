using System.Collections.Generic;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public class OrderMaterialRepository : Repository, IRepository<OrderMaterial>
    {
        public OrderMaterialRepository(IDbContext db) : base(db) { }

        public List<OrderMaterial> GetAll()
        {
            string sql = "SELECT OrderId, MaterialId, Quantity, OrderedStatus FROM OrderMaterials ORDER BY OrderId ASC;";
            return ExecuteSelect(sql, _creators.OrderMaterialCreator);
        }

        public OrderMaterial GetById(int id)
        {
            string sql = $"SELECT OrderId, MaterialId, Quantity, OrderedStatus FROM OrderMaterials WHERE OrderId = {id};";
            return ExecuteSelectOne(sql, _creators.OrderMaterialCreator);
        }

        public bool Insert(OrderMaterial item)
        {
            string sql = $"INSERT INTO OrderMaterials (OrderId, MaterialId, Quantity, OrderedStatus) VALUES ({item.OrderId}, {item.MaterialId}, {item.Quantity}, '{item.OrderedStatus}');";
            return ExecuteInsert(sql);
        }

        public bool Update(OrderMaterial item)
        {
            string sql = $"UPDATE OrderMaterials SET Quantity = {item.Quantity}, OrderedStatus = '{item.OrderedStatus}' WHERE OrderId = {item.OrderId} AND MaterialId = {item.MaterialId};";
            return ExecuteUpdate(sql);
        }

        public bool Delete(int id)
        {
            string sql = $"DELETE FROM OrderMaterials WHERE OrderId = {id};";
            return ExecuteDelete(sql);
        }
    }
}