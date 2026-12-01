namespace lab13.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int PaymentId { get; set; }
        public Payment Payment { get; set; } = new Payment();
    }
}