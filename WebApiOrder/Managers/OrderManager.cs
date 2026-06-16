using System.Data;
using System.Xml.Linq;
using WebApiOrder.ContextDB;
using WebApiOrder.Entities;

namespace WebApiOrder.Managers
{

    public class OrderManager
    {
        private ConnectionDB _connection;

        public OrderManager(ConnectionDB connectionDB)
        {
            _connection = connectionDB;
        }


        //create 
        private DataTable CreateDataTableDetail(List<OrderDetail> detail)
        {
            DataTable table = new DataTable();
            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("Quantity", typeof(int));

            foreach (var item in detail) table.Rows.Add(item.ProductName, item.Quantity);
            return table;
        }
        public int Create(Order order)
        {
            var detailsTable = CreateDataTableDetail(order.orderDetails);

            using var conn = _connection.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "sp_createOrder";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CustomerName", SqlDbType.VarChar).Value = order.CustomerName;
            cmd.Parameters.Add("@OrderDate", SqlDbType.Date).Value = order.OrderDate.ToDateTime(TimeOnly.MinValue);
            cmd.Parameters.Add("@Details", SqlDbType.Structured, 100).Value = detailsTable;
            cmd.Parameters.Add("@OrderId", SqlDbType.Int).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();


            return Convert.ToInt32(cmd.Parameters["@OrderId"].Value);
        }

        //EDIT
        private DataTable EditDataTableDetail(List<OrderDetail> detail)
        {
            DataTable table = new DataTable();
            table.Columns.Add("OrderDetailId", typeof(int));
            table.Columns.Add("Quantity", typeof(int));

            foreach (var item in detail) table.Rows.Add(item.OrderDetailId, item.Quantity);
            return table;
        }

        public int Edit(Order order)
        {
            var detailsTable = EditDataTableDetail(order.orderDetails);

            using var conn = _connection.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "sp_editOrder";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = order.OrderId;
            cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = order.Status;
            cmd.Parameters.Add("@Details", SqlDbType.Structured, 100).Value = detailsTable;
            cmd.Parameters.Add("@HasError", SqlDbType.Int).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();


            return Convert.ToInt32(cmd.Parameters["@HasError"].Value);
        }


        // Listar ordenes
        public List<Order> GetAll()
        {
            var orders = new List<Order>();

            using var conn = _connection.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "sp_getOrders";
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();

            var xmlResult = cmd.ExecuteScalar().ToString();

            if (!string.IsNullOrEmpty(xmlResult))
            {
                XDocument xmlDoc = XDocument.Parse(xmlResult);
                orders = (from orderElement in xmlDoc.Root.Elements("Order")
                          select new Order
                          {
                              OrderId = (int)orderElement.Element("OrderId"),
                              CustomerName = (string)orderElement.Element("CustomerName"),
                              OrderDate = DateOnly.FromDateTime((DateTime)orderElement.Element("OrderDate")),
                              Status = (string)orderElement.Element("Status"),
                              orderDetails = (from detailElement in orderElement.Element("Details").Elements("Detail")
                                              select new OrderDetail
                                              {
                                                  OrderDetailId = (int)detailElement.Element("OrderDetailId"),
                                                  ProductName = (string)detailElement.Element("ProductName"),
                                                  Quantity = (int)detailElement.Element("Quantity"),
                                              }).ToList()
                          }).ToList();
            }

            return orders;


        }

        //DELETE
        public int Delete(int OrderId)
        { 
            using var conn = _connection.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "sp_deleteOrder";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = OrderId; 
            cmd.Parameters.Add("@Deleted", SqlDbType.Int).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();


            return Convert.ToInt32(cmd.Parameters["@Deleted"].Value);
        }

    }
}
