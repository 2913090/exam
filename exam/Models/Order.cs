using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam.Models
{
    public class Order
    {
        public Order(Guid id, Guid userid, List<Guid> productsids)
        {
            Id=id;
            UserId = userid;
            ProductsIds = productsids;
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public List<Guid> ProductsIds { get; set; }
    }
}
