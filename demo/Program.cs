using demo.CustomComparer;
using demo.EqualityComparer;
using demo.Example_01;
using demo.Example_02;
using System.Xml.Linq;

namespace demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Example 01 Swap

            #region Without Generics

            //int A = 10 , B = 20 ;
            //Console.WriteLine($"A = {A}"); // 10
            //Console.WriteLine($"B = {B}"); // 20
            //Helper.Swap( ref A,ref B );
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"A = {A}"); // 20
            //Console.WriteLine($"B = {B}"); // 10

            //decimal M = 10.1M, L = 20.2M;

            //Console.WriteLine($"M = {M}"); // 10.1
            //Console.WriteLine($"L = {L}"); // 20.2
            //Helper.Swap(ref M, ref L);
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"M = {M}"); // 20.2
            //Console.WriteLine($"L = {L}"); // 10.1 

            //Point P01 = new Point(10, 20);
            //Point P02 = new Point(100, 200);

            //Console.WriteLine($"Point 01 {P01}"); // 10 , 20
            //Console.WriteLine($"Point 02 {P02}"); // 100, 200
            //Console.WriteLine("After Swap");
            //Helper.Swap(ref P01 , ref P02);
            //Console.WriteLine($"Point 01 {P01}"); // 100 , 200
            //Console.WriteLine($"Point 02 {P02}"); // 10 , 20 
            #endregion

            #region With Object

            //object A = 10, B = 20;
            //Console.WriteLine($"A = {A}"); // 10
            //Console.WriteLine($"B = {B}"); // 20
            //Helper.Swap(ref A, ref B);
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"A = {A}"); // 20
            //Console.WriteLine($"B = {B}"); // 10

            //object M = 10.1M, L = 20.2M;

            //Console.WriteLine($"M = {M}"); // 10.1
            //Console.WriteLine($"L = {L}"); // 20.2
            //Helper.Swap(ref M, ref L);
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"M = {M}"); // 20.2
            //Console.WriteLine($"L = {L}"); // 10.1 

            //object P01 = new Point(10, 20);
            //object P02 = new Point(100, 200);

            //Console.WriteLine($"Point 01 {P01}"); // 10 , 20
            //Console.WriteLine($"Point 02 {P02}"); // 100, 200
            //Console.WriteLine("After Swap");
            //Helper.Swap(ref P01, ref P02);
            //Console.WriteLine($"Point 01 {P01}"); // 100 , 200
            //Console.WriteLine($"Point 02 {P02}"); // 10 , 20 

            #endregion

            #region Generics

            ////Helper.Swap<int>(ref int X, ref int Y)
            //// It Will Know The Type By Data Type Of Params
            //// Helper.Swap(ref int X, ref int Y)
            //// It Is Also Generics

            //int A = 10, B = 20;
            //Console.WriteLine($"A = {A}"); // 10
            //Console.WriteLine($"B = {B}"); // 20
            //Helper.Swap<int>(ref A, ref B);
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"A = {A}"); // 20
            //Console.WriteLine($"B = {B}"); // 10

            //Console.WriteLine("================");

            //decimal M = 10.1M, L = 20.2M;

            //Console.WriteLine($"M = {M}"); // 10.1
            //Console.WriteLine($"L = {L}"); // 20.2
            //Helper.Swap(ref M, ref L);
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"M = {M}"); // 20.2
            //Console.WriteLine($"L = {L}"); // 10.1 

            //Console.WriteLine("================");

            //Point P01 = new Point(10, 20);
            //Point P02 = new Point(100, 200);

            //Console.WriteLine($"Point 01 => {P01}"); // 10 , 20
            //Console.WriteLine($"Point 02 => {P02}"); // 100, 200
            //Console.WriteLine("After Swap");
            //Helper.Swap(ref P01, ref P02);
            //Console.WriteLine($"Point 01 {P01}"); // 100 , 200
            //Console.WriteLine($"Point 02 {P02}"); // 10 , 20 

            #endregion

            #endregion

            #region Example 02 [LinearSearch]

            #region Without Generic

            //int[] numbers = { 1, 2, 3, 4, 5, 6 };

            //int value = 5;
            //int Index = Helper.LinearSearch(numbers, value);

            //Console.WriteLine($"Index Of {value} = {Index}"); // 4

            //Point[] points =
            //{
            //    new Point(1,2),
            //    new Point(10,20),
            //    new Point(100,200),
            //    new Point(1000,2000)
            //};

            //Point value = new Point(10,20);

            //int Index = Helper.LinearSearch(points, value);
            //Console.WriteLine($"Index Of {value} = {Index}"); // 4

            #endregion

            #region Generic

            //Point[] points =
            //{
            //    new Point(1,2),
            //    new Point(10,20),
            //    new Point(100,200),
            //    new Point(1000,2000)
            //}; 

            //Point value = new Point(10, 20);

            //int Index = Helper<Point>.LinearSearch(points, value);
            //Console.WriteLine($"Index Of {value} = {Index}");  


            #endregion

            #region Example 02

            //Employee employee01 = new Employee(10, "Amr", 5000);
            //Employee employee02 = new Employee(10, "Amr", 5000);

            //// There Will Be Error Because Employee Is Struct
            //// That Doesn't have '==' Operator

            ////if(employee01 == employee02)
            ////    Console.WriteLine("true");
            ////else
            ////    Console.WriteLine("false");

            //// If Employee IS class
            //// There Will No Error 
            //// classes Have '==' Operator
            //// But By Default Compare Based on The Address Not Value

            //// To Solve The Struct Problem 
            //// [1] Go Overload On '==' '!=' Operators

            //if (employee01 == employee02)
            //    Console.WriteLine("true");
            //else
            //    Console.WriteLine("false");

            //// [2] Use Equals Of struct
            //// Comapare To Object State

            //if (employee01.Equals(employee02))
            //    Console.WriteLine("true");
            //else
            //    Console.WriteLine("false");

            //Employee[] employees =
            //{
            //    new Employee(10,"Samy",4000),
            //    new Employee(20,"Amr",6000),
            //    new Employee(30,"Salma",9000),
            //};

            //Employee emp = new Employee(30, "Salma", 9000);

            //int Index = Helper<Employee>.LinearSearch(employees, emp);
            //Console.WriteLine($"{emp} in {Index}");

            #endregion

            #endregion

            #region Equality And HashCode

            //Employee emp01 = new Employee(10, "Mona", 5000);
            //Employee emp02 = new Employee(10, "Mona", 5000);

            #region override on Only Equals()

            //// Equals -> True But GetHashCode() Diffrent
            //// And That Is Not Correct

            //string Message = emp01.Equals(emp02) ? "Equals" : "Not Equals";
            //Console.WriteLine(Message); // Equals

            //Console.WriteLine(emp01.GetHashCode()); // 54267293
            //Console.WriteLine(emp02.GetHashCode()); // 18643596

            //string Message02 = (emp01.GetHashCode() == emp02.GetHashCode()) ? "Equals" : "Not Equals";
            //Console.WriteLine(Message02); // Not Equals

            //// By Default Compares References
            //string Message03 = (emp01== emp02) ? "Equals" : "Not Equals";
            //Console.WriteLine(Message03); // Not Equals

            //// How Equlas -> True
            //// GetHashCode() -> False
            //// == (By Default) -> False 
            #endregion

            #region override on  Equals() , GetHashCode()

            //// Equals -> True But GetHashCode() The Same

            //string Message = emp01.Equals(emp02) ? "Equals" : "Not Equals";
            //Console.WriteLine(Message); // Equals

            //Console.WriteLine(emp01.GetHashCode()); // 1248324109
            //Console.WriteLine(emp02.GetHashCode()); // 1248324109

            //string Message02 = (emp01.GetHashCode() == emp02.GetHashCode()) ? "Equals" : "Not Equals";
            //Console.WriteLine(Message02); // Equals

            //// By Default Compares References
            //string Message03 = (emp01 == emp02) ? "Equals" : "Not Equals";
            //Console.WriteLine(Message03); // Not Equals

            //// How Equlas -> True
            //// GetHashCode() -> True
            //// == (By Default -> reference) -> False 

            #endregion
            #endregion

            #region Is , As Operators

            //Employee emp01 = new Employee(10, "Amr", 2000);
            //Employee emp01 = new Employee(10, "Amr", 2000);

            //Console.WriteLine(emp01.Equals(emp02)); // True

            //Employee emp01 = null;
            //Employee emp02 = new Employee(10, "Amr", 2000);

            ////Console.WriteLine(emp01.Equals(emp02)); // Exception
            //Console.WriteLine(emp01?.Equals(emp02)); // False

            //Employee emp01 = new Employee(10, "Amr", 2000);
            //Employee emp02 = null;

            //Console.WriteLine(emp01.Equals(emp02)); // False 
            #endregion

            #region IEquatable
            //Point[] points =
            //{
            //    new Point(1,2),
            //    new Point(10,20),
            //    new Point(100,200),
            //    new Point(1000,2000)
            //};

            //Point value = new Point(10, 20);

            //int Index = Helper<Point>.LinearSearch(points, value);
            //Console.WriteLine($"Index Of {value} = {Index}");

            //Employee[] employees =
            //{
            //    new Employee(10,"Samy",4000),
            //    new Employee(20,"Amr",6000),
            //    new Employee(30,"Salma",9000),
            //};

            //Employee emp = new Employee(30, "Salma", 9000);

            //int index = Helper<Employee>.LinearSearch(employees, emp);
            //Console.WriteLine($"{emp} in {Index}");

            #endregion

            #region IEquality Comparer
            //Employee[] employees =
            //{
            //    new Employee(10,"Samy",4000),
            //    new Employee(20,"Amr",6000),
            //    new Employee(30,"Salma",9000),
            //};

            //Employee emp = new Employee(0, "Salma", 0);

            //int index = Helper<Employee>.LinearSearch(employees, emp , new EmployeeNameEquality());

            //// Id = 0 , Name = Salma , Salary = 0 in 2 
            //Console.WriteLine($"{emp} in {index}");


            //Employee emp02 = new Employee(20, "Salma", 0);

            //int index02 = Helper<Employee>.LinearSearch(employees, emp02, new EmployeeIdEquality());

            ////Id = 20 , Name = Salma , Salary = 0 in 1 
            //Console.WriteLine($"{emp02} in {index02}"); 
            #endregion


            #region Icompareable
            //int[] numbers = { 0, 50, 3, 40, 5, 6, 7, 80 };
            //Helper<int>.BubbleSort(numbers);

            //foreach (int num in numbers)
            //{
            //    Console.Write(num + " "); // 0 3 5 6 7 40 50 80
            //}

            //Employee[] employees =
            //{
            //    new Employee(10,"Samy",900),
            //    new Employee(20,"Amr",6000),
            //    new Employee(30,"Salma",200),
            //};
            //Helper<Employee>.BubbleSort(employees);

            //foreach (var item in employees)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #region IComparer [BubbleSort]
            //Employee[] employees =
            //{
            //    new Employee(10,"Samy",900),
            //    new Employee(20,"Amr",6000),
            //    new Employee(30,"Salma",200),
            //};
            //Helper<Employee>.BubbleSort(employees , new EmployeeNameComparer());

            //foreach (var item in employees)
            //{
            //    Console.WriteLine(item);
            //}
            //// Id = 20 , Name = Amr , Salary = 6000
            //// Id = 30 , Name = Salma , Salary = 200
            //// Id = 10 , Name = Samy , Salary = 900 
            #endregion
        }
    }
}