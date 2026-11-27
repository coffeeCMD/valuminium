using System.Data;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM
{
    public class PaymentCreator : IModelCreater<Payment>
    {
        public Payment CreateModel(IDataReader reader)
        {
            return new Payment
            {
                PaymentId = Convert.ToInt32(reader["PaymentId"]),
                OrderId = Convert.ToInt32(reader["OrderId"]),
                Amount = Convert.ToDouble(reader["Amount"]),
                PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                PaymentType = Enum.Parse<PaymentType>(Convert.ToString(reader["PaymentType"])!)
            };
        }
    }
}