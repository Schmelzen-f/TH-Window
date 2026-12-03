class SinhVien
{
    public string MaSo { get; set; }
    public string HoTen { get; set; }
    public string Khoa { get; set; }
    public double DiemTrungBinh { get; set; }
    public string? SoDienThoai { get; set; }

    public SinhVien(string maSo, string hoTen, string khoa,
                    double diemTrungBinh, string? soDienThoai)
    {
        MaSo = maSo;
        HoTen = hoTen;
        Khoa = khoa;
        DiemTrungBinh = diemTrungBinh;
        SoDienThoai = soDienThoai;
    }
}