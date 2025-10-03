using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.IO;
using System.Text.Json;

class SinhVien
{
    public int MSSV { get; set; }
    public string HoTen { get; set; }
    public string Tel { get; set; }
    public string Mail { get; set; }

    public SinhVien(int mssv, string hoTen, string tel, string mail)
    {
        MSSV = mssv; HoTen = hoTen; Tel = tel; Mail = mail;
    }

    public void Xuat() => Console.WriteLine($"{MSSV} - {HoTen} - {Tel} - {Mail}");
}

class Program
{
    static List<SinhVien> danhSach = new List<SinhVien>();
    static readonly string filePath = "sinhvien.json";
    static readonly Regex TelRegex = new Regex(@"^\d{9,11}$");
    static readonly Regex MailRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@gmail\.com$");

    static void Main()
    {
        // Đọc file khi bắt đầu
        LoadFromFile();

        Console.WriteLine("Mẹo: Gõ 'q' để hủy và quay về MENU.\n");
        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Tìm kiếm theo MSSV");
            Console.WriteLine("3. Sắp xếp theo MSSV");
            Console.WriteLine("4. Sắp xếp theo Họ Tên");
            Console.WriteLine("5. Sửa thông tin sinh viên");
            Console.WriteLine("6. Xóa sinh viên");
            Console.WriteLine("7. Xuất danh sách");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");

            if (!int.TryParse(Console.ReadLine(), out int chon)) { Console.WriteLine("Chọn không hợp lệ!"); continue; }

            switch (chon)
            {
                case 1: Them(); break;
                case 2: Tim(); break;
                case 3: SapXepMSSV(); break;
                case 4: SapXepHoTen(); break;
                case 5: Sua(); break;
                case 6: Xoa(); break;
                case 7: XuatDS(); break;
                case 0: return;
                default: Console.WriteLine("Chọn không hợp lệ!"); break;
            }
        }
    }

    // ====== Lưu / Đọc file ======
    static void SaveToFile()
    {
        string json = JsonSerializer.Serialize(danhSach, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    static void LoadFromFile()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            danhSach = JsonSerializer.Deserialize<List<SinhVien>>(json) ?? new List<SinhVien>();
        }
    }

    // ====== Hàm nhập liệu có kiểm tra ======
    static bool TryPromptIntInRange(string label, int min, int max, out int value)
    {
        while (true)
        {
            Console.Write($"{label} ({min}-{max}) [q để hủy]: ");
            var s = Console.ReadLine()?.Trim();
            if (s == "q") { value = 0; return false; }
            if (int.TryParse(s, out value) && value >= min && value <= max) return true;
            Console.WriteLine("❌ Không hợp lệ, nhập lại!");
        }
    }

    static bool TryPromptRegex(string label, Regex regex, string note, out string value)
    {
        while (true)
        {
            Console.Write($"{label} ({note}) [q để hủy]: ");
            var s = Console.ReadLine()?.Trim();
            if (s == "q") { value = ""; return false; }
            if (!string.IsNullOrEmpty(s) && regex.IsMatch(s)) { value = s; return true; }
            Console.WriteLine("❌ Không hợp lệ, nhập lại!");
        }
    }

    static bool TryPromptText(string label, out string value)
    {
        while (true)
        {
            Console.Write($"{label} [q để hủy]: ");
            var s = Console.ReadLine()?.Trim();
            if (s == "q") { value = ""; return false; }
            if (!string.IsNullOrEmpty(s)) { value = s; return true; }
            Console.WriteLine("❌ Không hợp lệ!");
        }
    }

    // ====== Chức năng ======
    static void Them()
    {
        if (!TryPromptIntInRange("MSSV", 23120000, 23120999, out int mssv)) return;
        if (danhSach.Any(sv => sv.MSSV == mssv)) { Console.WriteLine("❌ MSSV đã tồn tại!"); return; }

        if (!TryPromptText("Họ tên", out string hoTen)) return;
        if (!TryPromptRegex("SĐT", TelRegex, "9-11 chữ số", out string tel)) return;
        if (!TryPromptRegex("Email", MailRegex, "name@gmail.com", out string mail)) return;

        danhSach.Add(new SinhVien(mssv, hoTen, tel, mail));
        SaveToFile();
        Console.WriteLine("✅ Thêm thành công!");
    }

    static void Tim()
    {
        if (!TryPromptIntInRange("Nhập MSSV cần tìm", 23120000, 23120999, out int mssv)) return;
        var sv = danhSach.FirstOrDefault(x => x.MSSV == mssv);
        if (sv != null) sv.Xuat(); else Console.WriteLine("❌ Không tìm thấy!");
    }

    static void SapXepMSSV() { danhSach = danhSach.OrderBy(x => x.MSSV).ToList(); SaveToFile(); Console.WriteLine("✅ Đã sắp xếp MSSV"); }
    static void SapXepHoTen() { danhSach = danhSach.OrderBy(x => x.HoTen).ToList(); SaveToFile(); Console.WriteLine("✅ Đã sắp xếp Họ tên"); }

    static void Sua()
    {
        if (!TryPromptIntInRange("Nhập MSSV cần sửa", 23120000, 23120999, out int mssv)) return;
        var sv = danhSach.FirstOrDefault(x => x.MSSV == mssv);
        if (sv == null) { Console.WriteLine("❌ Không tìm thấy!"); return; }

        if (!TryPromptText("Tên mới", out string ten)) return;
        if (!TryPromptRegex("SĐT mới", TelRegex, "9-11 chữ số", out string tel)) return;
        if (!TryPromptRegex("Email mới", MailRegex, "name@gmail.com", out string mail)) return;

        sv.HoTen = ten; sv.Tel = tel; sv.Mail = mail;
        SaveToFile();
        Console.WriteLine("✅ Đã cập nhật!");
    }

    static void Xoa()
    {
        if (!TryPromptIntInRange("Nhập MSSV cần xóa", 23120000, 23120999, out int mssv)) return;
        var sv = danhSach.FirstOrDefault(x => x.MSSV == mssv);
        if (sv == null) { Console.WriteLine("❌ Không tìm thấy!"); return; }

        danhSach.Remove(sv);
        SaveToFile();
        Console.WriteLine("✅ Đã xóa!");
    }

    static void XuatDS()
    {
        if (!danhSach.Any()) { Console.WriteLine("Danh sách trống."); return; }
        Console.WriteLine("\n--- Danh sách sinh viên ---");
        foreach (var sv in danhSach) sv.Xuat();
    }
}
