using System;
using System.Linq;
using System.Web.Mvc;
using BookShop.Models;
using Microsoft.AspNet.Identity;

namespace BookShop.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CartController : Controller
    {
        private readonly BookShopDbContext db = new BookShopDbContext();

        private void CleanupExpiredCart()
        {
            DateTime expiredDate = DateTime.Now.AddDays(-30);

            string userId = User.Identity.GetUserId();

            var expiredItems = db.CartItems
                .Where(c => c.UserId == userId && c.CreatedAt < expiredDate);

            db.CartItems.RemoveRange(expiredItems);
            db.SaveChanges();
        }

        public ActionResult Index()
        {
            CleanupExpiredCart();

            string userId = User.Identity.GetUserId();

            var cartItems = db.CartItems
                .Where(c => c.UserId == userId)
                .ToList();

            ViewBag.TotalAmount = cartItems.Any()
                ? cartItems.Sum(c => c.TotalPrice)
                : 0;

            return View(cartItems);
        }

        // ➕ Thêm vào giỏ
        [HttpPost]
        public ActionResult AddToCart(int bookId, int quantity = 1)
        {
            try
            {
                string userId = User.Identity.GetUserId();

                var book = db.books.Find(bookId);
                if (book == null || book.IsDeleted)
                {
                    return Json(new { success = false, message = "Sách không tồn tại!" });
                }

                if (book.Stock <= 0)
                {
                    return Json(new { success = false, message = "Sản phẩm đã hết hàng!" });
                }

                var cartItem = db.CartItems
                    .FirstOrDefault(c => c.BookId == bookId && c.UserId == userId);

                if (cartItem != null)
                {
                    if (cartItem.Quantity + quantity > book.Stock)
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"Chỉ còn {book.Stock} sản phẩm trong kho!"
                        });
                    }

                    cartItem.Quantity += quantity;
                }
                else
                {
                    if (quantity > book.Stock)
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"Chỉ còn {book.Stock} sản phẩm trong kho!"
                        });
                    }

                    cartItem = new CartItem
                    {
                        BookId = bookId,
                        Quantity = quantity,
                        UserId = userId,
                        CreatedAt = DateTime.Now
                    };

                    db.CartItems.Add(cartItem);
                }

                db.SaveChanges();

                int cartCount = db.CartItems
                    .Where(c => c.UserId == userId)
                    .Sum(c => c.Quantity);

                return Json(new
                {
                    success = true,
                    message = "Đã thêm vào giỏ hàng!",
                    cartCount = cartCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult UpdateQuantity(int cartItemId, int quantity)
        {
            try
            {
                string userId = User.Identity.GetUserId();
                var cartItem = db.CartItems
                    .FirstOrDefault(c => c.Id == cartItemId && c.UserId == userId);

                if (cartItem == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }

                if (quantity <= 0)
                {
                    return Json(new { success = false, message = "Số lượng phải lớn hơn 0!" });
                }

                var book = db.books.Find(cartItem.BookId);
                if (quantity > book.Stock)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Chỉ còn {book.Stock} sản phẩm trong kho!"
                    });
                }

                cartItem.Quantity = quantity;
                db.SaveChanges();

                var cartItems = db.CartItems
                    .Where(c => c.UserId == userId)
                    .ToList();

                return Json(new
                {
                    success = true,
                    itemTotal = cartItem.TotalPrice,
                    totalAmount = cartItems.Sum(c => c.TotalPrice)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult RemoveFromCart(int cartItemId)
        {
            try
            {
                string userId = User.Identity.GetUserId();

                var cartItem = db.CartItems
                    .FirstOrDefault(c => c.Id == cartItemId && c.UserId == userId);

                if (cartItem == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }

                db.CartItems.Remove(cartItem);
                db.SaveChanges();

                var cartItems = db.CartItems
                    .Where(c => c.UserId == userId)
                    .ToList();

                return Json(new
                {
                    success = true,
                    totalAmount = cartItems.Sum(c => c.TotalPrice),
                    cartCount = cartItems.Sum(c => c.Quantity)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult ClearCart()
        {
            string userId = User.Identity.GetUserId();

            var cartItems = db.CartItems
                .Where(c => c.UserId == userId);

            db.CartItems.RemoveRange(cartItems);
            db.SaveChanges();

            return Json(new { success = true });
        }

        public ActionResult GetCartCount()
        {
            string userId = User.Identity.GetUserId();

            int count = db.CartItems
                .Where(c => c.UserId == userId)
                .Sum(c => c.Quantity);

            return Json(new { count = count }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Checkout()
        {
            var userId = User.Identity.GetUserId();
            var cartItems = db.CartItems.Where(c => c.UserId == userId).ToList();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Checkout", "Order");
        }
    }
}
