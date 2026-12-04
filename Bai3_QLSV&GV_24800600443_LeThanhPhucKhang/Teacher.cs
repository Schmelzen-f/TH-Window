
class Teacher : Person
{
    public string ChuyenMon { get; set; }

    public Teacher(string maSo, string hoTen,
                   string khoa, string? soDienThoai,
                   string chuyenMon)
        : base(maSo, hoTen, khoa, soDienThoai)
    {
        ChuyenMon = chuyenMon;
    }
}
