namespace WebApiOrder.Entities
{
    public class OrderDetail
    {
        public int OrderDetailId { get; set; }  
        public string ProductName { get; set; }
        public int Quantity { get; set; } 
    }
}
