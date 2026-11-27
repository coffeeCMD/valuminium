namespace ValuminiumWS.ValuminiumORM
{
    public class UOWModelCreators
    {
        UserCreator UserCreator;
        ClientCreator ClientCreator;
        ProductTypeCreator ProductTypeCreator;
        SupplierCreator SupplierCreator;
        MaterialCreator MaterialCreator;
        OrderCreator OrderCreator;
        OrderMaterialCreator OrderMaterialCreator;
        PaymentCreator PaymentCreator;

        public UserCreator UserCreator
        {
            get
            {
                if (this.UserCreator == null)
                    this.UserCreator = new UserCreator();
                return this.UserCreator;
            }
        }

        public ClientCreator ClientCreator
        {
            get
            {
                if (this.ClientCreator == null)
                    this.ClientCreator = new ClientCreator();
            }
        }

        public ProductTypeCreator ProductTypeCreator
        {
            get
            {
                if (this.ProductTypeCreator == null)
                    this.ProductTypeCreator = new ProductTypeCreator();
            }
        }

        public SupplierCreator SupplierCreator
        {
            get
            {
                if (this.SupplierCreator == null)
                    this.SupplierCreator = new SupplierCreator();
            }
        }

        public MaterialCreator MaterialCreator
        {
            get
            {
                if (this.MaterialCreator == null)
                    this.MaterialCreator = new MaterialCreator();
            }
        }

        public OrderCreator OrderCreator
        {
            get
            {
                if (this.OrderCreator == null)
                    this.OrderCreator = new OrderCreator();
            }
        }

        public OrderMaterialCreator OrderMaterialCreator
        {
            get
            {
                if (this.OrderMaterialCreator == null)
                    this.OrderMaterialCreator = new OrderMaterialCreator();
            }
        }

        public PaymentCreator PaymentCreator
        {
            get
            {
                if (this.PaymentCreator == null)
                    this.PaymentCreator = new PaymentCreator();
            }
        }
    }
}