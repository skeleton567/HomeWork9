using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork9
{
    internal class ClassRoom
    {
        public List<StudentParent> Students { get; set; }

        public ClassRoom(List<StudentParent> students)
        {
            Students = students ?? new List<StudentParent>();
        }

        public void listStudents()
        {
            foreach (var student in Students)
            {
                Console.WriteLine(student.Name);
                Console.WriteLine(student.Study());
                Console.WriteLine(student.Read());
                Console.WriteLine(student.Write());
                Console.WriteLine(student.Relax());
                Console.WriteLine(new string('-', 50));
            }
        }
    }
}
