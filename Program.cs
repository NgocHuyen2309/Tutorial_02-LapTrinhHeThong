using System;
using System.Diagnostics;       // Dùng cho Question 2 (Đo thời gian)
using System.Runtime.InteropServices; // Dùng cho Question 5 (Gọi API Windows)
using System.IO;                // Dùng để kiểm tra file

namespace Tutorial02_Unified
{
    // --- KHAI BÁO DỮ LIỆU DÙNG CHUNG ---
    
    // 1. Struct (Value Type) - Dùng cho Q1, Q2
    public struct PointStruct
    {
        public int X;
        public int Y;
        public PointStruct(int x, int y) { X = x; Y = y; }
    }

    // 2. Class (Reference Type) - Dùng cho Q1, Q2
    public class PointClass
    {
        public int X;
        public int Y;
        public PointClass(int x, int y) { X = x; Y = y; }
    }

    class Program
    {
        // Khai báo hàm API Windows (gdi32.dll) để cài font cho Question 5
        [DllImport("gdi32.dll", EntryPoint = "AddFontResourceW", SetLastError = true)]
        public static extern int AddFontResource([In][MarshalAs(UnmanagedType.LPWStr)] string lpFileName);

        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== BÀI TẬP LẬP TRÌNH HỆ THỐNG - TUTORIAL 02 ===");
                Console.WriteLine("1. Chạy Question 1: Value vs Reference Types");
                Console.WriteLine("2. Chạy Question 2: Benchmark Memory & Speed");
                Console.WriteLine("5. Chạy Question 5: Membership Card (System API)");
                Console.WriteLine("0. Thoát");
                Console.Write(">> Chọn bài (nhập số): ");
                
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": RunQuestion1(); break;
                    case "2": RunQuestion2(); break;
                    case "5": RunQuestion5(); break;
                    case "0": return;
                    default: Console.WriteLine("Vui lòng chọn lại!"); break;
                }

