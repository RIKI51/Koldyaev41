
namespace КольдяевКр
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;
    
    public partial class Koldyaev41Entities2 : DbContext
    {
        private static Koldyaev41Entities2 _context;

        public static Koldyaev41Entities2 GetContext()
        {
            if( _context == null )
            {
                _context = new Koldyaev41Entities2();
            }
            return _context;
        }

        public Koldyaev41Entities2()
            : base("name=Koldyaev41Entities2")
        {
        }
    
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }

        public virtual DbSet<Order> Order { get; set;}
        public virtual DbSet<OrderProduct> OrderProduct { get; set; }
        public virtual DbSet<PickupPoint> PickupPoint { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<Role> Role { get; set; }
        public virtual DbSet<User> User { get; set; }
    }
}
