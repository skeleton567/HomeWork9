using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork9
{
    internal class GoodStudent: StudentParent
    {
        public GoodStudent(string name) : base(name)
        {
            Name = name;
        }

        public override string Study()
        {
            return "I am studying hard";
        }
        public override string Read()
        {
            return "I am reading a lot";
        }
        public override string Write()
        {
            return "I am writing a lot";
        }
        public override string Relax()
        {
            return "I am relaxing sometimes";
        }
    }
}
