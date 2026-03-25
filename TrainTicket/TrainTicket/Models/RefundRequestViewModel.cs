using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainTicket.Models
{
    public class RefundRequestViewModel
    {
        [Key]
        public int RequestID { get; set; }

        [Required]
        public int OrderDetailID { get; set; }

        public int? OrderID { get; set; }


        [Required]
        public int AccountID { get; set; }

        public DateTime? RequestDate { get; set; } = DateTime.Now;

        // Lấy Status từ OrderDetail
        [NotMapped] // Không lưu vào database, chỉ để hiển thị
        public string Status { get; set; }

        // Quan hệ với OrderDetail (Lấy trạng thái từ đây)
        [ForeignKey("OrderDetailID")]
        public virtual OrderDetail OrderDetail { get; set; }

        // Quan hệ với Account
        [ForeignKey("AccountID")]
        public virtual Account Account { get; set; }
    }
}
