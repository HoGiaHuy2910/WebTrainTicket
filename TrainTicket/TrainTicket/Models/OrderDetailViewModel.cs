using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrainTicket.Models
{
    public class OrderDetailViewModel
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int RouteID { get; set; }
        public decimal TicketPrice { get; set; }
        public int Quantity { get; set; }
        public string OrderDetailStatus { get; set; }
    }
}
