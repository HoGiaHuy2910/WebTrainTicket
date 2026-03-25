using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using TrainTicket.Models;

namespace TrainTicket.Controllers
{
    public class CartController : Controller
    {
        TrainTicketDBDataContext db = new TrainTicketDBDataContext();

        public List<Cart> getCart()
        {
            var cart = Session["Cart"] as List<Cart>;
            if (cart == null)
            {
                cart = new List<Cart>();
                Session["Cart"] = cart; // ⚠️ Gán lại giỏ hàng trống vào Session
            }
            return cart;
        }

        public ActionResult Index()
        {
            return RedirectToAction("Cart");
        }

        public ActionResult AddCart(int id, string strURL)
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var route = db.Routes.FirstOrDefault(r => r.RouteID == id);
            if (route == null)
            {
                TempData["Message"] = "Route not found!";
                return Redirect(strURL);
            }

            List<Cart> cart = getCart();
            var existingItem = cart.FirstOrDefault(x => x.RouteID == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new Cart
                {
                    RouteID = route.RouteID,
                    TrainCode = route.TrainCode,
                    DepartureStation = route.DepartureStation,
                    ArrivalStation = route.ArrivalStation,
                    DepartureDate = route.DepartureDate,
                    DepartureTime = route.DepartureTime,
                    ArrivalTime = route.ArrivalTime,
                    Quantity = 1,
                    TicketPrice = route.TicketPrice
                });
            }

