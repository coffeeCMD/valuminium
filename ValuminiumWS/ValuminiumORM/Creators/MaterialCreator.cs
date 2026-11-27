using System.Data;
using Valuminium.Models;

namespace ValuminiumWS.ValuminiumORM
{
    public class MaterialCreator : IModelCreater<Material>
    {
        public Material CreateModel(IDataReader reader)
        {
            return new Material
            {
                MaterialId = Convert.ToInt32(reader["MaterialId"]),
                SupplierId = Convert.ToInt32(reader["SupplierId"]),
                Name = Convert.ToString(reader["Name"])!,
                MaterialType = Enum.Parse<MaterialType>(Convert.ToString(reader["MaterialType"])!),
                Unit = Convert.ToString(reader["Unit"])!
            };
        }
    }
}