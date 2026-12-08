using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteBlaz
{
    public class Coffees
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public ICollection<PurContents> PurContents { get; set; }

        public Coffees() { }
        public Coffees(string Name, decimal Price)
        {
            this.Name = Name;
            this.Price = Price;
        }

        
    }
}



