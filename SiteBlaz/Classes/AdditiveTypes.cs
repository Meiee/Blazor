using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteBlaz
{
    public class AdditiveTypes
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public ICollection<Additives> Additives { get; set; }

        public AdditiveTypes() { }
        public AdditiveTypes(string Name, decimal Price)
        {
            this.Name = Name;
            this.Price = Price;
        }
    }
}
