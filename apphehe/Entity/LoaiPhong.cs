using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace apphehe.Entity
{
    internal class LoaiPhong
    {
        public LoaiPhong() { }
        public LoaiPhong(string maLoaiPhong, string loaiPhong, int giaTien, string moTa, string dienTich)
        {
            this.maLoaiPhong = maLoaiPhong;
            this.loaiPhong = loaiPhong;
            this.giaTien = giaTien;
            this.moTa = moTa;
            this.dienTich = dienTich;
        }
        private string maloaiphong;
        public string maLoaiPhong { get => maloaiphong; set => maloaiphong = value; }
        private string loaiphong;
        public string loaiPhong { get => loaiphong; set => loaiphong = value; }
        private string mota;
        public string moTa { get => mota; set => mota = value; }
        private string dientich;
        public string dienTich { get => dientich; set => dientich = value; }
        private int giatien;
        public int giaTien { get => giatien; set => giatien = value; }
    }
}

