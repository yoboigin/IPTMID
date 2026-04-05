using System;
using System.Collections.Generic;

namespace EmployeeTimeTrackingSystem
{
    public class EmployeeTimeRecord
    {
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string OfficeLocation { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public double TotalHours { get; set; }
        public string Note { get; set; }

        public override string ToString()
        {
            return $"Name: {EmployeeName}\n" +
                   $"Location: {OfficeLocation}\n" +
                   $"Time-In: {TimeIn.ToString("MM/dd/yy hh:mm:ss tt")}\n" +
                   $"Time-Out: {TimeOut.ToString("MM/dd/yy hh:mm:ss tt")}\n" +
                   $"Total Hours: {TotalHours}\n" +
                   $"Note: {Note}";
        }
    }

    public abstract class WorkMathBase
    {
        public abstract double CalculateDuration(DateTime start, DateTime end);
        public abstract string CalculateShiftNote(double totalHours);
    }

    public class EmployeeShiftCalculator : WorkMathBase
    {
        private const int StandardShift = 9;

        public override double CalculateDuration(DateTime start, DateTime end)
        {
            TimeSpan span = end - start;
            return Math.Round(span.TotalHours, 2);
        }

        public override string CalculateShiftNote(double totalHours)
        {
            if (totalHours == StandardShift)
            {
                return "";
            }
            else if (totalHours < StandardShift)
            {
                double hoursLeft = StandardShift - totalHours;
                return $"Early Out. Hours left: {hoursLeft} hours";
            }
            else
            {
                double hoursExtended = totalHours - StandardShift;
                return $"Overtime. Hours extended: {hoursExtended} hours";
            }
        }
    }

    class Program
    {
        static Dictionary<string, EmployeeTimeRecord> EmployeeTimeinTimeOutRecord = new Dictionary<string, EmployeeTimeRecord>();
        static EmployeeShiftCalculator calculator = new EmployeeShiftCalculator();

        static void Main(string[] args)
        {
            Console.WriteLine("--- Employee Console System ---");

            Console.Write("Employee Number: ");
            string empNum = Console.ReadLine();

            Console.Write("Employee Name: ");
            string empName = Console.ReadLine();

            Console.Write("Which office are you located? (Philippines, United States, India): ");
            string locationInput = Console.ReadLine();

            DateTime currentTimeAtLocation = GetTimeByLocation(locationInput);

            Console.WriteLine("\nYou clocked in at:");
            Console.WriteLine($"Date: {currentTimeAtLocation.ToString("MM/dd/yy")}");
            Console.WriteLine($"Time: {currentTimeAtLocation.ToString("hh:mm:ss tt")}");

            var newRecord = new EmployeeTimeRecord
            {
                EmployeeNumber = empNum,
                EmployeeName = empName,
                OfficeLocation = locationInput,
                TimeIn = currentTimeAtLocation
            };

            Console.WriteLine("\n--- Time-Out Simulation ---");
            Console.Write("Enter total hours worked: ");
            if (double.TryParse(Console.ReadLine(), out double hoursWorked))
            {
                newRecord.TimeOut = newRecord.TimeIn.AddHours(hoursWorked);
                newRecord.TotalHours = calculator.CalculateDuration(newRecord.TimeIn, newRecord.TimeOut);
                newRecord.Note = calculator.CalculateShiftNote(newRecord.TotalHours);

                EmployeeTimeinTimeOutRecord[empNum] = newRecord;

                Console.WriteLine("\nEmployee Log:");
                Console.WriteLine(newRecord.ToString());
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static DateTime GetTimeByLocation(string location)
        {
            DateTime utcNow = DateTime.UtcNow;
            string zoneId = location.ToLower() switch
            {
                "philippines" => "Singapore Standard Time",
                "united states" => "Eastern Standard Time",
                "india" => "India Standard Time",
                _ => "UTC"
            };

            try
            {
                TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
                return TimeZoneInfo.ConvertTimeFromUtc(utcNow, zone);
            }
            catch
            {
                return utcNow;
            }
        }
    }
}