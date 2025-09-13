using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork9
{
    internal class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }
        public string Position { get; set; }

        public List<int> WorkedHoursInWeek { get; set; } = new List<int>();

        public Employee(string firstName, string lastName, decimal salary, int age, string position, List<int> workedHoursInWeek)
        {
            FirstName = firstName;
            LastName = lastName;
            Salary = salary;
            Age = age;
            Position = position;
            WorkedHoursInWeek = workedHoursInWeek ?? new List<int>();
        }

        private decimal GetHourlyRate()
        {
            return Position.ToLower() switch
            {
                "developer" => 30m,
                "qa" => 20m,
                "pm" => 40m,
                _ => 10m,
            };
        }

        private decimal CalculateDailySalary(int hoursWorked, int weekDay)
        {
            var hourlyRate = GetHourlyRate();

            if (weekDay >= 5) 
            {
                return hoursWorked * 2 * hourlyRate;
            } else
            {
                return hoursWorked * hourlyRate;
            }
        }

        private decimal CalculateOvertimePay(int hoursWorked)
        {
            var hourlyRate = GetHourlyRate();
            if (hoursWorked > 8)
            {
                var overtimeHours = hoursWorked - 8;
                return overtimeHours * (hourlyRate + 5m);
            }

            return 0m;
        }

        private decimal CalculateWeeklyBonus(int hoursWorked, decimal fullSalary)
        {
            if(hoursWorked > 50)
            {
                return fullSalary * 0.2m;
            }

            return 0m;
        }

        public decimal CalcualteWeeklySalary()
        {
            var weeklySalary = 0m;
            var totalHoursWorked = WorkedHoursInWeek.Sum();

            for (int i = 0; i < 7; i++)
            {
                var dailySalary = CalculateDailySalary(WorkedHoursInWeek[i], i);

                var overtimePay = CalculateOvertimePay(WorkedHoursInWeek[i]);

                weeklySalary += dailySalary + overtimePay;
            }

            weeklySalary  += CalculateWeeklyBonus(totalHoursWorked, weeklySalary);

            return weeklySalary;
        }
    }
}
