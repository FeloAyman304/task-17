using linq.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1-List all customers' first and last names along with their email addresses.
            ApplicationDbContext db = new();
            var customers = db.Customers.AsQueryable();
            foreach (var item in customers)
            {
                Console.WriteLine($" firstName:{item.FirstName} LastName:{item.LastName} Email: {item.Email}");
            }

            //2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
            var staff=db.Staffs.OrderBy(s=>s.StaffId);

            //3- Get all products that belong to a category named "Mountain Bikes".
          var products=db.Products.Where(p => p.Category.CategoryName == "Mountain Bikes").AsQueryable();
            foreach (var item in products)
            {
                Console.WriteLine($"Product Name: {item.ProductName}, Category: {item.Category.CategoryName}");
            }
            //4-Count the total number of orders per store.
            var orderStore = db.Orders .GroupBy(e => e.StoreId) .Select(g => new
            {
                StoreId = g.Key,
                OrderCount = g.Count()
            });
            //5- List all orders that have not been shipped yet (shipped_date is null).
            var ordersNotShipped = db.Orders.Where(o => o.ShippedDate == null).AsQueryable();
            //6- Display each customer’s full name and the number of orders they have placed.
            var customerOrders = db.Customers.Select(e => new
                {
                    FullName = e.FirstName + " " + e.LastName,
                    OrderCount = e.Orders.Count()
                });
            //7- List all products that have never been ordered (not found in order_items).
            var productsNeverOrdered = db.Products.Where(p => !db.OrderItems.Any(e=> e.ProductId == p.ProductId)).AsQueryable();

            //8- Display products that have a quantity of less than 5 in any store stock.
            var lowStockProducts = db.Stocks.Where(e => e.Quantity < 5).Select(e => new
                {
                    e.Product.ProductName,
                    e.Store.StoreName,
                    e.Quantity
                });
            //9- Retrieve the first product from the products table.
            var highStockProducts = db.Stocks.Skip(0).Take(1);
            //10- Retrieve all products from the products table with a certain model year.
            var modelYearProducts = db.Products.Where(e => e.ModelYear == 2004).AsQueryable();
            //11 - Display each product with the number of times it was ordered.
            var productOrderCounts = db.Products.Select(e => new
                {
                   e.ProductName,
                    OrderCount = e.OrderItems.Count()
                });
            //12- Count the number of products in a specific category.
            var categoryProductCounts = db.Categories.Select(e => new
                {
                    e.CategoryName,
                    ProductCount = e.Products.Count()
                });
            //13- Calculate the average list price of products.
            var averagePrice = db.Products.Average(e => e.ListPrice);
            //14- Retrieve a specific product from the products table by ID.
            var specificProduct = db.Products.Find(1);
            //15- List all products that were ordered with a quantity greater than 3 in any order.
            var productsOrderedMoreThan3 = db.OrderItems.Where(e => e.Quantity > 3).Select(e => new
                {
                    e.Product.ProductName,
                    e.Quantity,
                    e.OrderId
                });
            //16- Display each staff member’s name and how many orders they processed.
            var staffOrderCounts = db.Staffs.Select(e => new
                {
                    FullName = e.FirstName + " " + e.LastName,
                    OrderCount = e.Orders.Count()
                });
            //17- List active staff members only (active = true) along with their phone numbers.
               var activeStaff = db.Staffs.Where(e => e.Active).Select(e => new
                {
                    FullName = e.FirstName + " " + e.LastName,
                    e.Phone
                });
            //18- List all products with their brand name and category name.
            var productsWithBrandAndCategory = db.Products.Select(e => new
                {
                    e.ProductName,
                    BrandName = e.Brand.BrandName,
                    CategoryName = e.Category.CategoryName
                });
            //19- Retrieve orders that are completed.
            var completedOrders = db.Orders.Where(e => e.OrderStatus == "Completed") .AsQueryab();

            //20- List each product with the total quantity sold (sum of quantity from order_items).
            var productTotalQuantities = db.Products
                .Select(e => new
                {
                    e.ProductName,
                    TotalQuantitySold = e.OrderItems.(e => e.Quantity)
                });
        }

    }
}
