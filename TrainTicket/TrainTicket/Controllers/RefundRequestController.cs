using System;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using TrainTicket.Models;

namespace TrainTicket.Controllers
{
    public class RefundRequestController : Controller
    {
        private TrainTicketDBDataContext db = new TrainTicketDBDataContext();

        // Hiển thị danh sách yêu cầu trả vé
        public ActionResult Index()
        {
            var account = Session["User"] as Account;
            if (account == null || account.Role != "Admin")
            {
                return RedirectToAction("UserSchedule", "Schedule"); // Chuyển hướng nếu không phải Admin
            }

            var refundRequests = (from rr in db.RefundRequests
                                  join od in db.OrderDetails on rr.OrderDetailID equals od.OrderDetailID
                                  join acc in db.Accounts on rr.AccountID equals acc.AccountID
                                  select new Models.RefundRequestViewModel
                                  {
                                      RequestID = rr.RequestID,
                                      OrderDetailID = od.OrderDetailID,
                                      AccountID = acc.AccountID,
                                      RequestDate = rr.RequestDate,
                                      Status = rr.Status
                                  }).ToList();

            return View(refundRequests);
        }



        // Phê duyệt yêu cầu trả vé
        public ActionResult Approve(int id)
        {
            var request = db.RefundRequests.FirstOrDefault(r => r.RequestID == id);
            if (request != null)
            {
                var ticket = db.OrderDetails.FirstOrDefault(t => t.OrderDetailID == request.OrderDetailID);
                if (ticket != null)
                {
                    ticket.Status = "Cancelled";
                    db.OrderDetails.DeleteOnSubmit(ticket); // Xóa vé khỏi bảng OrderDetails
                }

                request.Status = "Cancelled"; // Đổi trạng thái yêu cầu trả vé
                db.SubmitChanges();
            }

            return RedirectToAction("Index");
        }
        // Từ chối yêu cầu trả vé
        public ActionResult Reject(int id)
        {
            var request = db.RefundRequests.FirstOrDefault(r => r.RequestID == id);
            if (request != null)
            {
                request.Status = "Rejected"; // Cập nhật trạng thái thành "Đã từ chối"
                db.SubmitChanges();
            }

            return RedirectToAction("Index");
        }
    }
}