using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KTGK_De1.Models
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        [StringLength(10)]
        public string STK { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string TenNH { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal SoDuDauKy { get; set; }

        public virtual ICollection<GiaoDich> GiaoDiches { get; set; } = new List<GiaoDich>();
    }
}
