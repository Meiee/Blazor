using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace SiteBlaz
{
    public class AppContextCoffe : DbContext
    {
        public DbSet<Users> Users { get; set; }
        
        public DbSet<Coffees> Coffees { get; set; }
        public DbSet<Purchases> Purchase { get; set; }
        public DbSet<PurContents> PurContent { get; set; }
        public DbSet<Additives> Additives { get; set; }
        public DbSet<AdditiveTypes> AdditiveTypes { get; set; }

        //public AppContextCoffe(string ip) : base(
        //    $"Data Source = \"{ip}, 25566\"; Initial Catalog = SiteMainBD; User ID = Adminsys; Password=13579; MultipleActiveResultSets=True") { }

        public AppContextCoffe(string ip) : base(

            $"Data Source=KOMPUTER\\SQLEXPRESS;Initial Catalog=SiteMainBD;Integrated Security=True")
        { }
    }
}





