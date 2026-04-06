using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EmployeeTimeTracking
{
    public abstract class TimeCalculator
    {
        public abstract double CalculateTotalHours(DateTime timeIn, DateTime timeOut);
        public abstract string GenerateNote(double totalHours);
    }

    public class WorkHourCalculator : TimeCalculator
    {
        public override double CalculateTotalHours(DateTime timeIn, DateTime timeOut)
        {
            TimeSpan duration = timeOut - timeIn;
            return duration.TotalHours;
        }

        public override string GenerateNote(double totalHours)
        {
            if (totalHours == 9.0)
                return string.Empty;

            if (totalHours < 9.0)
            {
                double hoursLeft = 9.0 - totalHours;
                return $"Early Out. Hours left: {Math.Round(hoursLeft, 1)} hours";
            }
            else
            {
                double overtimeHours = totalHours - 9.0;
                return $"Overtime. Hours extended: {Math.Round(overtimeHours, 1)} hours";
            }
        }
    }

    // Employee class using encapsulation
    public class Employee
    {
        public string EmployeeNumber { get; private set; }
        public string EmployeeName { get; private set; }
        public string OfficeLocation { get; private set; }
        public DateTime TimeIn { get; private set; }
        public DateTime? TimeOut { get; private set; }
        public double? TotalHours { get; private set; }
        public string Note { get; private set; }

        private readonly TimeCalculator _calculator = new WorkHourCalculator();

        public Employee(string empNumber, string name, string location, DateTime timeIn)
        {
            EmployeeNumber = empNumber;
            EmployeeName = name;
            OfficeLocation = location;
            TimeIn = timeIn;
        }

        public void ClockOut(DateTime timeOut)
        {
            TimeOut = timeOut;
            TotalHours = _calculator.CalculateTotalHours(TimeIn, timeOut);
            Note = _calculator.GenerateNote(TotalHours.Value);
        }

        public string GetFormattedTime(DateTime time)
        {
            return time.ToString("MM/dd/yy hh:mm:ss tt", CultureInfo.InvariantCulture);
        }

        //time in
        public void DisplayClockIn()
        {
    
            Console.WriteLine($"Employee Number: {EmployeeNumber}");
            Console.WriteLine($"Office Location: {OfficeLocation}");
            Console.WriteLine($"Clock-In Date: {GetFormattedTime(TimeIn).Split(' ')[0]}");
            Console.WriteLine($"Clock-In Time: {GetFormattedTime(TimeIn).Split(' ')[1]}");
            Console.WriteLine(); 
            Console.WriteLine("Employee Log:");
            Console.WriteLine($"- Name: {EmployeeName}");
            Console.WriteLine($"- Location: {OfficeLocation}");
            Console.WriteLine($"- Time-In: {GetFormattedTime(TimeIn)}");
        }

        // time out
        public void DisplayClockOut()
        {
    
            Console.WriteLine($"Employee Number: {EmployeeNumber}");
            Console.WriteLine($"Office Location: {OfficeLocation}");
            Console.WriteLine($"Clock-In Date: {GetFormattedTime(TimeIn).Split(' ')[0]}");
            Console.WriteLine($"Clock-In Time: {GetFormattedTime(TimeIn).Split(' ')[1]}");
            Console.WriteLine();
            Console.WriteLine("Employee Log:");
            Console.WriteLine($"- Name: {EmployeeName}");
            Console.WriteLine($"- Location: {OfficeLocation}");
            Console.WriteLine($"- Time-In: {GetFormattedTime(TimeIn)}");
            Console.WriteLine($"- Time-Ou: {GetFormattedTime(TimeOut.Value)}");
        }
    }

    // timezone conversions
    public static class TimeZoneManager
    {
        private static readonly Dictionary<string, string> LocationTimeZones = new()
        {
            { "Philippines", "Philippine Standard Time" },
            { "United States", "Eastern Standard Time" },
            { "India", "India Standard Time" }
        };

        public static DateTime GetLocalTime(string location)
        {
            if (!LocationTimeZones.TryGetValue(location, out string timeZoneId))
                throw new ArgumentException("Invalid office location");

            TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        }
    }

    class Program
    {
        private static readonly Dictionary<string, Employee> EmployeeRecords = new();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Employee Time Tracking System ===");
            
            while (true)
            {
                Console.WriteLine("\n1. Clock In");
                Console.WriteLine("2. Clock Out");
                Console.WriteLine("3. View All Records");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        ClockIn();
                        break;
                    case "2":
                        ClockOut();
                        break;
                    case "3":
                        ViewRecords();
                        break;
                    case "4":
                        Console.WriteLine("Thank you for using the system!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        static void ClockIn()
        {
            Console.Write("Enter Employee Number: ");
            string empNumber = Console.ReadLine()?.Trim();

            if (EmployeeRecords.ContainsKey(empNumber))
            {
                Console.WriteLine("Employee already clocked in!");
                return;
            }

            Console.WriteLine("Office Locations: Philippines, United States, India");
            Console.Write("Enter Office Location: ");
            string location = Console.ReadLine()?.Trim();

            if (!new[] { "Philippines", "United States", "India" }.Contains(location))
            {
                Console.WriteLine("Invalid location! Must be: Philippines, United States, or India");
                return;
            }

            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine()?.Trim();

            try
            {
                DateTime localTime = TimeZoneManager.GetLocalTime(location);
                Employee employee = new(empNumber, name, location, localTime);
                EmployeeRecords[empNumber] = employee;

                Console.WriteLine();
                employee.DisplayClockIn();
                Console.WriteLine($"\n✅ Successfully clocked in at {employee.GetFormattedTime(localTime)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ClockOut()
        {
            Console.Write("Enter Employee Number: ");
            string empNumber = Console.ReadLine()?.Trim();

            if (!EmployeeRecords.TryGetValue(empNumber, out Employee employee))
            {
                Console.WriteLine("Employee not found or not clocked in!");
                return;
            }

            try
            {
                DateTime localTime = TimeZoneManager.GetLocalTime(employee.OfficeLocation);
                employee.ClockOut(localTime);

                Console.WriteLine();
                employee.DisplayClockOut();
                
                if (!string.IsNullOrEmpty(employee.Note))
                {
                    Console.WriteLine($"- Note: {employee.Note}");
                }

                Console.WriteLine($"\n✅ Successfully clocked out. Total hours: {Math.Round(employee.TotalHours.Value, 1)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ViewRecords()
        {
            if (!EmployeeRecords.Any())
            {
                Console.WriteLine("No records found.");
                return;
            }

            Console.WriteLine("\n=== All Employee Records ===");
            foreach (var kvp in EmployeeRecords)
            {
                Employee emp = kvp.Value;
                Console.WriteLine($"\nEmployee: {emp.EmployeeNumber}");
                Console.WriteLine($"Name: {emp.EmployeeName}");
                Console.WriteLine($"Location: {emp.OfficeLocation}");
                Console.WriteLine($"Time In: {emp.GetFormattedTime(emp.TimeIn)}");
                if (emp.TimeOut.HasValue)
                {
                    Console.WriteLine($"Time Out: {emp.GetFormattedTime(emp.TimeOut.Value)}");
                    Console.WriteLine($"Total Hours: {Math.Round(emp.TotalHours.Value, 1)}");
                    if (!string.IsNullOrEmpty(emp.Note))
                        Console.WriteLine($"Note: {emp.Note}");
                }
                else
                {
                    Console.WriteLine("Status: Still clocked in");
                }
                Console.WriteLine(new string('-', 50));
            }
        }
    }
}