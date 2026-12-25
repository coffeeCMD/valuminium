using System.Collections.Generic;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public class SupplierRepository : Repository, IRepository<Supplier>
    {
        public SupplierRepository(IDbContext db) : base(db) { }

        public List<Supplier> GetAll()
        {
            string sql = "SELECT SupplierId, Name, Phone FROM Suppliers ORDER BY SupplierId ASC;";
            return ExecuteSelect(sql, _creators.SupplierCreator);
        }

        public Supplier GetById(int id)
        {
            string sql = $"SELECT SupplierId, Name, Phone FROM Suppliers WHERE SupplierId = {id};";
            return ExecuteSelectOne(sql, _creators.SupplierCreator);
        }

        public bool Insert(Supplier item)
        {
            string sql = $"INSERT INTO Suppliers (Name, Phone) VALUES ('{item.Name}', '{item.Phone}');";
            return ExecuteInsert(sql);
        }

        public bool Update(Supplier item)
        {
            string sql = $"UPDATE Suppliers SET Name = '{item.Name}', Phone = '{item.Phone}' WHERE SupplierId = {item.SupplierId};";
            return ExecuteUpdate(sql);
        }

        public bool Delete(int id)
        {
            string sql = $"DELETE FROM Suppliers WHERE SupplierId = {id};";
            return ExecuteDelete(sql);
        }
    }
}