            Session["Cart"] = cart;
            return RedirectToAction("UserSchedule", "Schedule");
        }

        private int sumQuantity()
        {
            return getCart().Sum(n => n.Quantity);
        }

        private int sumProductQuantity()
        {
            return getCart().Count;
        }

        private decimal Total()
        {
            return getCart().Sum(n => n.Total);
        }

        public ActionResult Cart()
        {
            var account = Session["User"] as Account;
            if (account == null || account.Role != "Customer")
            {
                return RedirectToAction("Index", "Schedule"); // Chuyển hướng nếu không phải Customer
            }

            ViewBag.sumQuantity = sumQuantity();
            ViewBag.Total = Total();
            ViewBag.sumProductQuantity = sumProductQuantity();
            return View(getCart());
        }

        public ActionResult CartPartial()
        {
            ViewBag.sumQuantity = sumQuantity();
            ViewBag.Total = Total();
            ViewBag.sumProductQuantity = sumProductQuantity();
            return PartialView();
        }

        public ActionResult CartDelete(int id)
        {
            List<Cart> lstCart = getCart();
            Cart product = lstCart.SingleOrDefault(n => n.RouteID == id);
            if (product != null)
            {
                lstCart.Remove(product);
            }
            return RedirectToAction("Cart");
        }

        public ActionResult CartUpdate(int id, FormCollection collection)
        {
            List<Cart> lstCart = getCart();
            Cart product = lstCart.SingleOrDefault(n => n.RouteID == id);
            if (product != null)
            {
                int newQuantity;
                if (int.TryParse(collection["txtQuantity"], out newQuantity) && newQuantity > 0)
                {
                    product.Quantity = newQuantity;
                }
                else
                {
                    TempData["Error"] = "Invalid quantity. Please enter a positive integer.";
                }
            }
            return RedirectToAction("Cart");
        }

        public ActionResult AllCartDelete()
        {
            getCart().Clear();
            return RedirectToAction("Cart");
        }

        [HttpGet]
        public ActionResult PlaceOrder()
        {
            if (Session["User"] == null || Session["User"].ToString() == "")
            {
                return RedirectToAction("Login", "Account");
            }
            var account = Session["User"] as Account;
            if (account == null || account.Role != "Customer")
            {
                return RedirectToAction("Index", "Schedule"); // Chuyển hướng nếu không phải Customer
            }
            if (Session["Cart"] == null)
            {
                return RedirectToAction("Index", "Book");
            }

            List<Cart> lstCart = getCart();

            ViewBag.sumQuantity = sumQuantity();
            ViewBag.Total = Total();
            ViewBag.sumProductQuantity = sumProductQuantity();

            return View(lstCart);
        }
        [HttpPost]
        public ActionResult PlaceOrder(FormCollection collection)
        {
            // Tạo mới đối tượng đơn hàng
            Order orders = new Order();
            Account user = (Account)Session["User"];

            // Lấy thông tin từ giỏ hàng
            List<Cart> cart = getCart();

            if (cart == null || !cart.Any())
            {
                ModelState.AddModelError("", "Your cart is empty.");
                return View(cart); // Quay lại trang PlaceOrder nếu giỏ hàng rỗng
            }

            // Tính tổng tiền đơn hàng
            decimal totalAmount = cart.Sum(item => item.TicketPrice * item.Quantity);

            // Gán thông tin cho đơn hàng
            orders.AccountID = user.AccountID;
            orders.OrderDate = DateTime.Now;
            orders.TotalAmount = totalAmount;
            orders.Status = "Pending";

            // Thêm đơn hàng mới vào cơ sở dữ liệu
            db.Orders.InsertOnSubmit(orders);
            db.SubmitChanges();

            // Thêm chi tiết đơn hàng cho mỗi mục trong giỏ hàng
            foreach (var item in cart)
            {
                OrderDetail orderDetail = new OrderDetail();
                orderDetail.OrderID = orders.OrderID;
                orderDetail.RouteID = item.RouteID;
                orderDetail.TicketPrice = item.TicketPrice;
                orderDetail.Quantity = item.Quantity;
                orderDetail.Status = "Booked";

                // Lưu thông tin vào cơ sở dữ liệu
                db.OrderDetails.InsertOnSubmit(orderDetail);
            }

            db.SubmitChanges();
            // Gửi email xác nhận như cũ
            string contentCustomer = System.IO.File.ReadAllText(Server.MapPath("~/Content/templates/send2.html"));
            contentCustomer = contentCustomer.Replace("{{MaDon}}", orders.OrderID.ToString());
            contentCustomer = contentCustomer.Replace("{{NgayDatHang}}", orders.OrderDate.ToString("dd/MM/yyyy HH:mm"));
            contentCustomer = contentCustomer.Replace("{{TenKhachHang}}", user.Username);
            contentCustomer = contentCustomer.Replace("{{Phone}}", user.PhoneNumber);
            contentCustomer = contentCustomer.Replace("{{Email}}", user.Email);
            contentCustomer = contentCustomer.Replace("{{ThanhTien}}", totalAmount.ToString("N0") + " VND");
            contentCustomer = contentCustomer.Replace("{{TongTien}}", totalAmount.ToString("N0") + " VND");

            // Render chi tiết vé
            string strSanPham = "";
            foreach (var item in cart)
            {
                strSanPham += "<tr>";
                strSanPham += $"<td>{orders.OrderID}</td>";
                strSanPham += $"<td>{item.TrainCode}</td>";
                strSanPham += $"<td>{item.DepartureStation}</td>";
                strSanPham += $"<td>{item.ArrivalStation}</td>";
                strSanPham += $"<td>{item.DepartureDate:yyyy - MM - dd}</td>";
                strSanPham += $"<td>{item.DepartureTime.ToString(@"hh\:mm")}</td>";
                strSanPham += $"<td>{item.ArrivalTime.ToString(@"hh\:mm")}</td>";
                strSanPham += $"<td>{item.Quantity}</td>";
                strSanPham += $"<td>{item.TicketPrice:N0} VND</td>";
                strSanPham += "</tr>";
            }
            contentCustomer = contentCustomer.Replace("{{SanPham}}", strSanPham);

            TrainTicket.Common.Common.SendMail("Train Ticket", "Xác nhận đơn đặt vé #" + orders.OrderID, contentCustomer, user.Email);
            // Xóa giỏ hàng sau khi đặt hàng thành công
            Session["Cart"] = null;
            return RedirectToAction("ConfirmOrder", "Cart");
        }
        public ActionResult ConfirmOrder()
        {
            return View();
        }
    }
}
