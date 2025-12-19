using System;

    internal class StudentService
    {
        private const double Gpa = 3.97;
        private const decimal TuitionFee = 2500m;
        private readonly string StudentName = "นายนิวัตร ชัย";
        private readonly string Major = "คอมพิวเตอร์ธุรกิจ";
        private readonly string StudentId = "6621265";

        public void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== ศูนย์บริการนักศึกษา” (Student Service Center) ===");
            Console.WriteLine("1. เกรดเฉลี่ย (GPA)");
            Console.WriteLine("2. ค่าเทอม (Tuition Fee)");
            Console.WriteLine("3. ข้อมูลนักศึกษา (Student Info)");
            Console.WriteLine("4. ออกจากระบบ (Exit)");
            Console.Write("เลือกเมนู (1-4): ");
        }

        public bool ProcessMenu(int menu)
        {
            switch (menu)
            {
                case 1:
                    ShowGPA();
                    break;
                case 2:
                    ShowTuitionFee();
                    break;
                case 3:
                    ShowStudentInfo();
                    break;
                case 4:
                    Console.WriteLine("กำลังออกจากระบบ...");
                    return false;
                default:
                    Console.WriteLine("เมนูไม่ถูกต้อง กรุณาเลือกตัวเลขระหว่าง 1 ถึง 4.");
                    break;
            }

            return true;
        }

        public void ShowGPA()
        {
            Console.WriteLine($"\nเกรดเฉลี่ย (GPA): {Gpa:F2}");
        }

        public void ShowTuitionFee()
        {
            Console.WriteLine($"\nค่าเทอม: {TuitionFee:C0}");
        }

        public void ShowStudentInfo()
        {
            Console.WriteLine();
            Console.WriteLine($"ชื่อ: {StudentName}");
            Console.WriteLine($"สาขา: {Major}");
            Console.WriteLine($"รหัสนักศึกษา: {StudentId}");
        }
    }

    internal static class MainProgram
    {
        private static void Main()
        {
            var service = new StudentService();
            bool running = true;

            while (running)
            {
                service.ShowMenu();
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int menu))
                {
                    Console.WriteLine("กรุณากรอกตัวเลขที่ถูกต้อง (1-4).");
                    continue;
                }

                running = service.ProcessMenu(menu);
            }
        }
    }

