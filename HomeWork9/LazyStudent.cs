using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork9
{
    internal class LazyStudent : StudentParent
    {
        public LazyStudent(string name) : base(name)
        {
            Name = name;
        }
        public override string Study()
        {
            return "I am not studying";
        }
        public override string Read()
        {
            return "I am not reading";
        }
        public override string Write()
        {
            return "I am not writing";
        }
        public override string Relax()
        {
            return "I am relaxing a lot";
        }
    }
}
