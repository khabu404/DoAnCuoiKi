using System.Collections.Generic;

namespace DoAnCuoiKi
{
    public class HoaDonItem
    {
        public string Ten { get; set; }
        public int SoLuong { get; set; }
        public double Gia { get; set; }
    }

    public static class HoaDon
    {
        public static List<HoaDonItem> DanhSach = new List<HoaDonItem>();
    }
}