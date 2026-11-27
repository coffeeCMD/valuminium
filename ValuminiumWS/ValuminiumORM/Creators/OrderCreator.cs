using System.Data;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM
{
    public class OrderCreator : IModelCreater<Order>
    {
        public Order CreateModel(IDataReader reader)
        {
            return new Order
            {
                OrderId = Convert.ToInt32(reader["OrderId"]),
                ClientId = Convert.ToInt32(reader["ClientId"]),
                HandledByUserId = Convert.ToInt32(reader["HandledByUserId"]),
                ProductTypeId = Convert.ToInt32(reader["ProductTypeId"]),
                Description = Convert.ToString(reader["Description"]),
                Measurements = Convert.ToString(reader["Measurements"]),
                Color = Convert.ToString(reader["Color"]),
                Price = Convert.ToDouble(reader["Price"]),
                OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                Status = Enum.Parse<OrderStatus>(Convert.ToString(reader["Status"])!)
            };
        }
    }
}