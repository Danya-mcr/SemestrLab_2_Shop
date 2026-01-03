using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SemestrLab2_CSHARP.Models
{
    [Table("Carts")]
    public class Cart
    {
        [Key]
        [Column("RecordId")]
        public int RecordId { get; set; }
        [Column("CartId")]
        public string CartId { get; set; }
        [Column("AlbumId")]
        [ForeignKey("Album")]
        public int AlbumId { get; set; }
        [Column("Count")]
        public int Count { get; set; }
        [Column("DateCreated")]
        public DateTime DateCreated { get; set; }
        public virtual Album Album { get; set; }
    }
}
