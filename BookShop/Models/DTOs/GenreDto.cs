using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BookShop.Models.DTOs
{
    public class GenreDto
    {
        [DisplayName("Thể loại")]
        [Required(ErrorMessage = "Vui lòng nhập tên thể loại: ")]
        [StringLength(200)]
        public string Name { get; set; }

        [DisplayName("Mô tả")]
        public string Description { get; set; }
    }
}