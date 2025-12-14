using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using BookShop.Models;

namespace BookShop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrderManagementController : Controller
    {
        private readonly BookShopDbContext db = new BookShopDbContext();

        // GET: OrderManagement
        public ActionResult Index(string status = "", string searchTerm = "", int page = 1)
        {
            int pageSize = 10;
            var orders = db.Orders.AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                orders = orders.Where(o => o.Status == status);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                orders = orders.Where(o =>
                    o.CustomerName.Contains(searchTerm) ||
                    o.CustomerPhone.Contains(searchTerm) ||
                    o.CustomerEmail.Contains(searchTerm)
                );
            }

            int totalOrders = orders.Count();
            int totalPages = (int)Math.Ceiling((double)totalOrders / pageSize);

            var orderList = orders
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Thống kê
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.PendingOrders = db.Orders.Count(o => o.Status == "Pending");
            ViewBag.ShippedOrders = db.Orders.Count(o => o.Status == "Shipped");
            ViewBag.DeliveredOrders = db.Orders.Count(o => o.Status == "Delivered");
            ViewBag.CancelledOrders = db.Orders.Count(o => o.Status == "Cancelled");
            ViewBag.TotalRevenue = db.Orders
                .Where(o => o.Status == "Delivered")
                .Sum(o => (double?)o.TotalAmount) ?? 0;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Status = status;
            ViewBag.SearchTerm = searchTerm;

            return View(orderList);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }

            var orderDetails = db.OrderDetails
                .Where(od => od.OrderId == id)
                .Include(od => od.Book)
                .ToList();

            ViewBag.OrderDetails = orderDetails;
            return View(order);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }

            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "Pending", Text = "Chờ xử lý" },
                new { Value = "Shipped", Text = "Đang giao hàng" },
                new { Value = "Delivered", Text = "Đã giao hàng" },
                new { Value = "Cancelled", Text = "Đã hủy" }
            }, "Value", "Text", order.Status);

            return View(order);
        }

        [HttpPost]
        public ActionResult Edit(Order order)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingOrder = db.Orders.Find(order.Id);
                    if (existingOrder == null)
                    {
                        return HttpNotFound();
                    }

                    existingOrder.CustomerName = order.CustomerName;
                    existingOrder.CustomerEmail = order.CustomerEmail;
                    existingOrder.CustomerPhone = order.CustomerPhone;
                    existingOrder.ShippingAddress = order.ShippingAddress;
                    existingOrder.Note = order.Note;
                    existingOrder.Status = order.Status;
                    existingOrder.UpdatedAt = DateTime.Now;

                    db.Entry(existingOrder).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Cập nhật đơn hàng thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
                }
            }

            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "Pending", Text = "Chờ xử lý" },
                new { Value = "Shipped", Text = "Đang giao hàng" },
                new { Value = "Delivered", Text = "Đã giao hàng" },
                new { Value = "Cancelled", Text = "Đã hủy" }
            }, "Value", "Text", order.Status);

            return View(order);
        }

        // POST: OrderManagement/UpdateStatus
        [HttpPost]
        public JsonResult UpdateStatus(int orderId, string status)
        {
            try
            {
                var order = db.Orders.Find(orderId);
                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng!" });
                }

                order.Status = status;
                order.UpdatedAt = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "Cập nhật trạng thái thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }

            var orderDetails = db.OrderDetails
                .Where(od => od.OrderId == id)
                .Include(od => od.Book)
                .ToList();

            ViewBag.OrderDetails = orderDetails;
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var order = db.Orders.Find(id);
                if (order == null)
                {
                    return HttpNotFound();
                }

                // Hoàn lại số lượng sách nếu đơn hàng chưa giao
                if (order.Status != "Delivered")
                {
                    var orderDetails = db.OrderDetails.Where(od => od.OrderId == id).ToList();
                    foreach (var detail in orderDetails)
                    {
                        var book = db.books.Find(detail.BookId);
                        if (book != null)
                        {
                            book.Stock += detail.Quantity;
                        }
                    }
                }

                // Xóa chi tiết đơn hàng trước
                var details = db.OrderDetails.Where(od => od.OrderId == id).ToList();
                db.OrderDetails.RemoveRange(details);

                // Xóa đơn hàng
                db.Orders.Remove(order);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Xóa đơn hàng thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("Delete", new { id = id });
            }
        }
    }
}