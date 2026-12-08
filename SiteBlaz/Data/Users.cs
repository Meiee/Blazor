using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SiteBlaz.Classes;

namespace SiteBlaz.Data
{
    public class Users
    {
        public int ID { get; set; }
        public string Login { get; set; }
        public string Pass { get; set; }
        public string Email { get; set; }
        public virtual ICollection<Purchases> Purchases { get; set; }

        public Users() { }

        public Users(string Login, string Pass, string Email)
        {
            this.Login = Login;
            this.Pass = Pass;
            this.Email = Email;
        }
        public Users(int Id, string Login, string Pass, string Email)
        {
            ID = Id;
            this.Login = Login;
            this.Pass = Pass;
            this.Email = Email;
        }

    }
}

