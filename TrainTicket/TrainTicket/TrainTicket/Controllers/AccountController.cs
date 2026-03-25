using System.Linq;
using System.Web.Mvc;
using TrainTicket.Models;

namespace TrainTicket.Controllers
{
    public class AccountController : Controller
    {
        private TrainTicketDBDataContext db = new TrainTicketDBDataContext();

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var account = db.Accounts.FirstOrDefault(a => a.Username == username && a.Password == password);

            if (account != null)
            {
                Session["User"] = account;           // Lưu thông tin tài khoản
                Session["Username"] = account.Username; // Lưu tên người dùng để hiển thị
                return RedirectToAction("UserSchedule", "Schedule");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }



        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Account account)
        {
            if (ModelState.IsValid)
            {
                var newAccount = new Account
                {
                    Username = account.Username,
                    Password = account.Password,
                    Email = account.Email,
                    PhoneNumber = account.PhoneNumber,
                    Role = account.Role
                };

                db.Accounts.InsertOnSubmit(newAccount);
                db.SubmitChanges();
                return RedirectToAction("Login");
            }
            return View(account);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

    }
}
