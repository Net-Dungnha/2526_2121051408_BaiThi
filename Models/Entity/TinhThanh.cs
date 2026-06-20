using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Identity.Client;

namespace _2121051408_BaiThi.Models.Entity
{
    public class TinhThanh
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id {get; set;}
    
    [Required(ErrorMessage ="Ma tinh khong duoc de trong")]
    public string MaTinh {get;set;}=string.Empty;

    [Required(ErrorMessage ="Ten Tinh khong duoc de trong")]
    public string TenTinh {get; set;}=string.Empty;
  
}

}
