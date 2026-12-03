
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Danh sach sinh vien va giang vien
    static List<Student> danhSachSV = new List<Student>();
    static List<Teacher> danhSachGV = new List<Teacher>();

    // Ham nhap chuoi khong de trong
    static string NhapChuoi(string thongBao)
    {
        string? s;

        do
        {
            Console.Write(thongBao);
            s = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(s))
                Console.WriteLine("Khong duoc de trong!");

        } while (string.IsNullOrWhiteSpace(s));

        return s.Trim();
    }

    // Ham nhap diem tu 0 den 10
    static double NhapDiem()
    {
        double diem;

        while (true)
        {
            Console.Write("Nhap diem trung binh: ");

            if (double.TryParse(Console.ReadLine(), out diem)
                && diem >= 0 && diem <= 10)
            {
                return diem;
            }

            Console.WriteLine("Diem khong hop le! Nhap lai.");
        }
    }

    // Ham kiem tra ma so bi trung
    static bool KiemTraMaSo(string maSo)
    {
        return danhSachSV.Any(sv => sv.MaSo.Equals(
                   maSo, StringComparison.OrdinalIgnoreCase))
            || danhSachGV.Any(gv => gv.MaSo.Equals(
                   maSo, StringComparison.OrdinalIgnoreCase));
    }

    // Ham nhap ma so khong trung
    static string NhapMaSo()
    {
        while (true)
        {
            string maSo = NhapChuoi("Nhap ma so: ");

            if (!KiemTraMaSo(maSo))
                return maSo;

            Console.WriteLine("Ma so da ton tai! Nhap lai.");
        }
    }

    // Ham nhap so dien thoai
    static string? NhapSDT()
    {
        Console.Write("Nhap so dien thoai (Enter de bo qua): ");
        string? sdt = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(sdt))
            return null;

        return sdt.Trim();
    }

    // 1. Them sinh vien
    static void ThemSinhVien()
    {
        Console.WriteLine("\n=== THEM SINH VIEN ===");

        string maSo = NhapMaSo();
        string hoTen = NhapChuoi("Nhap ho ten: ");
        string khoa = NhapChuoi("Nhap khoa: ");
        string? sdt = NhapSDT();
        double diem = NhapDiem();

        Student sv = new Student(
            maSo, hoTen, khoa, sdt, diem
        );

        danhSachSV.Add(sv);

        Console.WriteLine("Them sinh vien thanh cong!");
    }

    // 2. Them giang vien
    static void ThemGiangVien()
    {
        Console.WriteLine("\n=== THEM GIANG VIEN ===");

        string maSo = NhapMaSo();
        string hoTen = NhapChuoi("Nhap ho ten: ");
        string khoa = NhapChuoi("Nhap khoa: ");
        string? sdt = NhapSDT();
        string chuyenMon = NhapChuoi("Nhap chuyen mon: ");

        Teacher gv = new Teacher(
            maSo, hoTen, khoa, sdt, chuyenMon
        );

        danhSachGV.Add(gv);

        Console.WriteLine("Them giang vien thanh cong!");
    }

    // 3. Xuat danh sach sinh vien
    static void XuatDanhSachSV()
    {
        Console.WriteLine("\n=== DANH SACH SINH VIEN ===");

        if (danhSachSV.Count == 0)
        {
            Console.WriteLine("Danh sach sinh vien trong!");
            return;
        }

        foreach (Student sv in danhSachSV)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("Ma so: " + sv.MaSo);
            Console.WriteLine("Ho ten: " + sv.HoTen);
            Console.WriteLine("Khoa: " + sv.Khoa);
            Console.WriteLine("So dien thoai: " +
                (sv.SoDienThoai ?? "Chua cap nhat"));
            Console.WriteLine("Diem TB: " + sv.DiemTB);
        }
    }

    // 4. Xuat danh sach giang vien
    static void XuatDanhSachGV()
    {
        Console.WriteLine("\n=== DANH SACH GIANG VIEN ===");

        if (danhSachGV.Count == 0)
        {
            Console.WriteLine("Danh sach giang vien trong!");
            return;
        }

        foreach (Teacher gv in danhSachGV)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("Ma so: " + gv.MaSo);
            Console.WriteLine("Ho ten: " + gv.HoTen);
            Console.WriteLine("Khoa: " + gv.Khoa);
            Console.WriteLine("So dien thoai: " +
                (gv.SoDienThoai ?? "Chua cap nhat"));
            Console.WriteLine("Chuyen mon: " + gv.ChuyenMon);
        }
    }

    // 5. Dem so luong sinh vien va giang vien
    static void DemSoLuong()
    {
        Console.WriteLine("\n=== THONG KE SO LUONG ===");

        Console.WriteLine("Tong so sinh vien: "
            + danhSachSV.Count);

        Console.WriteLine("Tong so giang vien: "
            + danhSachGV.Count);
    }

    // 6. Xuat sinh vien thuoc khoa CNTT
    static void XuatSinhVienCNTT()
    {
        Console.WriteLine("\n=== SINH VIEN KHOA CNTT ===");

        var ketQua = danhSachSV.Where(sv =>
            sv.Khoa.Equals("CNTT",
                StringComparison.OrdinalIgnoreCase));

        if (!ketQua.Any())
        {
            Console.WriteLine("Khong co sinh vien khoa CNTT!");
            return;
        }

        foreach (Student sv in ketQua)
        {
            Console.WriteLine(sv.MaSo + " - "
                + sv.HoTen + " - Diem: " + sv.DiemTB);
        }
    }

    // 7. Giang vien co chuyen mon chua Lap trinh
    static void XuatGiangVienLapTrinh()
    {
        Console.WriteLine("\n=== GIANG VIEN CHUYEN MON LAP TRINH ===");

        var ketQua = danhSachGV.Where(gv =>
            gv.ChuyenMon.Contains("Lap trinh",
                StringComparison.OrdinalIgnoreCase));

        if (!ketQua.Any())
        {
            Console.WriteLine("Khong tim thay giang vien!");
            return;
        }

        foreach (Teacher gv in ketQua)
        {
            Console.WriteLine(gv.MaSo + " - "
                + gv.HoTen + " - " + gv.ChuyenMon);
        }
    }

    // 8. Sinh vien diem cao nhat thuoc khoa CNTT
    static void XuatSinhVienDiemCaoNhat()
    {
        Console.WriteLine("\n=== SINH VIEN CNTT DIEM CAO NHAT ===");

        var ketQua = danhSachSV.Where(sv =>
            sv.Khoa.Equals("CNTT",
                StringComparison.OrdinalIgnoreCase)).ToList();

        if (ketQua.Count == 0)
        {
            Console.WriteLine("Khong co sinh vien khoa CNTT!");
            return;
        }

        double diemCaoNhat = ketQua.Max(sv => sv.DiemTB);

        foreach (Student sv in ketQua.Where(
            sv => sv.DiemTB == diemCaoNhat))
        {
            Console.WriteLine("Ma so: " + sv.MaSo);
            Console.WriteLine("Ho ten: " + sv.HoTen);
            Console.WriteLine("Khoa: " + sv.Khoa);
            Console.WriteLine("Diem TB cao nhat: " + sv.DiemTB);
        }
    }

    // Ham xep loai hoc luc
    static string XepLoai(double diem)
    {
        if (diem >= 8)
            return "Gioi";
        else if (diem >= 6.5)
            return "Kha";
        else if (diem >= 5)
            return "Trung binh";
        else if (diem >= 3.5)
            return "Yeu";
        else
            return "Kem";
    }

    // 9. Thong ke so luong theo xep loai hoc luc
    static void ThongKeHocLuc()
    {
        Console.WriteLine("\n=== THONG KE HOC LUC ===");

        if (danhSachSV.Count == 0)
        {
            Console.WriteLine("Danh sach sinh vien trong!");
            return;
        }

        var ketQua = danhSachSV.GroupBy(
            sv => XepLoai(sv.DiemTB));

        foreach (var nhom in ketQua)
        {
            Console.WriteLine(nhom.Key + ": "
                + nhom.Count() + " sinh vien");
        }
    }

    // Chuong trinh chinh
    static void Main()
    {
        Console.OutputEncoding =
            System.Text.Encoding.UTF8;

        int chon;

        do
        {
            Console.WriteLine("\n===== QUAN LY SINH VIEN VA GIANG VIEN =====");
            Console.WriteLine("1. Them sinh vien");
            Console.WriteLine("2. Them giao vien");
            Console.WriteLine("3. Xuat danh sach sinh vien");
            Console.WriteLine("4. Xuat danh sach giao vien");
            Console.WriteLine("5. So luong tung danh sach");
            Console.WriteLine("6. Xuat sinh vien thuoc khoa CNTT");
            Console.WriteLine("7. Xuat giang vien co chuyen mon Lap trinh");
            Console.WriteLine("8. Sinh vien CNTT co diem cao nhat");
            Console.WriteLine("9. Thong ke theo xep loai hoc luc");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon chuc nang: ");

            if (!int.TryParse(Console.ReadLine(), out chon))
                chon = -1;

            switch (chon)
            {
                case 1:
                    ThemSinhVien();
                    break;

                case 2:
                    ThemGiangVien();
                    break;

                case 3:
                    XuatDanhSachSV();
                    break;

                case 4:
                    XuatDanhSachGV();
                    break;

                case 5:
                    DemSoLuong();
                    break;

                case 6:
                    XuatSinhVienCNTT();
                    break;

                case 7:
                    XuatGiangVienLapTrinh();
                    break;

                case 8:
                    XuatSinhVienDiemCaoNhat();
                    break;

                case 9:
                    ThongKeHocLuc();
                    break;

                case 0:
                    Console.WriteLine("Da thoat chuong trinh!");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }

        } while (chon != 0);
    }
}
