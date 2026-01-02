namespace backend.demo.dotnet.Entities
{
    public class Customer
    {
        public Guid CustomerId { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerAddr { get; set; }
    }
}