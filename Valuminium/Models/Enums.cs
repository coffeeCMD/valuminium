namespace Valuminium.Models
{
    public enum UserRole
    {
        Admin,
        Manager,
        Worker
    }

    public enum MaterialType
    {
        Aluminum,
        Glass,
        Hardware,
        Sealant,
        Other
    }

    public enum OrderStatus
    {
        QuoteRequest,
        Approved,
        InProgress,
        Completed,
        Cancelled
    }

    public enum OrderedStatus
    {
        Pending,
        Ordered,
        Received
    }

    public enum PaymentType
    {
        Cash,
        CreditCard,
        BankTransfer,
        Check
    }
}