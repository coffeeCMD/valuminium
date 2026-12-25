using System.Collections.Generic;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public class OrderRepository : Repository, IRepository<Order>
    {
        public OrderRepository(IDbContext db) : base(db) { }

        public List<Order> GetAll()
        {
            string sql = "SELECT OrderId, ClientId, HandledByUserId, ProductTypeId, Description, Measurements, Color, Price, OrderDate, Status FROM Orders ORDER BY OrderId ASC;";
            return ExecuteSelect(sql, _creators.OrderCreator);
        }

        public Order GetById(int id)
        {
            string sql = $"SELECT OrderId, ClientId, HandledByUserId, ProductTypeId, Description, Measurements, Color, Price, OrderDate, Status FROM Orders WHERE OrderId = {id};";
            return ExecuteSelectOne(sql, _creators.OrderCreator);
        }

        public bool Insert(Order item)
        {
            string sql = $"INSERT INTO Orders (ClientId, HandledByUserId, ProductTypeId, Description, Measurements, Color, Price, OrderDate, Status) VALUES ({item.ClientId}, {item.HandledByUserId}, {item.ProductTypeId}, '{item.Description}', '{item.Measurements}', '{item.Color}', {item.Price}, '{item.OrderDate:yyyy-MM-dd}', '{item.Status}');";
            return ExecuteInsert(sql);
        }

        public bool Update(Order item)
        {
            string sql = $"UPDATE Orders SET ClientId = {item.ClientId}, HandledByUserId = {item.HandledByUserId}, ProductTypeId = {item.ProductTypeId}, Description = '{item.Description}', Measurements = '{item.Measurements}', Color = '{item.Color}', Price = {item.Price}, OrderDate = '{item.OrderDate:yyyy-MM-dd}', Status = '{item.Status}' WHERE OrderId = {item.OrderId};";
            return ExecuteUpdate(sql);
        }

        public bool Delete(int id)
        {
            string sql = $"DELETE FROM Orders WHERE OrderId = {id};";
            return ExecuteDelete(sql);
        }
    }
}