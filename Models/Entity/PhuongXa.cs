using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices.Marshalling;
using Humanizer;
using Microsoft.Identity.Client;

namespace _2121051408_BaiThi.Models.Entity
{
    public class PhuongXa
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id{get; set; }

        [Required(ErrorMessage ="Ma phuong xa khong duoc de trong")]
        [MaxLength(50)]
        public string MaPhuongXa{get; set;}

        [MaxLength(50)]
        public string TenPhuongXa{get; set;}


        public class TinhThanh
        {
            public int Id {get; set;}
        }

        



    }
}