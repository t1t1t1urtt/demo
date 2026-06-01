using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToysStore
{
    internal class DbControl
    {
        public static User? GetAuthUser(string loginEnt, string passwordEnt)
        {
            using (ToysStoreContext ctx = new ToysStoreContext())
            {
                return ctx.Users.FirstOrDefault(e => e.Login == loginEnt && e.Password == passwordEnt);
            }
        }
        public static List<Product> GetProducts()
        {
            using (ToysStoreContext ctx = new ToysStoreContext())
            {
                return ctx.Products.Include(p => p.Manufacturer)
                                   .Include(p => p.Supplier)
                                   .Include(p => p.Category)
                                   .ToList();
            }
        }
        public static List<Order> GetOrders()
        {
            using (ToysStoreContext ctx = new ToysStoreContext())
            {
                return ctx.Orders.Include(o => o.Delivery)
                                 .Include(o => o.User)
                                 .Include(o => o.Status)
                                 .Include(o => o.OrderProducts)
                                 .ThenInclude(op => op.Product)
                                 .ToList();
            }
        }
    }
}
