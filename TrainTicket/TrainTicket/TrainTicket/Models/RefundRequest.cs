using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrainTicket.Models
{
    public partial class RefundRequest
    {
        public int RequestID { get; set; }
        public int OrderDetailID { get; set; }
        public int AccountID { get; set; }
        public DateTime? RequestDate { get; set; }
        public string Status { get; set; }
    }

}