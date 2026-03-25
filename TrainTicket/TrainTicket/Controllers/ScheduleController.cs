using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TrainTicket.Models; // Đảm bảo đúng namespace chứa DBML của bạn

namespace TrainTicket.Controllers
{
    public class ScheduleController : Controller
    {
        private TrainTicketDBDataContext db = new TrainTicketDBDataContext();

        // GET: Schedule
        public ActionResult Index(string departureStation, string arrivalStation, DateTime? departureDate)
        {
            var account = Session["User"] as Account;
            if (account == null || account.Role != "Admin")
            {
                return RedirectToAction("UserSchedule", "Schedule"); // Chuyển hướng nếu không phải Admin
            }

            var routes = db.Routes.AsQueryable();

            if (!string.IsNullOrEmpty(departureStation))
            {
                routes = routes.Where(r => r.DepartureStation.Contains(departureStation));
            }

            if (!string.IsNullOrEmpty(arrivalStation))
            {
                routes = routes.Where(r => r.ArrivalStation.Contains(arrivalStation));
            }

            if (departureDate.HasValue)
            {
                routes = routes.Where(r => r.DepartureDate == departureDate.Value);
            }

            return View(routes.ToList());
        }

        public ActionResult Edit(int id)
        {
            var route = db.Routes.FirstOrDefault(r => r.RouteID == id);
            if (route == null)
            {
                return HttpNotFound();
            }
            return View(route);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Route route)
        {
            if (ModelState.IsValid)
            {
                var existingRoute = db.Routes.FirstOrDefault(r => r.RouteID == route.RouteID);
                if (existingRoute != null)
                {
                    existingRoute.TrainCode = route.TrainCode;
                    existingRoute.DepartureStation = route.DepartureStation;
                    existingRoute.ArrivalStation = route.ArrivalStation;
                    existingRoute.DepartureDate = route.DepartureDate;
                    existingRoute.DepartureTime = route.DepartureTime;
                    existingRoute.ArrivalTime = route.ArrivalTime;
                    existingRoute.TicketPrice = route.TicketPrice;

                    db.SubmitChanges(); // Cập nhật dữ liệu
                    return RedirectToAction("Index");
                }
            }
            return View(route);
        }


        // GET: Schedule/Add
        public ActionResult Add()
        {
            return View();
        }

        // POST: Schedule/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(Route newRoute)
        {
            if (ModelState.IsValid)
            {
                db.Routes.InsertOnSubmit(newRoute);
                db.SubmitChanges();
                return RedirectToAction("Index");
            }
            return View(newRoute);
        }


        // POST: Schedule/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var route = db.Routes.SingleOrDefault(r => r.RouteID == id);
            if (route != null)
            {
                db.Routes.DeleteOnSubmit(route);
                db.SubmitChanges();
            }
            return RedirectToAction("Index");
        }
        public ActionResult UserSchedule(string departureStation, string arrivalStation, DateTime? departureDate)
        {
            var account = Session["User"] as Account;
            if (account == null || account.Role != "Customer")
            {
                return RedirectToAction("Index", "Schedule"); // Chuyển hướng nếu không phải Customer
            }

            var routes = db.Routes.AsQueryable();

            if (!string.IsNullOrEmpty(departureStation))
            {
                routes = routes.Where(r => r.DepartureStation.Contains(departureStation));
            }

            if (!string.IsNullOrEmpty(arrivalStation))
            {
                routes = routes.Where(r => r.ArrivalStation.Contains(arrivalStation));
            }

            if (departureDate.HasValue)
            {
                routes = routes.Where(r => r.DepartureDate == departureDate.Value);
            }

            return View(routes.ToList());
        }
        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

    }
}