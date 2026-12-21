using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamTask.CustomClasses
{
    public class OrderItem
    {
        public int id_product {  get; set; }
        public string product_name { get; set; }
        public int id_product_fabric { get; set; }
        public int id_size { get; set; }
        public int quantity { get; set; }
        public decimal price_per_one {  get; set; }

    }

    public static class OrderStorage
    {
        public static List<OrderItem> Items = new List<OrderItem>();
    }
}
