using ShopAPI.Context;
using ShopAPI.Models;

namespace ShopAPI.Data
{
    // Adds the products from the Digital House shop on OLX (olx.ba/shops/DigitalHouse/aktivni)
    // that are not in the database yet. ImgPath points to the image on the OLX CDN.
    public static class ProductSeeder
    {
        public static void SeedProducts(ItemContext context)
        {
            var products = new List<Product>
            {
                new Product { Code = "OLX-70455049", Name = "Samsung Galaxy A56 8/256", Price = 719m, Category = "Phones", Description = "Novo, Android. 8/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/70455049/lg/img-1756457691-3964edaf4fc0.jpg" },
                new Product { Code = "OLX-77271139", Name = "Samsung Galaxy A57 8/256 GB", Price = 799m, Category = "Phones", Description = "Novo, Android. 8/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/77271139/lg/img-1781188708-5536f17ff73b.jpg" },
                new Product { Code = "OLX-78838864", Name = "Samsung Galaxy A57 12/512", Price = 989m, Category = "Phones", Description = "Novo, Android. 12/512 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/78838864/lg/img-1786800993-4853caa9f81c.jpg" },
                new Product { Code = "OLX-80138081", Name = "Samsung Galaxy A57 12/256", Price = 839m, Category = "Phones", Description = "Novo, Android. 12/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80138081/lg/img-1791360859-f2bf91a0a0e5.jpg" },
                new Product { Code = "OLX-80904940", Name = "Samsung Galaxy A27 6/128", Price = 525m, Category = "Phones", Description = "Novo, Android. 6/128 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80904940/lg/img-1793809086-6bd9ec78f452.jpg" },
                new Product { Code = "OLX-81331820", Name = "Samsung Galaxy A07 6/128", Price = 299m, Category = "Phones", Description = "Novo, Android. 6/128 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/81331820/lg/img-1795184730-ee1e19e06e04.jpg" },
                new Product { Code = "OLX-80426358", Name = "Samsung Galaxy A37 12/256", Price = 689m, Category = "Phones", Description = "Novo, Android. 12/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80426358/lg/img-1792227556-474731fa5498.jpg" },
                new Product { Code = "OLX-80426451", Name = "Redmi Note 14 Pro 5G 8/256", Price = 499m, Category = "Phones", Description = "Novo, Android. 8/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80426451/lg/img-1792227769-741704ea9dc1.jpg" },
                new Product { Code = "OLX-80427026", Name = "Samsung Galaxy A27 8/256", Price = 625m, Category = "Phones", Description = "Novo, Android. 8/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80427026/lg/img-1792228418-1805ce1cb584.jpg" },
                new Product { Code = "OLX-73430536", Name = "Samsung Galaxy A17 4/128", Price = 349m, Category = "Phones", Description = "Novo, Android. 4/128 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/73430536/lg/img-1767721052-9348c1664fbb.jpg" },
                new Product { Code = "OLX-75995569", Name = "Xiaomi Redmi Note 15 Pro+ 5G 12/512", Price = 849m, Category = "Phones", Description = "Novo, Android. 12/512 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/75995569/lg/img-1776788095-8e7db742aa0e.jpg" },
                new Product { Code = "OLX-71238182", Name = "Samsung Galaxy A07 4/64", Price = 249m, Category = "Phones", Description = "Novo, Android. 4/64 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/71238182/lg/img-1759306649-c22a9c7c7790.jpg" },
                new Product { Code = "OLX-80776310", Name = "Cubot Tab 70 6/128 10.95\" + Tastatura i Mis", Price = 349m, Category = "Tablets", Description = "Novo. 6/128 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80776310/lg/img-1793437759-fbd45a18075d.jpg" },
                new Product { Code = "OLX-80776081", Name = "Samsung Tablet A11 4/64", Price = 359m, Category = "Tablets", Description = "Novo, Android. 4/64 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80776081/lg/img-1793437184-efe8c15241c3.jpg" },
                new Product { Code = "OLX-80775970", Name = "Philips S8325 6/256", Price = 429m, Category = "Phones", Description = "Novo, Android. 6/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80775970/lg/img-1793436697-368ac8dbf39f.jpg" },
                new Product { Code = "OLX-80776022", Name = "Philips S8320 6/128", Price = 365m, Category = "Phones", Description = "Novo, Android 128 GB. 6/128 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80776022/lg/img-1793436953-489758898d78.jpg" },
                new Product { Code = "OLX-80775867", Name = "Xiaomi Redmi 17 4/256", Price = 429m, Category = "Phones", Description = "Novo, Android. 4/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80775867/lg/img-1793436195-5f911a1e4952.jpg" },
                new Product { Code = "OLX-80775803", Name = "Xiaomi Redmi Note 17 6/256", Price = 549m, Category = "Phones", Description = "Novo, Android. 6/256 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80775803/lg/img-1793435882-57feb7f16f41.jpg" },
                new Product { Code = "OLX-80775684", Name = "Xiaomi Redmi Note 15 5G 8/512", Price = 549m, Category = "Phones", Description = "Novo, Android. 8/512 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80775684/lg/img-1793435435-a9206404d1f3.jpg" },
                new Product { Code = "OLX-81331917", Name = "Samsung Galaxy A06 6/128", Price = 279m, Category = "Phones", Description = "Novo, Android. 6/128 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/81331917/lg/img-1795185025-563913ad7e54.jpg" },
                new Product { Code = "OLX-80904912", Name = "Xiaomi Redmi 17 4/128", Price = 399m, Category = "Phones", Description = "Novo, Android. 4/128 GB.", ImgPath = "https://d4n0y8dshd77z.cloudfront.net/listings/80904912/lg/img-1793808983-1ed205ac360a.jpg" },
            };

            // Add only the products that are not in the database yet. Running this twice adds nothing.
            var existingCodes = context.Products.Select(p => p.Code).ToHashSet();
            var missing = products.Where(p => !existingCodes.Contains(p.Code)).ToList();

            if (missing.Count == 0)
            {
                return;
            }

            context.Products.AddRange(missing);
            context.SaveChanges();
        }
    }
}
