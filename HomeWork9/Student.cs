using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork9
{
    internal class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int StartYear { get; set; }

        public string randomSubject() 
        {
            var subjects = new List<string> { "Math", "English", "History", "Art", "Physical Education", "Music", "Literature", "Biology", "Chemistry", "Physics" };
           var rand = new Random();
            var index = rand.Next(subjects.Count);
            return subjects[index];
        }

        public int YearsLeft()
        {
            var currentYear = DateTime.Now.Year;

            var yearsLeft = (StartYear + 4) - currentYear;

            return yearsLeft > 0 ? yearsLeft : 0;
        }
    }

}
