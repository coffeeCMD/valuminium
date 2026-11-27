using System.Data;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM
{
    public class ProductTypeCreator : IModelCreater<ProductType>
    {
        public ProductType CreateModel(IDataReader reader)
        {
            return new ProductType
            {
                ProductTypeId = Convert.ToInt32(reader["ProductTypeId"]),
                Name = Convert.ToString(reader["Name"])!,
                Description = Convert.ToString(reader["Description"])
            };
        }
    }
}