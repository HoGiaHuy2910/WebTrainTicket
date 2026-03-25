using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TrainTicket.Models
{
    public class OrderHistory
    {
        [Key] // Đảm bảo có thuộc tính này
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tăng
        public int OrderID { get; set; }

        public int AccountID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}