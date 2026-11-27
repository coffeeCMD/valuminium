using System.Data;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM.Creators
{
    public class UserCreator : IModelCreater<User>
    {
        public User CreateModel(IDataReader reader)
        {
            return new User
            {
                UserId = Convert.ToInt32(reader["UserId"]),
                FullName = Convert.ToString(reader["FullName"])!,
                Phone = Convert.ToString(reader["Phone"])!,
                Email = Convert.ToString(reader["Email"])!,
                PasswordHash = Convert.ToString(reader["PasswordHash"])!,
                Role = Enum.Parse<UserRole>(Convert.ToString(reader["Role"])!)
            };
        }
    }
}