using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace BookShop.Models
{
    public class Genre
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Thể loại")]
        [Required(ErrorMessage = "Vui lòng nhập tên thể loại")]
        [StringLength(200)]
        public string Name { get; set; }

        [DisplayName("Mô tả")]
        public string Description { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}