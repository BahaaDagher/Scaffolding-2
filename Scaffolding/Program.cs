using Microsoft.EntityFrameworkCore;
using Scaffolding.Data;

namespace Scaffolding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _db  = new ApplicationDbContext();

            #region Join
            //var OrdersWithCustomers  = _db.Orders.Join(
            //                            _db.Customers, 
            //                            o=>o.CustomerId , 
            //                            c=>c.CustomerId, 
            //                            (o,c)=> new {
            //                                o.OrderId , 
            //                                o.OrderDate,
            //                                c.FirstName ,
            //                                c.Email
            //                            });




            //var productsWithOrderItems = _db.Products.Include(p => p.OrderItems).Where(p=>p.OrderItems.Any() );

            //var productsWithOrderItems = _db.Products.Include(p => p.OrderItems);
            //foreach (var item in productsWithOrderItems)
            //{
            //    Console.WriteLine($"{item.ProductName}" );
            //    foreach(var x in item.OrderItems)
            //    {
            //        Console.WriteLine(x.OrderId);
            //    }
            //}


            //var OrdersWithCustomers = _db.Orders.Select( e=> new
            //{
            //    e.OrderId,
            //    e.OrderDate,
            //    e.Customer.FirstName ,
            //    e.Customer.Email
            //});


            //foreach (var item in OrdersWithCustomers)
            //{
            //    Console.WriteLine($"{item.OrderId} {item.OrderDate} {item.FirstName} {item.Email}");
            //}

            //var GroubingCustomers = _db.Customers.GroupBy(c => c.State).Select(e => new
            //{
            //    e.Key,
            //    Count = e.Count(),
            //});

            //foreach (var item in GroubingCustomers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion


            #region Grouping 


            //var GroupingCustomers = _db.Customers.GroupBy(c => c.State).Select(c => new
            //{
            //    c.Key,
            //    Count = c.Count(),
            //});

            //foreach (var item in GroupingCustomers)
            //{
            //    //Console.WriteLine($"{item.Key} | {item.Count} ");
            //    Console.WriteLine(item);

            //}
            #endregion


            #region Solve Challenge1
            var productWithCategories = _db.Products.Join(
                                            _db.Categories,
                                            p=> p.CategoryId ,
                                            c=> c.CategoryId,
                                            (p , c) => new
                                            {
                                                p.ProductName,
                                                c.CategoryName
                                            });

            var productWithCategoriesWithBrands = _db.Products.Select(e => new
            {
                e.ProductName ,
                e.Category.CategoryName,
                e.Brand.BrandName
            });

            var ProductsWithSum = _db.Products.GroupBy(p => p.ModelYear).Select(p=> new
            {
                p.Key,
                sum = p.Sum(p=> p.ListPrice)
            }); 


            foreach(var item in ProductsWithSum)
            {
                Console.WriteLine($"{item}");
            }
            // add comment 
            // add comment 2 
            #endregion
        }
    }
}
