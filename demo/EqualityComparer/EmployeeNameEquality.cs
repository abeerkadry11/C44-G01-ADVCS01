using demo.Example_02;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.EqualityComparer
{
    internal class EmployeeNameEquality : IEqualityComparer<Employee>
    {
        public bool Equals(Employee? emp01, Employee? emp02)
        {
            // Omar != omar
            //return x?.Name == y?.Name;


            // emp01 == emp02 => Same Object => True
            // Emp01 , Emp02 are null -> True
            if (ReferenceEquals(emp01, emp02)) return true;

            // emp01 is null -> false
            // emp02 is null -> false
            if (emp01 is null || emp02 is null) return false;

            // emp01.Name == emp02.Name => True
            // emp01.Name != emp02.Name => false
            // Not Ignore case

            //return string.Equals(emp01.Name , emp02.Name , StringComparison.Ordinal);

            //  Ignore case
            return string.Equals(emp01.Name, emp02.Name, StringComparison.OrdinalIgnoreCase);


        }

        public int GetHashCode([DisallowNull] Employee obj)
        {
            return obj.Name is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Name);
        }
    }
}