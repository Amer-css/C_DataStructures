using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures_List
{
    // Data Structure: List (Dynamic Array)
    // Topics Covered: List<T>, Lambda Expressions, RemoveAll(), ForEach(), Logical Operators
    public class Program
    {
        public static void Main(string[] args)
        {

            //  Exercise 1: System Device Status Filtering
            Console.WriteLine("--- Exercise 1: Device Status Filtering ---");

            List<string> deviceStatus = new List<string> { "Online", "Offline", "Maintenance", "Unknown", "Online" };

            // Task: Remove all devices with "Online" status
            deviceStatus.RemoveAll(status => status == "Online");

            // Task: Display the remaining items with an "Alert: " prefix using ForEach
            deviceStatus.ForEach(status => Console.WriteLine($"Alert: {status}"));

            Console.WriteLine("\n-------------------------------------------");


            // Exercise 2: Image Files Filtering (Overcoming the Logical Trap)
            Console.WriteLine("--- Exercise 2: Image Files Filtering (Logical Trap) ---");

            List<string> files = new List<string> { "report.pdf", "image1.jpg", "data.xlsx", "image2.png", "virus.exe" };

            // Logic: Remove the file ONLY if it does NOT end with ".jpg" AND does NOT end with ".png"
            // Using && ensures that valid image extensions are preserved.
            files.RemoveAll(file => !file.EndsWith(".jpg") && !file.EndsWith(".png"));

            // Display the filtered valid image files
            files.ForEach(file => Console.WriteLine($"Valid Image File: {file}"));

            Console.WriteLine("\n-------------------------------------------");


            //  Exercise 3: IT Department Payroll Management
            Console.WriteLine("--- Exercise 3: IT Payroll Management ---");

            List<int> salaries = new List<int> { 4500, 7000, 3200, 12000, 5000, 2800 };

            // Task: Remove salaries lower than 3000 OR higher than 10000
            salaries.RemoveAll(salary => salary < 3000 || salary > 10000);

            // Task: Display remaining salaries after adding a 500 SAR IT allowance inside ForEach
            salaries.ForEach(salary => Console.WriteLine($"Salary after IT Allowance: {salary + 500} SAR"));

            Console.WriteLine("\n===========================================");
            Console.ReadLine(); // Keeps the console screen open during local debugging
        }
    }
}
