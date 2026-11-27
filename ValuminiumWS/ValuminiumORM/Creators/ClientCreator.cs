using System.Data;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM
{
    public class ClientCreator : IModelCreater<Client>
    {
        public Client CreateModel(IDataReader reader)
        {
            return new Client
            {
                ClientId = Convert.ToInt32(reader["ClientId"]),
                FirstName = Convert.ToString(reader["FirstName"])!,
                LastName = Convert.ToString(reader["LastName"])!,
                Phone = Convert.ToString(reader["Phone"])!,
                Address = Convert.ToString(reader["Address"])
            };
        }
    }
}