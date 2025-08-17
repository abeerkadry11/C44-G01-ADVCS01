using assignment.Question01;
using System.Collections;

namespace assignment
{
    internal class Program
    {
        public static void ReverseArrayList(ArrayList list)
        {
            if (list is null || list.Count < 1) return;
            int start = 0;
            int end = list.Count - 1;

            while (start < end)
            {
                object temp = list[start];
                list[start] = list[end];
                list[end] = temp;
                start++;
                end--;
            }


        }

        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> selectedlist = new List<int>();
            foreach (var num in numbers)
            {
                if (num % 2 == 0)
                    selectedlist.Add(num);
            }
            return selectedlist;
        }
        static void Main(string[] args)
        {
            #region Q01

            //Range<int> range = new Range<int>(80, 500);
            //Console.WriteLine($"290 in Range ? : {range.IsInRange(290)}");
            //Console.WriteLine($"Length: {range.Length()}");

            //Range<decimal> rangeDecimal = new Range<decimal>(20.2M, 10.50M);
            //Console.WriteLine($"15 in Range ? : {rangeDecimal.IsInRange(15)}");
            //Console.WriteLine($"Length: {rangeDecimal.Length()}");


            #endregion

            #region Q02

            //ArrayList list = new ArrayList() { 1,2,true,4,"Ahmed",6,7,50.5M,9};
            //Console.WriteLine(list.GetHashCode()); // 54267293
            //ReverseArrayList(list);
            //foreach (var item in list)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine("\n"+list.GetHashCode()); // 54267293

            #endregion

            #region Q03
            //Console.WriteLine("Enter The Length Of length");
            //int.TryParse(Console.ReadLine(), out int count);

            //List<int> numbers = new List<int>();

            //for (int i = 0; i < count; )
            //{
            //    bool IsParsed;
            //    Console.WriteLine("enter The number");
            //    IsParsed = int.TryParse(Console.ReadLine(), out int number);
            //    if(IsParsed)
            //    {
            //        numbers.Add(number);
            //        i++;
            //    }else
            //    {
            //        i = i;
            //    }

            //}

            //foreach (var item in numbers)
            //{
            //    Console.Write($"{item} ");
            //}

            //List<int> evens =  GetEvenNumbers(numbers);
            //Console.WriteLine("\nEven Numbers In List");
            //foreach (var item in evens)
            //{
            //    Console.Write($"{item} ");
            //} 
            #endregion

            #region Q04


            //Console.WriteLine("Enter The Size Of The List");
            //int.TryParse(Console.ReadLine(), out int size);
            //FixedSizeList<int> list = new FixedSizeList<int>(size);

            //list.Add(10);
            //list.Add(50);
            //list.Add(80);
            //list.Add(500);

            //Console.WriteLine(list[2]);

            #endregion

            #region Q05

            //string msg = "abbbhhhjjjioolkkkl";

            //char wanted =  GetCharacter.GetChar(msg);
            //Console.WriteLine(wanted);

            #endregion



        }
    }
}
