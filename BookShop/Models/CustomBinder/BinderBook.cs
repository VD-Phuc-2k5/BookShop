using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using BookShop.Models;
using BookShop.Models.DTOs;

namespace BookShop.Models.CustomBinder
{
    public class BinderBook : IModelBinder
    {
        private BookShopDbContext db = new BookShopDbContext();

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var request = controllerContext.HttpContext.Request;

            string name = request.Form["Name"];
            string description = request.Form["Description"];
            double price = 0;
            int genreId = 0;
            int.TryParse(request.Form["GenreId"], out genreId);
            double.TryParse(request.Form["Price"], out price);
            string coverImageUrl;
            HttpPostedFileBase imageFile = request.Files["ImageFile"];


            if (imageFile != null && imageFile.ContentLength > 0)
            {
                if(imageFile.ContentLength > 2097152)
                {
                    coverImageUrl = null;        
                }
                else
                {
                    string fileName = Path.GetFileNameWithoutExtension(imageFile.FileName);
                    string extension = Path.GetExtension(imageFile.FileName);
                    fileName = $"{fileName}_{DateTime.Now:ddMMyyyyHHmmssfff}{extension}";
                    string relativePath = $"~/Images/CoverImages/{fileName}";
                    string serverFolder = controllerContext.HttpContext.Server.MapPath("~/Images/CoverImages/");
                    string physicalPath = Path.Combine(serverFolder, fileName);
                    imageFile.SaveAs(physicalPath);
                    coverImageUrl = relativePath;
                }
            }
            else
            {
                int id = Convert.ToInt32(request.Form["Id"]);
                Book book = db.books.Find(id);
                if (book != null) {
                    coverImageUrl = book.CoverImageUrl;
                }
                else
                {
                    coverImageUrl = "~/Images/no-image.jpg";
                }
            }

            int day, month, year;
            int.TryParse(request.Form["Day"], out day);
            int.TryParse(request.Form["Month"], out month);
            int.TryParse(request.Form["Year"], out year);

            DateTime? publicationDate = null;

            if (day > 0 && month > 0 && year > 0)
            {
                try
                {
                    publicationDate = new DateTime(year, month, day);
                }
                catch
                {
                    publicationDate = null;
                }
            }

            return new Book()
            {
                Name = name,
                Price = price,
                Description = description,
                CoverImageUrl = coverImageUrl,
                PublicationDate = publicationDate,
                GenreId = genreId,
                CreatedAt = DateTime.Now,
            };
        }
    }
}