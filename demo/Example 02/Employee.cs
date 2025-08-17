
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Example_02
{
    // struct : Doesn't Have '==' Operator
    // class : Have '==' Operator By Default Compare By Address Not Object State
    internal class Employee : IEquatable<Employee>, IComparable<Employee>
    {

        public bool Equals(Employee? employee)
        {
            if (employee is not null)
            {
                return employee.Id == this.Id && employee.Name == this.Name && employee.Salary == this.Salary;
                // Name == Name (reference Type) But 
                // Using String's Overloaded '==' operator Compare Them By Value
            }
            return false;
        }
        public Employee(int id, string? name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }




        #region Unsafe Way Using Explicit Casting 
        //public override bool Equals(object? obj)
        //{
        //    Employee employee = (Employee)obj;
        //    // Explixit Casting (Unsafe)
        //    // May Be Throw Exciption In Run Time 

        //    if (employee is not null)
        //    {
        //        return employee.Id == this.Id && employee.Name == this.Name && employee.Salary == this.Salary;
        //        // Name == Name (reference Type) But 
        //        // Using String's Overloaded '==' operator Compare Them By Value
        //    }
        //    return false;
        //}

        #endregion

        #region Safe Way Is Operator

        // 1. is operator -> For Checking and Cadting [Optional With Pattern Matching] obj
        // True -> obj is Employee or Type Inherit From Employee
        // false -> obj is not Employee or Type is not Inherit From Employee

        //public override bool Equals(object? obj)
        //{
        //    if (obj is Employee employee)
        //    {
        //        return    employee.Id == this.Id && employee.Name == this.Name && employee.Salary == this.Salary;
        //        // Name == Name (reference Type) But 
        //        // Using String's Overloaded '==' operator Compare Them By Value
        //    }
        //    return false;
        //}
        #endregion

        #region Safe Way as Operator

        // 2. As Operator => For Casting obj To Employee
        public override bool Equals(object? obj)
        {
            Employee? employee = obj as Employee;

            if (employee is not null)
            {
                return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            }

            return false;
        }

        #endregion


        //public override int GetHashCode()
        //{
        //    // Invalid 
        //    // 10 , omar , 2000 => 3010
        //    // omar , 10 , 2000 => 3010
        //    //return (Id.GetHashCode()) + (Name?.GetHashCode() ?? 0 )+ (Salary.GetHashCode());

        //    return HashCode.Combine(this.Id, this.Name, this.Salary);

        //} 
        public override int GetHashCode()
        {

            return HashCode.Combine(this.Id, this.Name, this.Salary);

        }
        public override string ToString()
        {
            return $"Id = {Id} , Name = {Name} , Salary = {Salary}";
        }

        public int CompareTo(Employee? employee)
        {
            // Compare Based on Salary
            // this.Salary > employee.Salary -> +ve
            // this.Salary < employee.Salary -> -ve
            // this.Salary 0 employee.Salary -> 0
            // this != null && employee is null => +ve

            if (employee is null)
            {
                return 1;
            }
            else
                return this.Salary.CompareTo(employee.Salary);
        }


        //#region Operator Overloading

        //public static bool operator ==(Employee left, Employee right)
        //{
        //    //return (left.Id == right.Id) && (left.Name == right.Name) && (left.Salary == right.Salary);

        //    // struct inherit Equlas From Class ValueType That inherit Equlas
        //    // from object and Override on it To Compare Based On Object State Not Address
        //    // Equals In Object It Self By Default Compare To Refrence

        //    return left.Equals(right) ;

        //}
        //public static bool operator !=(Employee left, Employee right)
        //{
        //    //return (left.Id == right.Id) || (left.Name == right.Name) || (left.Salary == right.Salary);
        //    return !left.Equals(right);

        //}

        //#endregion

    }
}
