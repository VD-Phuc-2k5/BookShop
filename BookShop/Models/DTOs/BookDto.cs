using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace BookShop.Models.DTOs
{
    public class BookDto
    {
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

        [Display(Name = "Ảnh bìa")]
        public HttpPostedFileBase ImageFile { get; set; }

        [Required(ErrorMessage = "Ngày xuất bản không được để trống")]
        [Display(Name = "Ngày xuất bản")]
        public int Day { get; set; }

        [Required(ErrorMessage = "Tháng xuất bản không được để trống")]
        [Display(Name = "Tháng xuất bản")]
        public int Month { get; set; }

        [Required(ErrorMessage = "Năm xuất bản không được để trống")]
        [Display(Name = "Năm xuất bản")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Thể loại không được để trống")]
        [Display(Name = "Thể loại")]
        public int GenreId { get; set; }

        public List<int> AuthorIds { get; set; } = new List<int>();
    }
}