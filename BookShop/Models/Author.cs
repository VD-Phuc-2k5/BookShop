using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace BookShop.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên tác giả không được để trống")]
        [DisplayName("Tên tác giả")]
        public string Name { get; set; }

        [DisplayName("Tiểu sử")]
        public string Bio { get; set; }

        public virtual ICollection<BookAuthor> BookAuthors { get; set; }
    }
}