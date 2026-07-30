using System;

namespace PayrollSystem
{
    // 1. Base Class (Parent)
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double BaseSalary { get; set; }

        // Virtual method for extension
        public virtual void DisplayPayslip()
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine("          OFFICIAL PAYSLIP          ");
            Console.WriteLine("====================================");
            Console.WriteLine($"Employee ID   : {Id}");
            Console.WriteLine($"Employee Name : {Name}");
            Console.WriteLine($"Base Salary   : INR {BaseSalary:F2}");
        }
    }

    // 2. Derived Class (Child)
    public class SalesEmployee : Employee
    {
        public double TotalSales { get; set; }
        public double CommissionRate { get; set; } // Represented as decimal (e.g., 0.10 for 10%)

        // Overriding the base method to calculate total compensation
        public override void DisplayPayslip()
        {
            // Call base method to print shared employee profile details
            base.DisplayPayslip();

            // Calculate child-specific values
            double commissionEarned = TotalSales * CommissionRate;
            double grossSalary = BaseSalary + commissionEarned;

            // Append specific sales bonus data to print layout
            Console.WriteLine($"Total Sales   : INR {TotalSales:F2}");
            Console.WriteLine($"Commission    : INR {commissionEarned:F2} ({(CommissionRate * 100)}%)");
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"GROSS PAYOUT  : INR {grossSalary:F2}");
            Console.WriteLine("====================================");
        }
    }

    // 3. Execution Driver Class
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EMPLOYEE DATA REGISTRATION SYSTEM ===");
            
            // Instantiating the child class directly
            SalesEmployee salesPerson = new SalesEmployee();

            // Capturing details from the console input stream
            Console.Write("Enter Employee ID: ");
            salesPerson.Id = int.Parse(Console.ReadLine());

            Console.Write("Enter Employee Name: ");
            salesPerson.Name = Console.ReadLine();

            Console.Write("Enter Fixed Base Salary (INR): ");
            salesPerson.BaseSalary = double.Parse(Console.ReadLine());

            Console.Write("Enter Total Sales Achieved (INR): ");
            salesPerson.TotalSales = double.Parse(Console.ReadLine());

            // Input percentage format (e.g., 10 for 10% bonus)
            Console.Write("Enter Commission Percentage (e.g., 10 for 10%): ");
            double percentInput = double.Parse(Console.ReadLine());
            salesPerson.CommissionRate = percentInput / 100.0; 

            // Execute processing and display results
            salesPerson.DisplayPayslip();

            Console.WriteLine("\nPress Enter to exit the system...");
            Console.ReadLine();
        }
    }
}

