using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork9
{
    internal class Teacher
    {
        public string Name { get; set; }
        public bool IsCertified { get; set; }

        public Teacher(string name, bool isCertified)
        {
            Name = name;
            IsCertified = isCertified;
        }

        public object SubjectResponse(string subject)
        {

            if (subject == "Math")
            {
                var rand = new Random();
                var randomNumber = rand.Next(1, 101);

                return rand.Next(1, 101) * rand.Next(1, 101);
            }
            else if (subject == "Chemistry")
            {
                return "H2O";
            }
            else if (subject == "English")
            {
                return "To be or not to be, that is the question.";
            }
            else
            {
                return "I dont know this subject";
            }

        }

    }
}
