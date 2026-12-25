using System.Collections.Generic;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Repositories
{
    public class UserRepository : Repository, IRepository<User>
    {
        public UserRepository(IDbContext db) : base(db) { }

        public List<User> GetAll()
        {
            string sql = "SELECT UserId, FullName, Phone, Email, PasswordHash, Role FROM Users ORDER BY UserId ASC;";
            return ExecuteSelect(sql, _creators.UserCreator);
        }

        public User GetById(int id)
        {
            string sql = $"SELECT UserId, FullName, Phone, Email, PasswordHash, Role FROM Users WHERE UserId = {id};";
            return ExecuteSelectOne(sql, _creators.UserCreator);
        }

        public bool Insert(User item)
        {
            string sql = $"INSERT INTO Users (FullName, Phone, Email, PasswordHash, Role) VALUES ('{item.FullName}', '{item.Phone}', '{item.Email}', '{item.PasswordHash}', '{item.Role}');";
            return ExecuteInsert(sql);
        }

        public bool Update(User item)
        {
            string sql = $"UPDATE Users SET FullName = '{item.FullName}', Phone = '{item.Phone}', Email = '{item.Email}', PasswordHash = '{item.PasswordHash}', Role = '{item.Role}' WHERE UserId = {item.UserId};";
            return ExecuteUpdate(sql);
        }

        public bool Delete(int id)
        {
            string sql = $"DELETE FROM Users WHERE UserId = {id};";
            return ExecuteDelete(sql);
        }
    }
}