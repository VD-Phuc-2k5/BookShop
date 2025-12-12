using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BookShop.Models.DTOs
{
    public class AuthorDto
    {
        [Required(ErrorMessage = "Tên tác giả không được để trống")]
        [DisplayName("Tên tác giả")]
        public string Name { get; set; }

        [DisplayName("Tiểu sử")]
        public string Bio { get; set; }
    }
}