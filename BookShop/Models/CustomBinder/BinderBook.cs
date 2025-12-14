using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using BookShop.Models;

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
            int stock = 0;

            double.TryParse(request.Form["Price"], out price);
            int.TryParse(request.Form["GenreId"], out genreId);
            int.TryParse(request.Form["Stock"], out stock);

            string coverImageUrl;
            HttpPostedFileBase imageFile = request.Files["ImageFile"];

            if (imageFile != null && imageFile.ContentLength > 0)
            {
                if (imageFile.ContentLength > 2097152)
                {
                    coverImageUrl = null;
                }
                else
                {
                    string fileName = Path.GetFileNameWithoutExtension(imageFile.FileName);
                    string extension = Path.GetExtension(imageFile.FileName);
                    fileName = $"{fileName}_{DateTime.Now:ddMMyyyyHHmmssfff}{extension}";

                    string serverFolder = controllerContext.HttpContext.Server.MapPath("~/Images/CoverImages/");
                    string physicalPath = Path.Combine(serverFolder, fileName);
                    imageFile.SaveAs(physicalPath);

                    coverImageUrl = $"~/Images/CoverImages/{fileName}";
                }
            }
            else
            {
                string idStr = request.Form["Id"];
                if (!string.IsNullOrEmpty(idStr))
                {
                    int id = Convert.ToInt32(idStr);
                    Book book = db.books.Find(id);
                    coverImageUrl = book != null ? book.CoverImageUrl : "~/Images/no-image.jpg";
                }
                else
                {
                    coverImageUrl = "~/Images/no-image.jpg";
                }
            }

            DateTime? publicationDate = null;
            int day, month, year;

            if (int.TryParse(request.Form["Day"], out day) &&
                int.TryParse(request.Form["Month"], out month) &&
                int.TryParse(request.Form["Year"], out year))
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

            var bookModel = new Book
            {
                Name = name,
                Description = description,
                Price = price,
                GenreId = genreId,
                Stock = stock,
                CoverImageUrl = coverImageUrl,
                PublicationDate = publicationDate,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            string bookIdStr = request.Form["Id"];
            if (!string.IsNullOrEmpty(bookIdStr))
            {
                bookModel.Id = Convert.ToInt32(bookIdStr);
            }

            return bookModel;
        }
    }
}