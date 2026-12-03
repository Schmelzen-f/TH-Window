
class Student : Person
{
    public double DiemTB { get; set; }

    public Student(string maSo, string hoTen,
                   string khoa, string? soDienThoai,
                   double diemTB)
        : base(maSo, hoTen, khoa, soDienThoai)
    {
        DiemTB = diemTB;
    }
}
