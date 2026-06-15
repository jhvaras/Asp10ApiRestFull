using WebApiOrder.Entities;
namespace WebApiOrder.DTOs
{
    public class CreateOrderDTO
    {
        public string CustomerName { get; set; }
        public string OrderDate { get; set; } 

        public List<CreateOrderDetailDTO> OrderDetail { get; set; }
    }
}
