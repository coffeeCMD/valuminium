using System.Collections.Generic;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public class ClientRepository : Repository, IRepository<Client>
    {
        public ClientRepository(IDbContext db) : base(db) { }

        public List<Client> GetAll()
        {
            string sql = "SELECT ClientId, FirstName, LastName, Phone, Address FROM Clients ORDER BY ClientId ASC;";
            return ExecuteSelect(sql, _creators.ClientCreator);
        }

        public Client GetById(int id)
        {
            string sql = $"SELECT ClientId, FirstName, LastName, Phone, Address FROM Clients WHERE ClientId = {id};";
            return ExecuteSelectOne(sql, _creators.ClientCreator);
        }

        public bool Insert(Client item)
        {
            string sql = $"INSERT INTO Clients (FirstName, LastName, Phone, Address) VALUES ('{item.FirstName}', '{item.LastName}', '{item.Phone}', '{item.Address}');";
            return ExecuteInsert(sql);
        }

        public bool Update(Client item)
        {
            string sql = $"UPDATE Clients SET FirstName = '{item.FirstName}', LastName = '{item.LastName}', Phone = '{item.Phone}', Address = '{item.Address}' WHERE ClientId = {item.ClientId};";
            return ExecuteUpdate(sql);
        }

        public bool Delete(int id)
        {
            string sql = $"DELETE FROM Clients WHERE ClientId = {id};";
            return ExecuteDelete(sql);
        }
    }
}