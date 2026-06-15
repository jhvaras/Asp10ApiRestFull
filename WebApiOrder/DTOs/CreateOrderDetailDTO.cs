using WebApiOrder.Entities;
namespace WebApiOrder.DTOs
{
    public class CreateOrderDetailDTO
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
    }
}
