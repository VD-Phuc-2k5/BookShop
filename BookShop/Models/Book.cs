using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookShop.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        [MaxLength(100, ErrorMessage = "Tên sách tối đa chỉ có 100 ký tự")]
        [Display(Name = "Tên sách")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Giá sách không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá sách phải là số và lớn hơn hoặc bằng 0")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        [Display(Name = "Đơn giá")]
        public double Price { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Ảnh bìa không hợp lệ")]
        [Display(Name = "Ảnh bìa")]
        public string CoverImageUrl { get; set; }

        [Required(ErrorMessage = "Ngày xuất bản không hợp lệ")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}")]
        [Display(Name = "Ngày xuất bản")]
        public DateTime? PublicationDate { get; set; }

        [Required(ErrorMessage = "Thể loại không được để trống")]
        [Display(Name = "Thể loại")]
        public int GenreId { get; set; }

        [ForeignKey("GenreId")]
        public virtual Genre Genre { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}")]
        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; } = null;

        public virtual ICollection<BookAuthor> BookAuthors { get; set; }

        [Required(ErrorMessage = "Số lượng tồn kho không được để trống")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượng tồn kho")]
        public int Stock { get; set; } = 0;

        [NotMapped]
        public bool IsInStock => Stock > 0;

        [NotMapped]
        public string StockStatus
        {
            get
            {
                if (Stock == 0) return "Hết hàng";
                if (Stock <= 5) return "Sắp hết";
                return "Còn hàng";
            }
        }
    }
}