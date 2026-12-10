using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAPI.Context;
using ShopAPI.Models;

namespace ShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private const string ImageFolder = "Images";
        private const string ImageFileName = "image.png";

        private readonly ItemContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(ItemContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            // One query. The old code ran the same query twice and returned
            // the second list, so ImgPath was never sent to the client.
            var productList = await _context.Products.AsNoTracking().ToListAsync();

            foreach (var item in productList)
            {
                // Keep the image stored in the database when there is no uploaded file.
                var localImage = GetImageByProduct(item.Code);
                if (!string.IsNullOrEmpty(localImage))
                {
                    item.ImgPath = localImage;
                }
            }

            return productList;
        }

        // GET: api/Products/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var localImage = GetImageByProduct(product.Code);
            if (!string.IsNullOrEmpty(localImage))
            {
                product.ImgPath = localImage;
            }

            return product;
        }

        // PUT: api/Products/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // POST: api/Products
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProduct", new { id = product.Id }, product);
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }

        // POST: api/Products/Uploadimage
        [HttpPost("Uploadimage")]
        public async Task<IActionResult> UploadImage()
        {
            bool results = false;

            try
            {
                var uploadedFiles = Request.Form.Files;

                foreach (IFormFile source in uploadedFiles)
                {
                    string fileName = source.FileName;
                    string folderPath = GetImageFolderPath(fileName);
                    Directory.CreateDirectory(folderPath);

                    string imagePath = Path.Combine(folderPath, ImageFileName);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }

                    using (FileStream stream = System.IO.File.Create(imagePath))
                    {
                        await source.CopyToAsync(stream);
                        results = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

            return Ok(results);
        }

        // The folder must match the folder served by UseStaticFiles("/Resources").
        [NonAction]
        private string GetImageFolderPath(string productCode)
        {
            return Path.Combine(_environment.ContentRootPath, "Resources", ImageFolder, productCode);
        }

        // Return a full URL built from the current request. Empty string when
        // the product has no uploaded image, so the client can show a placeholder.
        [NonAction]
        private string GetImageByProduct(string productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode))
            {
                return string.Empty;
            }

            string imagePath = Path.Combine(GetImageFolderPath(productCode), ImageFileName);
            if (!System.IO.File.Exists(imagePath))
            {
                return string.Empty;
            }

            return $"{Request.Scheme}://{Request.Host}/Resources/{ImageFolder}/{productCode}/{ImageFileName}";
        }
    }
}
