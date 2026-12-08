using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SiteBlaz
{
    public class Purchases
    {
        public int ID { get; set; }
        
        public DateTime DateBuy { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; }
        public byte[] QR { get; set; }
       
        public virtual Users User { get; set; }
        public virtual ICollection<PurContents> PurContents { get; set; }

        public Purchases() { }
        public Purchases( DateTime DateBuy, int UserId, string Status)
        {
            this.DateBuy = DateBuy;
            this.UserId = UserId;
            this.Status = Status;
            this.QR = QR;
        }

        

    }
}
