using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Products.APP.Domain
{
    public class ProductsDbFactory : IDesignTimeDbContextFactory<ProductsDb>
    {
        const string CONNECTIONSTRING = "data source=ProductsDB.db";

        public ProductsDb CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ProductsDb>();
            optionsBuilder.UseSqlite(CONNECTIONSTRING);
            return new ProductsDb(optionsBuilder.Options);
        }

        public void SeedDb()
        {
            var db = CreateDbContext(null);

            var productStores = db.ProductStores.ToList();
            db.ProductStores.RemoveRange(productStores);
            var stores = db.Stores.ToList();
            db.Stores.RemoveRange(stores);
            var products = db.Products.ToList();
            db.Products.RemoveRange(products);
            var categories = db.Categories.ToList();
            db.Categories.RemoveRange(categories);

            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='ProductStores'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Stores'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Products'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Categories'");

            var store = new Store() { Name = "Online Store", IsVirtual = true };
            db.Stores.Add(store);
            store = new Store { Name = "Ankara Store" };
            db.Stores.Add(store);
            store = new Store { Name = "Istanbul Store" };
            db.Stores.Add(store);
            db.SaveChanges();
            db.Categories.Add(new Category
            {
                Title = "Computer",
                Description = "Laptops and desktops",
                Products = new List<Product>
                {
                    new Product
                    {
                        Name = "Laptop",
                        UnitPrice = 25000,
                        StockAmount = 10,
                        ProductStores = new List<ProductStore>
                        {
                            new ProductStore { StoreId = db.Stores.Single(
                                s => s.Name == "Online Store").Id },
                            new ProductStore { StoreId = db.Stores.Single(
                                s => s.Name == "Ankara Store").Id }
                        }
                    },
                    new Product
                    {
                        Name = "Desktop Computer",
                        UnitPrice = 18500.5m,
                        ProductStores = new List<ProductStore>
                        {
                            new ProductStore { StoreId = db.Stores.Single(
                                s => s.Name == "Istanbul Store").Id }
                        }
                    }
                }
            });
            db.Categories.Add(new Category
            {
                Title = "Phone",
                Products = new List<Product>
                {
                    new Product
                    {
                        Name = "Smartphone",
                        UnitPrice = 30000,
                        StockAmount = 25,
                        ProductStores = new List<ProductStore>
                        {
                            new ProductStore { StoreId = db.Stores.Single(
                                s => s.Name == "Online Store").Id },
                            new ProductStore { StoreId = db.Stores.Single(
                                s => s.Name == "Istanbul Store").Id }
                        }
                    }
                }
            });
            db.Categories.Add(new Category
            {
                Title = "Food",
                Description = "Grocery products",
                Products = new List<Product>
                {
                    new Product
                    {
                        Name = "Milk",
                        UnitPrice = 45.75m,
                        StockAmount = 100,
                        ExpirationDate = new DateTime(2026, 12, 31),
                        ProductStores = new List<ProductStore>
                        {
                            new ProductStore { StoreId = db.Stores.Single(
                                s => s.Name == "Ankara Store").Id }
                        }
                    }
                }
            });
            db.SaveChanges();
        }
    }
}
