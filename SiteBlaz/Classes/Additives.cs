using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteBlaz
{
    public class Additives
    {
        public int ID { get; set; }
        public int PurContentsId { get; set; }
        public int AdditiveTypeId { get; set; }
        public decimal Price { get; set; }
        public virtual PurContents PurContent { get; set; }
        public virtual AdditiveTypes AdditiveType { get; set; }

        public Additives() { }
        public Additives(int PurContentsId, int AdditiveTypeId, decimal Price)
        {
            this.PurContentsId = PurContentsId;
           this.AdditiveTypeId = AdditiveTypeId;
            this.Price = Price;

        }
    }
}
