using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using BookShop.Attributes;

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
        [Display(Name = "Đơn giá")]
        public double Price { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; } = "";

        [Display(Name = "Ảnh bìa")]
        public HttpPostedFileBase ImageFile { get; set; }

        [Required(ErrorMessage = "Ngày không được để trống")]
        [Range(1, 31, ErrorMessage = "Ngày không hợp lệ")]
        [Display(Name = "Ngày xuất bản")]
        public int Day { get; set; }

        [Required(ErrorMessage = "Tháng không được để trống")]
        [Range(1, 12, ErrorMessage = "Tháng không hợp lệ")]
        [Display(Name = "Tháng xuất bản")]
        public int Month { get; set; }

        [Required(ErrorMessage = "Năm không được để trống")]
        [Range(1900, 2100, ErrorMessage = "Năm không hợp lệ")]
        [Display(Name = "Năm xuất bản")]
        public int Year { get; set; }

        [ValidDate("Day", "Month", "Year", ErrorMessage = "Ngày xuất bản không hợp lệ")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày xuất bản")]
        public DateTime? PublicationDate
        {
            get
            {
                if (Year >= 1900 && Month >= 1 && Month <= 12 && Day >= 1 && Day <= 31)
                {
                    try
                    {
                        return new DateTime(Year, Month, Day);
                    }
                    catch
                    {
                        return null;
                    }
                }
                return null;
            }
        }
    }
}