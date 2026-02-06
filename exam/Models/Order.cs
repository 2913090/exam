using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam.Models
{
    public class Order
    {
        public Order(Guid id, User userid, List<Product> productsids)
        {
            Id=id;
            UserId = userid;
            ProductsIds = productsids;
        }

        public Guid Id { get; set; }
        public User UserId { get; set; }
        public List<Product> ProductsIds { get; set; }
    }
}
