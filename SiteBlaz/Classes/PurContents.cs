using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteBlaz
{
    public class PurContents
    {
        public int ID { get; set; }
        public int PurchaseId { get; set; }
        public int CoffeeId { get; set; }
        public decimal Price { get; set; }
        public virtual Purchases Purchase { get; set; }
        public virtual Coffees  Coffee { get; set; }
        public virtual ICollection<Additives> Additives { get; set; }

        public PurContents() { }
        public PurContents(int PurchaseId, int CoffeeId, decimal Price)
        {
            this.PurchaseId = PurchaseId;
            this.CoffeeId = CoffeeId;
            this.Price = Price;
          
        }

       
    }
}
