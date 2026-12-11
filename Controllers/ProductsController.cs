using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using project.Data;
using project.Models;
using System;
using System.IO;
using System.Linq;

namespace project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // لیست محصولات
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        // پیش‌نمایش محصول برای مدیر؛ حتی اگر محصول هنوز منتشر نشده باشد
        [HttpGet]
        public IActionResult Preview(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            return View("~/Views/Shop/Details.cshtml", product);
        }

        // نمایش فرم افزودن
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ثبت محصول
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product, IFormFile[] images)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                ModelState.AddModelError("Name", "نام محصول الزامی است.");

            if (product.Price <= 0)
                ModelState.AddModelError("Price", "قیمت باید بیشتر از صفر باشد.");

            if (!ModelState.IsValid)
                return View(product);

            if (images != null && images.Length > 0 &&
                images[0] != null && images[0].Length > 0)
            {
                if (!IsValidImage(images[0]))
                {
                    ModelState.AddModelError("", "تصویر باید JPG، PNG یا WEBP و حداکثر ۵ مگابایت باشد.");
                    return View(product);
                }

                product.ImageName = SaveImage(images[0]);
            }

            product.IsActive = product.Status == "active";

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // نمایش فرم ویرایش
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // ذخیره تغییرات محصول
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Product product, IFormFile[] images)
        {
            if (id != product.Id)
                return NotFound();

            if (string.IsNullOrWhiteSpace(product.Name))
                ModelState.AddModelError("Name", "نام محصول الزامی است.");

            if (product.Price <= 0)
                ModelState.AddModelError("Price", "قیمت باید بیشتر از صفر باشد.");

            if (!ModelState.IsValid)
                return View(product);

            var existingProduct = _context.Products.Find(id);

            if (existingProduct == null)
                return NotFound();

            string oldImageName = existingProduct.ImageName;
            string newImageName = oldImageName;

            if (images != null && images.Length > 0 &&
                images[0] != null && images[0].Length > 0)
            {
                if (!IsValidImage(images[0]))
                {
                    ModelState.AddModelError("", "تصویر باید JPG، PNG یا WEBP و حداکثر ۵ مگابایت باشد.");
                    return View(product);
                }

                newImageName = SaveImage(images[0]);
            }

            _context.Entry(existingProduct).CurrentValues.SetValues(product);

            // حفظ تصویر قبلی یا ثبت تصویر جدید
            existingProduct.ImageName = newImageName;

            existingProduct.IsActive = existingProduct.Status == "active";

            _context.SaveChanges();

            // حذف تصویر قبلی پس از ذخیره موفق تغییرات
            if (newImageName != oldImageName)
                DeleteImage(oldImageName);

            return RedirectToAction("Index");
        }

        //[HttpGet]
        //public IActionResult Delete(int id)
        //{
        //    var product = _context.Products.Find(id);

        //    if (product == null)
        //        return NotFound();

        //    return View(product);
        //}


        // حذف محصول
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            string imageName = product.ImageName;

            _context.Products.Remove(product);
            _context.SaveChanges();

            DeleteImage(imageName);

            return RedirectToAction("Index");
        }

        // بررسی تصویر
        private bool IsValidImage(IFormFile image)
        {
            if (image.Length > 5 * 1024 * 1024)
                return false;

            string extension = Path.GetExtension(image.FileName).ToLowerInvariant();

            string[] allowedExtensions =
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            return allowedExtensions.Contains(extension);
        }

        // ذخیره تصویر
        private string SaveImage(IFormFile image)
        {
            string folder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "products"
            );

            Directory.CreateDirectory(folder);

            string extension = Path.GetExtension(image.FileName).ToLowerInvariant();
            string fileName = Guid.NewGuid().ToString() + extension;

            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                image.CopyTo(stream);
            }

            return fileName;
        }

        // حذف فایل تصویر
        private void DeleteImage(string imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
                return;

            string safeName = Path.GetFileName(imageName);

            string path = Path.Combine(
                _environment.WebRootPath,
                "uploads",

                "products",
                safeName
            );

            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }


        

    }
}
