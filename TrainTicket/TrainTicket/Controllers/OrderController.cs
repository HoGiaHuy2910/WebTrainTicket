using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Web;
using System.Web.Mvc;
using TrainTicket.Models;

namespace TrainTicket.Controllers
{
    public class OrderController : Controller
    {
        TrainTicketDBDataContext db = new TrainTicketDBDataContext();

        public ActionResult OrderHistory()
        {
            var account = Session["User"] as Account;
            if (account == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (account == null || account.Role != "Customer")
            {
                return RedirectToAction("Index", "Schedule"); // Chuyển hướng nếu không phải Customer
            }

            var orders = db.Orders
                           .Where(o => o.AccountID == account.AccountID)
                           .OrderByDescending(o => o.OrderDate)
                           .ToList();

            return View(orders);
        }

        public ActionResult OrderDetail(int OrderID)
        {
            var account = Session["User"] as Account;
            if (account == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var orderDetail = (from o in db.Orders
                               join od in db.OrderDetails on o.OrderID equals od.OrderID
                               join r in db.Routes on od.RouteID equals r.RouteID
                               join a in db.Accounts on o.AccountID equals a.AccountID
                               where o.AccountID == account.AccountID && o.OrderID == OrderID
                               select new OrderDetailViewModel
                               {
                                   OrderDetailID = od.OrderDetailID,
                                   OrderID = OrderID,
                                   RouteID = r.RouteID,
                                   TicketPrice = od.TicketPrice,
                                   Quantity = od.Quantity,
                                   OrderDetailStatus = od.Status
                               }).ToList();

            if (!orderDetail.Any())
            {
                ViewBag.Message = "No ticket details found.";
                return View();
            }

            ViewBag.Order = db.Orders.FirstOrDefault(o => o.OrderID == OrderID);
            return View(orderDetail);
        }

        // Thêm yêu cầu trả vé mới
        public ActionResult RequestRefund(int id) // id là OrderDetailID
        {
            var orderDetail = db.OrderDetails.SingleOrDefault(od => od.OrderDetailID == id);

            if (orderDetail != null)
            {
                var accountID = db.Orders
                                  .Where(o => o.OrderID == orderDetail.OrderID)
                                  .Select(o => o.AccountID)
                                  .FirstOrDefault();

                var refundRequest = new RefundRequest
                {
                    OrderDetailID = orderDetail.OrderDetailID,
                    AccountID = accountID,
                    RequestDate = DateTime.Now,  // Thêm dòng này
                    Status = "Processing"
                };


                db.RefundRequests.InsertOnSubmit(refundRequest);
                db.SubmitChanges();
            }

            return RedirectToAction("OrderDetail", new { OrderID = orderDetail.OrderID });

        }
    }
}