                Console.WriteLine("\nẤn phím bất kỳ để quay lại menu...");
                Console.ReadKey();
            }
        }

        // ---------------------------------------------------------
        // QUESTION 1: HIỂU VỀ VALUE TYPE VÀ REFERENCE TYPE
        // ---------------------------------------------------------
        static void RunQuestion1()
        {
            Console.WriteLine("--- QUESTION 1: VALUE TYPE VS REFERENCE TYPE ---");

            // 1. Test Struct (Value Type)
            Console.WriteLine("[TEST STRUCT]");
            PointStruct p1 = new PointStruct(10, 10);
            PointStruct p2 = p1; // Copy giá trị (tạo bản sao mới)
            p2.X = 999;          // Sửa bản sao

            Console.WriteLine($"   Gốc (p1): ({p1.X}, {p1.Y})");
            Console.WriteLine($"   Sao (p2): ({p2.X}, {p2.Y})");
            Console.WriteLine("=> Kết luận: Struct là Value Type. Copy tạo ra bản sao độc lập. Sửa p2 KHÔNG ảnh hưởng p1.\n");

            // 2. Test Class (Reference Type)
            Console.WriteLine("[TEST CLASS]");
            PointClass c1 = new PointClass(20, 20);
            PointClass c2 = c1; // Copy tham chiếu (cùng trỏ 1 nơi)
            c2.X = 999;         // Sửa tham chiếu

            Console.WriteLine($"   Gốc (c1): ({c1.X}, {c1.Y})");
            Console.WriteLine($"   Sao (c2): ({c2.X}, {c2.Y})");
            Console.WriteLine("=> Kết luận: Class là Reference Type. Copy chỉ sao chép địa chỉ. Sửa c2 LÀM THAY ĐỔI c1.");
        }

        // ---------------------------------------------------------
        // QUESTION 2: ĐO HIỆU NĂNG (BENCHMARK)
        // ---------------------------------------------------------
        static void RunQuestion2()
        {
            Console.WriteLine("--- QUESTION 2: BENCHMARK MEMORY & SPEED ---");
            const int COUNT = 1_000_000; // 1 triệu phần tử
            Console.WriteLine($"Đang khởi tạo và đo đạc với {COUNT} phần tử. Vui lòng đợi...");

            // --- ĐO CLASS (HEAP) ---
            GC.Collect(); // Dọn rác trước khi đo
            long startMem = GC.GetTotalMemory(true);
            
            PointClass[] classArray = new PointClass[COUNT];
            for (int i = 0; i < COUNT; i++) classArray[i] = new PointClass(i, i);

            long endMem = GC.GetTotalMemory(true);
            long classMem = (endMem - startMem);

            Stopwatch sw = Stopwatch.StartNew();
            long sumClass = 0;
            for (int i = 0; i < COUNT; i++) sumClass += classArray[i].X;
            sw.Stop();
            long classTime = sw.ElapsedMilliseconds;

            Console.WriteLine($"\n1. Mảng CLASS (Reference Type):");
            Console.WriteLine($"   - Bộ nhớ tiêu thụ: {classMem / 1024 / 1024} MB");
            Console.WriteLine($"   - Thời gian truy cập: {classTime} ms");

            // --- ĐO STRUCT (STACK/FLAT ARRAY) ---
            classArray = null; // Xóa mảng class
            GC.Collect();      // Ép dọn rác ngay lập tức
            startMem = GC.GetTotalMemory(true);

            PointStruct[] structArray = new PointStruct[COUNT];
            for (int i = 0; i < COUNT; i++) { structArray[i].X = i; structArray[i].Y = i; }

            endMem = GC.GetTotalMemory(true);
            long structMem = (endMem - startMem);

            sw.Restart();
            long sumStruct = 0;
            for (int i = 0; i < COUNT; i++) sumStruct += structArray[i].X;
            sw.Stop();
            long structTime = sw.ElapsedMilliseconds;

            Console.WriteLine($"\n2. Mảng STRUCT (Value Type):");
            Console.WriteLine($"   - Bộ nhớ tiêu thụ: {structMem / 1024 / 1024} MB");
            Console.WriteLine($"   - Thời gian truy cập: {structTime} ms");

            Console.WriteLine("\n=> KẾT LUẬN: Struct tốn ít RAM hơn và truy cập nhanh hơn do dữ liệu nằm liền kề (locality).");
        }

        // ---------------------------------------------------------
        // QUESTION 5: GỌI API HỆ THỐNG & IN THẺ
        // ---------------------------------------------------------
        static void RunQuestion5()
        {
            Console.WriteLine("--- QUESTION 5: MEMBERSHIP CARD & SYSTEM API ---");

            // Phần 1: Giả lập cài Font bằng API Windows
            // Lưu ý: Bạn cần có file font thật (ví dụ 'arial.ttf') để test tính năng này.
            // Ở đây mình để tên file giả định để demo logic code.
            string fontFile = "MyBarcodeFont.ttf"; 
            string fontPath = Path.Combine(Environment.CurrentDirectory, fontFile);

            if (File.Exists(fontPath))
            {
                int result = AddFontResource(fontPath);
                if (result > 0) Console.WriteLine($"[SYSTEM] Đã cài font '{fontFile}' thành công qua API gdi32.dll.");
                else Console.WriteLine("[SYSTEM] Cài font thất bại (Cần quyền Admin).");
            }
            else
            {
                Console.WriteLine($"[INFO] Không tìm thấy file font '{fontFile}'. Sử dụng font mặc định hệ thống.");
            }

            // Phần 2: In thẻ
            PrintCard("NGUYEN VAN A", "SV2026-CODE", "VIP MEMBER");
        }

        static void PrintCard(string name, string id, string level)
        {
            Console.WriteLine("\n-------------------------------------");
            Console.WriteLine("|       HỆ THỐNG THẺ THÀNH VIÊN     |");
            Console.WriteLine("|                                   |");
            Console.WriteLine($"|  Họ Tên:   {name,-22} |");
            Console.WriteLine($"|  Mã Số:    {id,-22} |");
            Console.WriteLine($"|  Hạng:     {level,-22} |");
            Console.WriteLine("|                                   |");
            Console.WriteLine("|  [|||||||| BARCODE ||||||||]      |");
            Console.WriteLine("-------------------------------------");
        }
    }
}