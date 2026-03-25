using System;

namespace TrainTicket.Models
{
    public class Schedule
    {
        public int RouteID { get; set; }
        public string TrainCode { get; set; }
        public string DepartureStation { get; set; }
        public string ArrivalStation { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal TicketPrice { get; set; }
    }
}
