using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiOrder.DTOs;
using WebApiOrder.Entities;
using WebApiOrder.Managers;

namespace WebApiOrder.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {

        private OrderManager _orderManager;

        public OrderController(OrderManager orderManager) { 
            _orderManager = orderManager;
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Post(CreateOrderDTO request) {
            var order = new Order()
            {
                CustomerName = request.CustomerName,
                OrderDate = DateOnly.ParseExact(request.OrderDate, "yyyy-MM-dd"),
                orderDetails = request.OrderDetail.Select(item =>
                    new OrderDetail
                    {
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                    }
                    ).ToList()
            };
            var orderId = _orderManager.Create(order);
            return orderId != 0
                ? Ok(new { orderId = orderId })
                : BadRequest("error");
            
        }

        [HttpPut]
        [Route("Edit")]
        public IActionResult Put(EditOrderDTO request)
        {
            var order = new Order()
            {
                OrderId = request.OrderId,
                Status = request.Status,
                orderDetails = request.OrderDetails.Select(item =>
                    new OrderDetail
                    {
                        OrderDetailId = item.OrderDetailId,
                        Quantity = item.Quantity,
                    } ).ToList()
            };
            var hasError = _orderManager.Edit(order);
            return hasError == 0
                ? Ok("Success")
                : BadRequest("error");

        }

        [HttpGet]
        [Route("GetAll")]
        public List<Order> Get( )
        {
            return _orderManager.GetAll();
        }


        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _orderManager.Delete(id);
            return deleted == 1
                ? Ok("Success")
                : BadRequest("error");
        }

    }
}
