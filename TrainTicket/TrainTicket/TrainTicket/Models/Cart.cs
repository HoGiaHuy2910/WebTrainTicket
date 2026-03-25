using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrainTicket.Models
{
    public partial class Cart
    {
        TrainTicketDBDataContext db = new TrainTicketDBDataContext();
        public int RouteID { get; set; }
        public string TrainCode { get; set; }
        public string DepartureStation { get; set; }
        public string ArrivalStation { get; set; }
        public DateTime DepartureDate { get; set; }
        public TimeSpan DepartureTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public int Quantity { get; set; }
        public decimal TicketPrice { get; set; }

        public decimal Total
        {
            get { return Quantity * TicketPrice; }
        }
    }

}