namespace WebApiOrder.DTOs
{
    public class EditOrderDTO
    {
        public int OrderId {  get; set; }
        public string Status { get; set; }

        public List<EditOrderDetailDTO> OrderDetails { get; set; }

    }
}
