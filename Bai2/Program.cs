
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Danh sach sinh vien
    static List<SinhVien> danhSach = new List<SinhVien>();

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

    // 1. Them sinh vien
    static void ThemSinhVien()
    {
        Console.WriteLine("\n=== THEM SINH VIEN ===");

        string maSo = NhapChuoi("Nhap ma so: ");
        string hoTen = NhapChuoi("Nhap ho ten: ");
        string khoa = NhapChuoi("Nhap khoa: ");
        double diem = NhapDiem();

        Console.Write("Nhap so dien thoai (Enter de bo qua): ");
        string? sdt = Console.ReadLine();

        // Neu de trong thi gan null
        if (string.IsNullOrWhiteSpace(sdt))
            sdt = null;
        else
            sdt = sdt.Trim();

        SinhVien sv = new SinhVien(
            maSo, hoTen, khoa, diem, sdt
        );

        danhSach.Add(sv);

        Console.WriteLine("Them sinh vien thanh cong!");
    }

    // 2. Xuat danh sach sinh vien
    static void XuatDanhSach()
    {
        Console.WriteLine("\n=== DANH SACH SINH VIEN ===");

        if (danhSach.Count == 0)
        {
            Console.WriteLine("Danh sach trong!");
            return;
        }

        foreach (SinhVien sv in danhSach)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("Ma so: " + sv.MaSo);
            Console.WriteLine("Ho ten: " + sv.HoTen);
            Console.WriteLine("Khoa: " + sv.Khoa);
            Console.WriteLine("Diem TB: " + sv.DiemTrungBinh);

            Console.WriteLine("So dien thoai: " +
                (sv.SoDienThoai ?? "Chua cap nhat"));
        }
    }

    // 3. Tim kiem sinh vien theo ho ten gan dung
    static void TimKiem()
    {
        Console.Write("\nNhap ten can tim: ");
        string ten = Console.ReadLine() ?? "";

        var ketQua = danhSach.Where(sv =>
            sv.HoTen.Contains(ten,
                StringComparison.OrdinalIgnoreCase)).ToList();

        if (ketQua.Count == 0)
        {
            Console.WriteLine("Khong tim thay sinh vien!");
            return;
        }

        Console.WriteLine("\n=== KET QUA TIM KIEM ===");

        foreach (SinhVien sv in ketQua)
        {
            Console.WriteLine(sv.MaSo + " - " +
                sv.HoTen + " - " + sv.Khoa);
        }
    }

    // 4. Loc sinh vien theo khoa
    static void LocTheoKhoa()
    {
        string khoa = NhapChuoi("\nNhap khoa can loc: ");

        var ketQua = danhSach.Where(sv =>
            sv.Khoa.Equals(khoa,
                StringComparison.OrdinalIgnoreCase)).ToList();

        if (ketQua.Count == 0)
        {
            Console.WriteLine("Khong co sinh vien thuoc khoa nay!");
            return;
        }

        foreach (SinhVien sv in ketQua)
        {
            Console.WriteLine(sv.MaSo + " - " +
                sv.HoTen + " - " + sv.Khoa);
        }
    }

    // 5. Sap xep diem trung binh giam dan
    static void SapXep()
    {
        var ketQua = danhSach
            .OrderByDescending(sv => sv.DiemTrungBinh)
            .ToList();

        Console.WriteLine("\n=== DANH SACH SAP XEP ===");

        foreach (SinhVien sv in ketQua)
        {
            Console.WriteLine(sv.HoTen +
                " - Diem: " + sv.DiemTrungBinh);
        }
    }

    // 6. Thong ke theo khoa
    static void ThongKe()
    {
        Console.WriteLine("\n=== THONG KE THEO KHOA ===");

        if (danhSach.Count == 0)
        {
            Console.WriteLine("Danh sach trong!");
            return;
        }

        var ketQua = danhSach.GroupBy(sv => sv.Khoa);

        foreach (var khoa in ketQua)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("Khoa: " + khoa.Key);

            Console.WriteLine("So luong sinh vien: "
                + khoa.Count());

            Console.WriteLine("Diem trung binh: "
                + khoa.Average(sv => sv.DiemTrungBinh)
                    .ToString("F2"));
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
            Console.WriteLine("\n===== QUAN LY SINH VIEN =====");
            Console.WriteLine("1. Them sinh vien");
            Console.WriteLine("2. Xuat danh sach sinh vien");
            Console.WriteLine("3. Tim kiem sinh vien theo ho ten");
            Console.WriteLine("4. Loc sinh vien theo khoa");
            Console.WriteLine("5. Sap xep theo diem trung binh");
            Console.WriteLine("6. Thong ke theo khoa");
            Console.WriteLine("0. Thoat");
            Console.Write("Nhap lua chon: ");

            if (!int.TryParse(Console.ReadLine(), out chon))
            {
                chon = -1;
            }

            switch (chon)
            {
                case 1:
                    ThemSinhVien();
                    break;

                case 2:
                    XuatDanhSach();
                    break;

                case 3:
                    TimKiem();
                    break;

                case 4:
                    LocTheoKhoa();
                    break;

                case 5:
                    SapXep();
                    break;

                case 6:
                    ThongKe();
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
