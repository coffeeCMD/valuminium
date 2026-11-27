using System.Data;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM
{
    public class SupplierCreator : IModelCreater<Supplier>
    {
        public Supplier CreateModel(IDataReader reader)
        {
            return new Supplier
            {
                SupplierId = Convert.ToInt32(reader["SupplierId"]),
                Name = Convert.ToString(reader["Name"])!,
                Phone = Convert.ToString(reader["Phone"])
            };
        }
    }
}