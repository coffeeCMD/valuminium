using System.Data;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM
{
    public class OrderMaterialCreator : IModelCreater<OrderMaterial>
    {
        public OrderMaterial CreateModel(IDataReader reader)
        {
            return new OrderMaterial
            {
                OrderId = Convert.ToInt32(reader["OrderId"]),
                MaterialId = Convert.ToInt32(reader["MaterialId"]),
                Quantity = Convert.ToDouble(reader["Quantity"]),
                OrderedStatus = Enum.Parse<OrderedStatus>(Convert.ToString(reader["OrderedStatus"])!)
            };
        }
    }
}