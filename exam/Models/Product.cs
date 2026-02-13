using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace exam.Models
{
    public class Product
    {
        public Product(Guid id, string name, string description, string category, double price)
        {
            this.id = id;
            this.name = name;
            this.description = description;
            this.category = category;
            this.price = price;
        }

        public Product(string name, string description, string category, double price)
        {
            this.id = Guid.NewGuid();
            this.name = name;
            this.description = description;
            this.category = category;
            this.price = price;
        }

        private Guid id {  get; set; }
        private string name { get; set; }
        private string description { get; set; }
        private string category { get; set; }
        private double price { get; set; }




        public Guid GetId()
        {
            return id;
        }

        public string GetName()
        {
            return name;
        }

        public string GetDescription()
        {
            return description;
        }

        public string GetCategory()
        {
            return category;
        }

        public double GetPrice()
        {
            return price;
        }

    }
}
