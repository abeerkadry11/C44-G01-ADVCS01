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

        }
    }
}
