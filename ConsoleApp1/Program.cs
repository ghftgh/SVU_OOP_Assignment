using System;
using System.Collections.Generic;

namespace LibraryManagementSystem
{
    // ==========================================
    // 1. التجريد (Abstraction)
    // ==========================================

    // إنشاء واجهة (Interface) تحتوي على عمليات مجردة أساسية
    public interface ILibraryOperations
    {
        void DisplayDetails();
        double CalculatePenalty(int daysLate);
    }

    // إنشاء فئة مجردة (Abstract Class) تطبق الواجهة
    public abstract class LibraryItem : ILibraryOperations
    {
        // 3. التغليف (Encapsulation)
        // جميع الحقول خاصة (Private)
        private string _id;
        private string _title;
        private double _basePrice;

        // استخدام الخصائص (Properties) للتحكم بالوصول
        // المعرف الفريد لا يمكن تعديله بعد الإنشاء (ReadOnly بعد الـ Constructor)
        public string Id { get { return _id; } }

        public string Title
        {
            get => _title;
            set { if (!string.IsNullOrEmpty(value)) _title = value; }
        }

        public double BasePrice { get => _basePrice; set => _basePrice = value; }

        // خاصية ساكنة (Static Property) لحساب عدد العناصر الإجمالي (المطلب 5)
        public static int TotalItemsCreated { get; private set; }

        protected LibraryItem(string id, string title, double price)
        {
            _id = id;
            _title = title;
            _basePrice = price;
            TotalItemsCreated++; // زيادة العداد الساكن عند كل إنشاء كائن
        }

        // دالة مجردة واحدة على الأقل (المطلب 1)
        public abstract void DisplayDetails();

        // دالة افتراضية لحساب الغرامة
        public virtual double CalculatePenalty(int daysLate) => daysLate * 0.5;
    }

    // =========================================================
    // 2. الوراثة وتعدد الأشكال (Inheritance & Polymorphism)
    // =========================================================

    // الفئة الفرعية الأولى
    public class Book : LibraryItem
    {
        public string Author { get; set; }
        public Book(string id, string title, string author) : base(id, title, 20) { Author = author; }

        // إعادة تعريف الدالة (Override) بطريقة خاصة
        public override void DisplayDetails() => Console.WriteLine($"[Book] ID: {Id}, Title: {Title}, Author: {Author}");
        public override double CalculatePenalty(int daysLate) => daysLate * 1.5;
    }

    // الفئة الفرعية الثانية
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public Magazine(string id, string title, int issue) : base(id, title, 10) { IssueNumber = issue; }

        public override void DisplayDetails() => Console.WriteLine($"[Magazine] ID: {Id}, Title: {Title}, Issue: #{IssueNumber}");
        // يستخدم حساب الغرامة الافتراضي من الفئة الأب
    }

    // الفئة الفرعية الثالثة
    public class DVD : LibraryItem
    {
        public int DurationMinutes { get; set; }
        public DVD(string id, string title, int duration) : base(id, title, 50) { DurationMinutes = duration; }

        public override void DisplayDetails() => Console.WriteLine($"[DVD] ID: {Id}, Title: {Title}, Duration: {DurationMinutes} mins");
        public override double CalculatePenalty(int daysLate) => daysLate * 3.0;
    }

    // ==========================================
    // 4. التفويض والأحداث (Delegates & Events)
    // ==========================================

    public delegate void LibraryActionHandler(string message); // تعريف التفويض

    public class LibraryRegistry
    {
        private List<LibraryItem> _items = new List<LibraryItem>(); // قائمة لإظهار تعدد الأشكال
        public event LibraryActionHandler OnItemAdded; // تعريف الحدث

        public void AddItem(LibraryItem item)
        {
            _items.Add(item);
            // إطلاق الحدث عند تحقق الشرط (إضافة عنصر)
            OnItemAdded?.Invoke($"NOTIFICATION: '{item.Title}' has been added to the library registry.");
        }

        public void ProcessAllItems()
        {
            Console.WriteLine("\n--- Processing Library Inventory (Polymorphism) ---");
            foreach (var item in _items)
            {
                item.DisplayDetails(); // تعدد الأشكال هنا
                Console.WriteLine($"Penalty for 5 days late: {item.CalculatePenalty(5)}$");
            }
        }
    }

    // ==========================================
    // 5. الفئات الساكنة (Static Classes)
    // ==========================================

    public static class LibraryValidator
    {
        // دالة ساكنة للتحقق من صحة البيانات
        public static bool IsValidCode(string code)
        {
            return !string.IsNullOrEmpty(code) && code.Length >= 3;
        }
    }

    // ==========================================
    // نقطة تشغيل البرنامج
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            LibraryRegistry myLibrary = new LibraryRegistry();

            // الاشتراك في الحدث
            myLibrary.OnItemAdded += (msg) => {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(msg);
                Console.ResetColor();
            };

            // استخدام الفئة الساكنة للتحقق قبل الإضافة
            if (LibraryValidator.IsValidCode("B01"))
            {
                myLibrary.AddItem(new Book("B01", "C# Deep Dive", "Expert Author"));
            }

            myLibrary.AddItem(new Magazine("M99", "Tech Trends", 2024));
            myLibrary.AddItem(new DVD("D55", "Object Oriented Design", 150));

            // إظهار تعدد الأشكال عند المعالجة
            myLibrary.ProcessAllItems();

            // إظهار قيمة الخاصية الساكنة
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine($"Total Items Created in System: {LibraryItem.TotalItemsCreated}");
            Console.WriteLine("-------------------------------------------");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}