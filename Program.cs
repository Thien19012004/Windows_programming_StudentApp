using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.IO;
using System.Text.Json;

class Student
{
    public int Id { get; set; }      // Student ID
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    public Student(int id, string fullName, string phone, string email)
    {
        Id = id; FullName = fullName; Phone = phone; Email = email;
    }

    public void Print() => Console.WriteLine($"{Id} - {FullName} - {Phone} - {Email}");
}

class Program
{
    static List<Student> students = new List<Student>();
    static readonly string filePath = "students.json";
    static readonly Regex PhoneRegex = new Regex(@"^\d{9,11}$");
    static readonly Regex EmailRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@gmail\.com$");

    static void Main()
    {
        LoadFromFile();

        Console.WriteLine("Tip: Type 'q' at any input to cancel and return to the main menu.\n");
        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Add student");
            Console.WriteLine("2. Search by ID");
            Console.WriteLine("3. Sort by ID");
            Console.WriteLine("4. Sort by Full Name");
            Console.WriteLine("5. Edit student (except ID)");
            Console.WriteLine("6. Delete student");
            Console.WriteLine("7. Show all students");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            if (!int.TryParse(Console.ReadLine(), out int choice)) { Console.WriteLine("Invalid choice!"); continue; }

            switch (choice)
            {
                case 1: Add(); break;
                case 2: Search(); break;
                case 3: SortById(); break;
                case 4: SortByName(); break;
                case 5: Edit(); break;
                case 6: Delete(); break;
                case 7: ShowAll(); break;
                case 0: return;
                default: Console.WriteLine("Invalid choice!"); break;
            }
        }
    }

    // ===== File Handling =====
    static void SaveToFile()
    {
        string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    static void LoadFromFile()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }
    }

    // ===== Input Helpers =====
    static bool PromptIntInRange(string label, int min, int max, out int value)
    {
        while (true)
        {
            Console.Write($"{label} ({min}-{max}) [q to cancel]: ");
            var s = Console.ReadLine()?.Trim();
            if (s == "q") { value = 0; return false; }
            if (int.TryParse(s, out value) && value >= min && value <= max) return true;
            Console.WriteLine("❌ Invalid, try again!");
        }
    }

    static bool PromptRegex(string label, Regex regex, string note, out string value)
    {
        while (true)
        {
            Console.Write($"{label} ({note}) [q to cancel]: ");
            var s = Console.ReadLine()?.Trim();
            if (s == "q") { value = ""; return false; }
            if (!string.IsNullOrEmpty(s) && regex.IsMatch(s)) { value = s; return true; }
            Console.WriteLine("❌ Invalid, try again!");
        }
    }

    static bool PromptText(string label, out string value)
    {
        while (true)
        {
            Console.Write($"{label} [q to cancel]: ");
            var s = Console.ReadLine()?.Trim();
            if (s == "q") { value = ""; return false; }
            if (!string.IsNullOrEmpty(s)) { value = s; return true; }
            Console.WriteLine("❌ Cannot be empty!");
        }
    }

    // ===== Features =====
    static void Add()
    {
        int id;

        // Loop until valid & unique ID
        while (true)
        {
            if (!PromptIntInRange("Student ID", 23120000, 23120999, out id)) return;

            if (students.Any(s => s.Id == id))
            {
                Console.WriteLine("❌ This ID already exists! Enter a different one or press 'q' to cancel.");
                continue; // ask again
            }
            break; // valid and unique
        }

        if (!PromptText("Full Name", out string name)) return;
        if (!PromptRegex("Phone", PhoneRegex, "9-11 digits", out string phone)) return;
        if (!PromptRegex("Email", EmailRegex, "name@gmail.com", out string email)) return;

        students.Add(new Student(id, name, phone, email));
        SaveToFile();
        Console.WriteLine("✅ Student added successfully!");
    }


    static void Search()
    {
        if (!PromptIntInRange("Enter ID to search", 23120000, 23120999, out int id)) return;
        var st = students.FirstOrDefault(x => x.Id == id);
        if (st != null) st.Print(); else Console.WriteLine("❌ Not found!");
    }

    static void SortById() { students = students.OrderBy(x => x.Id).ToList(); SaveToFile(); Console.WriteLine("✅ Sorted by ID"); }
    static void SortByName() { students = students.OrderBy(x => x.FullName).ToList(); SaveToFile(); Console.WriteLine("✅ Sorted by Name"); }

    static void Edit()
    {
        if (!PromptIntInRange("Enter current Student ID to edit", 23120000, 23120999, out int id)) return;
        var st = students.FirstOrDefault(x => x.Id == id);
        if (st == null) { Console.WriteLine("❌ Not found!"); return; }

        // Ask if user wants to change ID
        Console.Write("Do you want to change the Student ID? (y/n): ");
        var ans = Console.ReadLine()?.Trim().ToLower();

        if (ans == "y")
        {
            if (!PromptIntInRange("Enter new Student ID", 23120000, 23120999, out int newId)) return;

            if (students.Any(s => s.Id == newId && s != st))
            {
                Console.WriteLine("❌ This ID already exists! Cannot change.");
                return;
            }
            st.Id = newId;
        }

        if (!PromptText("New Full Name", out string name)) return;
        if (!PromptRegex("New Phone", PhoneRegex, "9-11 digits", out string phone)) return;
        if (!PromptRegex("New Email", EmailRegex, "name@gmail.com", out string email)) return;

        st.FullName = name;
        st.Phone = phone;
        st.Email = email;

        SaveToFile();
        Console.WriteLine("✅ Student updated successfully!");
    }


    static void Delete()
    {
        if (!PromptIntInRange("Enter ID to delete", 23120000, 23120999, out int id)) return;
        var st = students.FirstOrDefault(x => x.Id == id);
        if (st == null) { Console.WriteLine("❌ Not found!"); return; }

        students.Remove(st);
        SaveToFile();
        Console.WriteLine("✅ Deleted!");
    }

    static void ShowAll()
    {
        if (!students.Any()) { Console.WriteLine("No students in the list."); return; }
        Console.WriteLine("\n--- Student List ---");
        foreach (var st in students) st.Print();
    }
}
