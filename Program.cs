using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EmployeeTimeRecordSystem
{
    public abstract class HourCalculator
    {
        public abstract double CalculateHours(DateTime timeIn, DateTime timeOut);

        public string GenerateNote(double hours)
        {
            const int StandardHours = 9;
            if (hours == StandardHours) return "";

            if (hours < StandardHours)
                return $"Early Out. Hours left: {Math.Round(StandardHours - hours, 2)} hours";

            return $"Overtime. Hours extended: {Math.Round(hours - StandardHours, 2)} hours";
        }
    }

    public class WorkHourCalculator : HourCalculator
    {
        public override double CalculateHours(DateTime timeIn, DateTime timeOut)
        {
            TimeSpan duration = timeOut - timeIn;
            return Math.Round(duration.TotalHours, 2);
        }
    }

    public class EmployeeRecord
    {
        public string EmployeeNumber { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        public string OfficeLocation { get; set; } = "";
        public DateTime TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }
        public double TotalHours { get; set; }
        public string Note { get; set; } = "";

        public override string ToString()
        {
            return $"Name: {EmployeeName}\nLocation: {OfficeLocation}\nTime-In: {TimeIn:MM/dd/yy hh:mm:ss tt}";
        }
    }

    class Program
    {
        static Dictionary<string, EmployeeRecord> EmployeeTimeinTimeOutRecord = new Dictionary<string, EmployeeRecord>();

        static void Main(string[] args)
        {
            Console.Write("Employee Number: ");
            string empNum = Console.ReadLine() ?? "";

            Console.Write("Employee Name: ");
            string empName = Console.ReadLine() ?? "";

            string location = "";
            while (true)
            {
                Console.WriteLine("Which office are you located?");
                Console.WriteLine("Philippines, United States, or India");
                location = Console.ReadLine() ?? "";

                if (location.Equals("Philippines", StringComparison.OrdinalIgnoreCase) ||
                    location.Equals("United States", StringComparison.OrdinalIgnoreCase) ||
                    location.Equals("India", StringComparison.OrdinalIgnoreCase))
                    break;

                Console.WriteLine("Invalid Location. Please try again.");
            }

            DateTime timeIn = GetTimeZoneAdjustedTime(location);

            EmployeeRecord record = new EmployeeRecord
            {
                EmployeeNumber = empNum,
                EmployeeName = empName,
                OfficeLocation = location,
                TimeIn = timeIn
            };

            EmployeeTimeinTimeOutRecord[empNum] = record;

            Console.WriteLine("\nTime In Recorded");
            Console.WriteLine($"Date: {record.TimeIn:MM/dd/yy}");
            Console.WriteLine($"Time: {record.TimeIn:hh:mm: tt}");

            Console.WriteLine("\nPress Enter to record Time Out...");
            Console.ReadLine();

            DateTime timeOut = GetTimeZoneAdjustedTime(location);
            record.TimeOut = timeOut;

            WorkHourCalculator calc = new WorkHourCalculator();
            record.TotalHours = calc.CalculateHours(record.TimeIn, record.TimeOut.Value);
            record.Note = calc.GenerateNote(record.TotalHours);

            Console.WriteLine("\nTime Out Recorded");
            Console.WriteLine($"Date: {record.TimeOut:MM/dd/yy}");
            Console.WriteLine($"Time: {record.TimeOut:hh:mm:ss tt}");

            Console.WriteLine("\n=== Employee Time-in/Time-out Record ===");
            foreach (var item in EmployeeTimeinTimeOutRecord)
            {
                var r = item.Value;
                Console.WriteLine($"Employee: {r.EmployeeNumber} - {r.EmployeeName}");
                Console.WriteLine($"Office Location: {r.OfficeLocation}");
                Console.WriteLine($"Time In: {r.TimeIn:MM/dd/yy hh:mm:ss tt}");
                Console.WriteLine($"Time Out: {r.TimeOut:MM/dd/yy hh:mm:ss tt}");
                Console.WriteLine($"Total Hours: {r.TotalHours}");
                Console.WriteLine($"Note: {r.Note}");
                Console.WriteLine("---------------------------------------");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static DateTime GetTimeZoneAdjustedTime(string location)
        {
            DateTime utcNow = DateTime.UtcNow;
            string zoneId;

            bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

            if (isWindows)
            {
                zoneId = location switch
                {
                    "Philippines" => "Singapore Standard Time",
                    "United States" => "Eastern Standard Time",
                    "India" => "India Standard Time",
                    _ => "UTC"
                };
            }
            else
            {
                zoneId = location switch
                {
                    "Philippines" => "Asia/Manila",
                    "United States" => "America/New_York",
                    "India" => "Asia/Kolkata",
                    _ => "Etc/UTC"
                };
            }

            try
            {
                TimeZoneInfo targetZone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
                return TimeZoneInfo.ConvertTimeFromUtc(utcNow, targetZone);
            }
            catch
            {
                return location switch
                {
                    "Philippines" => utcNow.AddHours(8),
                    "United States" => utcNow.AddHours(-5),
                    "India" => utcNow.AddHours(5).AddMinutes(30),
                    _ => utcNow
                };
            }
        }
    }
}