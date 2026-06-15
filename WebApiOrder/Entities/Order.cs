namespace WebApiOrder.Entities
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public DateOnly OrderDate { get; set; }
        public string Status { get; set; } 

        public List<OrderDetail> orderDetails { get; set; }
    }
}
