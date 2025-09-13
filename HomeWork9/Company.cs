using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork9
{
    internal class Company
    {
        private string location;

        public Company(string location)
        {
            this.location = location;
        }

        public string Location
        {
            get;
            set;

        }

        public decimal CalculateTaxedSalary(decimal salary) 
        { 
            return location == "local" ? salary * 0.18m : salary * 0.05m;
        }

    }

}
