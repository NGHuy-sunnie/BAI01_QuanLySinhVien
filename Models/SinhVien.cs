using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace BAI01_QuanLySinhVien.Model
{
    public class SinhVien
    {
        public int Id { get; set; }

        [DisplayName("Mã SV")]
        public string MaSV { get; set; } = "";

        [DisplayName("Họ tên")]
        public string HoTen { get; set; } = "";

        [DisplayName("Ngày sinh")]
        public DateTime NgaySinh { get; set; }

        [DisplayName("Giới tính")]
        public string GioiTinh { get; set; } = "";

        [DisplayName("Điểm TB")]
        public double? DiemTB { get; set; }

        [Browsable(false)]
        public int KhoaId { get; set; }
        public Khoa? Khoa { get; set; } 
    }
}