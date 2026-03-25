using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace TrainTicket
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Login",
                url: "Account/Login",
                defaults: new { controller = "Account", action = "Login" }
            );

            routes.MapRoute(
                name: "Register",
                url: "Account/Register",
                defaults: new { controller = "Account", action = "Register" }
            );

            routes.MapRoute(
                name: "PlaceOrder",
                url: "Cart/PlaceOrder",
                defaults: new { controller = "Cart", action = "PlaceOrder" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }

            );
            routes.MapRoute(
                name: "OrderHistory",
                url: "Order/History",
                defaults: new { controller = "Order", action = "OrderHistory" }
            );

            routes.MapRoute(
                name: "OrderDetail",
                url: "Order/OrderDetail/{id}",
                defaults: new { controller = "Order", action = "OrderDetail", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "RefundRequest",
                url: "RefundRequest/{action}/{id}",
                defaults: new { controller = "RefundRequest", action = "Index", id = UrlParameter.Optional }
            );

        }
    }
}
