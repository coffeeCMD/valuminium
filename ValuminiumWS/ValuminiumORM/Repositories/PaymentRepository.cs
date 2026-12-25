using System.Collections.Generic;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public class PaymentRepository : Repository, IRepository<Payment>
    {
        public PaymentRepository(IDbContext db) : base(db) { }

        public List<Payment> GetAll()
        {
            string sql = "SELECT PaymentId, OrderId, Amount, PaymentDate, PaymentType FROM Payments ORDER BY PaymentId ASC;";
            return ExecuteSelect(sql, _creators.PaymentCreator);
        }

        public Payment GetById(int id)
        {
            string sql = $"SELECT PaymentId, OrderId, Amount, PaymentDate, PaymentType FROM Payments WHERE PaymentId = {id};";
            return ExecuteSelectOne(sql, _creators.PaymentCreator);
        }

        public bool Insert(Payment item)
        {
            string sql = $"INSERT INTO Payments (OrderId, Amount, PaymentDate, PaymentType) VALUES ({item.OrderId}, {item.Amount}, '{item.PaymentDate:yyyy-MM-dd}', '{item.PaymentType}');";
            return ExecuteInsert(sql);
        }

        public bool Update(Payment item)
        {
            string sql = $"UPDATE Payments SET OrderId = {item.OrderId}, Amount = {item.Amount}, PaymentDate = '{item.PaymentDate:yyyy-MM-dd}', PaymentType = '{item.PaymentType}' WHERE PaymentId = {item.PaymentId};";
            return ExecuteUpdate(sql);
        }

        public bool Delete(int id)
        {
            string sql = $"DELETE FROM Payments WHERE PaymentId = {id};";
            return ExecuteDelete(sql);
        }
    }
}