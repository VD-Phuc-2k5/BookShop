using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using BookShop.Identity;
using BookShop.Models;
using Microsoft.AspNet.Identity;

namespace BookShop.Controllers
{
    [Authorize(Roles = "Customer")]
    public class OrderController : Controller
    {
        private readonly BookShopDbContext db = new BookShopDbContext();

        // GET: Order/Checkout
        public ActionResult Checkout()
        {
            var userId = User.Identity.GetUserId();
            var cartItems = db.CartItems
                .Where(c => c.UserId == userId)
                .Include("Book")
                .ToList();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index", "Cart");
            }

            // Tính tổng tiền
            double totalAmount = cartItems.Sum(c => c.TotalPrice);

            // Lấy thông tin user
            var appDbContext = new AppDbContext();
            var appUserStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(appUserStore);
            var user = userManager.FindById(userId);
            var order = new Order
            {
                UserId = userId,
                CustomerName = user.UserName,
                CustomerEmail = user.Email,
                CustomerPhone = user.PhoneNumber,
                ShippingAddress = user.Address,
                TotalAmount = totalAmount,
            };

            ViewBag.CartItems = cartItems;
            ViewBag.TotalAmount = totalAmount;

            return View(order);
        }

        // POST: Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(Order order)
        {
            if (!ModelState.IsValid)
            {
                var userId = User.Identity.GetUserId();
                var cartItems = db.CartItems
                    .Where(c => c.UserId == userId)
                    .Include("Book")
                    .ToList();

                ViewBag.CartItems = cartItems;
                ViewBag.TotalAmount = cartItems.Sum(c => c.TotalPrice);
                return View(order);
            }

            try
            {
                var userId = User.Identity.GetUserId();
                var cartItems = db.CartItems
                    .Where(c => c.UserId == userId)
                    .Include("Book")
                    .ToList();

                if (!cartItems.Any())
                {
                    TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                    return RedirectToAction("Index", "Cart");
                }

                // Lưu đơn hàng
                db.Orders.Add(order);
                db.SaveChanges();

                // Tạo chi tiết đơn hàng
                foreach (var item in cartItems)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.Id,
                        BookId = item.BookId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Book.Price
                    };
                    db.OrderDetails.Add(orderDetail);

                    // Cập nhật số lượng sách
                    var book = db.books.Find(item.BookId);
                    if (book != null)
                    {
                        book.Stock -= item.Quantity;
                    }
                }

                // Xóa giỏ hàng
                db.CartItems.RemoveRange(cartItems);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Đặt hàng thành công!";
                return RedirectToAction("OrderSuccess", new { id = order.Id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("Checkout");
            }
        }

        // GET: Order/OrderSuccess
        public ActionResult OrderSuccess(int id)
        {
            var userId = User.Identity.GetUserId();
            var order = db.Orders
                .FirstOrDefault(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // GET: Order/OrderDetail
        public ActionResult OrderDetail(int id)
        {
            var userId = User.Identity.GetUserId();
            var order = db.Orders
                .FirstOrDefault(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return HttpNotFound();
            }

            var orderDetails = db.OrderDetails
                .Where(od => od.OrderId == id)
                .Include("Book")
                .ToList();

            ViewBag.OrderDetails = orderDetails;
            return View(order);
        }

        // GET: Order/MyOrders
        public ActionResult MyOrders(int page = 1)
        {
            int pageSize = 5;
            var userId = User.Identity.GetUserId();

            var query = db.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt);

            int totalOrders = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalOrders / pageSize);
            var orders = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
            .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(orders);
        }

        // POST: Order/CancelOrder
        [HttpPost]
        public JsonResult CancelOrder(int orderId)
        {
            try
            {
                var userId = User.Identity.GetUserId();
                var order = db.Orders
                    .FirstOrDefault(o => o.Id == orderId && o.UserId == userId);

                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng!" });
                }

                // Chỉ cho phép hủy đơn hàng ở trạng thái Pending
                if (order.Status != "Pending")
                {
                    return Json(new { success = false, message = "Không thể hủy đơn hàng đã được xử lý!" });
                }

                order.Status = "Cancelled";
                order.UpdatedAt = DateTime.Now;

                // Hoàn lại số lượng sách
                var orderDetails = db.OrderDetails
                    .Where(od => od.OrderId == orderId)
                    .ToList();

                foreach (var detail in orderDetails)
                {
                    var book = db.books.Find(detail.BookId);
                    if (book != null)
                    {
                        book.Stock += detail.Quantity;
                    }
                }

                db.SaveChanges();

                return Json(new { success = true, message = "Hủy đơn hàng thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }
    }
}