using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork9
{
    internal class StudentParent
    {
        public string Name { get; set; }
   
        public StudentParent(string name)
        {
            Name = name;
        }

       public virtual string Study()
        {
            return "I am studying";
        }

        public virtual string Read()
        {
            return "I am reading";
        }

        public virtual string Write()
        {
            return "I am writing";
        }   
        
        public virtual string Relax()
        {
            return "I am relaxing";
        }

    }
}
