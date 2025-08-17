using demo.Example_02;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.CustomComparer
{
    internal class EmployeeNameComparer : IComparer<Employee>
    {
        public int Compare(Employee? emp01, Employee? emp02)
        {
            // Based On Name 
            // emp01 == emp02 (Null , Same Object) => 0
            if(ReferenceEquals(emp01, emp02)) return 0;

            // emp01 is null => -ve
            // emp02 is null => +ve
            if(emp01 is null) return -1;
            if(emp02 is null) return +c1;

            // emp01.Name is Null => -ve
            // emp02.Name is Null => +ve
            // emp02.Name > emp02.Name => +ve
            // emp02.Name < emp02.Name => -ve
            // emp02.Name == emp02.Name => 0

            // ignore case
            return string.Compare(emp01.Name , emp02.Name , StringComparison.OrdinalIgnoreCase);

        }
    }
}
