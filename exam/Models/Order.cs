using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam.Models
{
    public class Order
    {
        public Order(Guid id, Guid userid, List<Guid> productsids, DateTime orderdate)
        {
            Id=id;
            UserId = userid;
            ProductsIds = productsids;
            OrderDate = orderdate;
        }

        public Order(Guid userid, List<Guid> productsids)
        {
            Id = Guid.NewGuid();
            UserId = userid;
            ProductsIds = productsids;
            OrderDate = DateTime.Now;
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public List<Guid> ProductsIds { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
