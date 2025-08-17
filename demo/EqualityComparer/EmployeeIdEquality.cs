using demo.Example_02;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.EqualityComparer
{
    internal class EmployeeIdEquality : IEqualityComparer<Employee>
    {
        public bool Equals(Employee? emp01, Employee? emp02)
        {
            if (ReferenceEquals(emp01, emp02)) return true;
            if (emp01 is null || emp02 is null) return false;
            return emp01?.Id == emp02?.Id;
        }

        public int GetHashCode([DisallowNull] Employee obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}