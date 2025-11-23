using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Example_01
{
    internal static class Helper<T> where T : IEquatable<T>, IComparable<T>
    {
        #region Swap
        #region Without Generics
        //public static void Swap(ref int x, ref int y)
        //{
        //    int temp = x;
        //    x = y;
        //    y = temp;
        //}
        //public static void Swap(ref decimal x , ref decimal y)
        //{
        //    decimal temp = x;
        //    x = y;
        //    y = temp; 
        //}

        //public static void Swap(ref Point x, ref Point y)
        //{
        //    Point temp = x;
        //    x = y;
        //    y = temp;
        //} 
        #endregion

        #region Object [Boxing - UnBoxing]

        //public static void Swap(ref object X , ref object Y)
        //{
        //    object temp = X;
        //    X = Y;
        //    Y = temp;
        //}

        #endregion

        #region Generics

        // Generic Method
        // As Generic Type <T> Is Defined On Method Level
        // The Compiler Can Auto Detect Type Of T Based on Passed Parameters
        public static void Swap<T>(ref T X, ref T Y)
        {
            T temp = X;
            X = Y;
            Y = temp;
        }

        #endregion

        #endregion

        #region Without Generic

        //public static int LinearSearch(int[] Arr, int value)
        //{
        //    if (Arr is not null && Arr.Length > 0)
        //    {
        //        for (int i = 0; i < Arr.Length; i++)
        //        {
        //            if (Arr[i] == value)
        //                return i;
        //        }
        //    }
        //    return -1;

        //}

        //public static int LinearSearch(Point[] Arr, Point value)
        //{
        //    if (Arr is not null && Arr.Length > 0)
        //    {
        //        for (int i = 0; i < Arr.Length; i++)
        //        {
        //            // Will Give Always False
        //            // Because It Compares By Default By reference
        //            //if (Arr[i] == value)
        //            //    return i;
        //            // [1] Use Arr[i].Equals(value) -> Go override on It In Point Class

        //            // [2]
        //            if (Arr[i].X == value.X && Arr[i].Y == value.Y)
        //                return i;

        //        }
        //    }
        //    return -1;
        //}

        #endregion

        // Generic Method
        public static int LinearSearch(T[] Arr, T value)
        {
            if (Arr?.Length > 0 && value is not null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    // Operator '==' cannot be applied to operands of type 'T' and 'T'
                    // Not All Types Contains '==' Operator Such As User Defined Struct

                    //if (Arr[i]?.Equals(value) ?? false)
                    if (value.Equals(Arr[i]))
                        return i;
                }
            }
            return -1;

        }
        public static int LinearSearch(T[] Arr, T value, IEqualityComparer<T> comparer)
        {
            if (Arr?.Length > 0 && value is not null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    // Operator '==' cannot be applied to operands of type 'T' and 'T'
                    // Not All Types Contains '==' Operator Such As User Defined Struct

                    //if (Arr[i]?.Equals(value) ?? false)
                    //if (value.Equals(Arr[i]))
                    if (comparer.Equals(Arr[i], value))
                        return i;
                }
            }
            return -1;

        }


        #region Non Generic BuubleSort
        //public static void BubbleSort(int[] array)
        //{
        //    if (array is null) return;
        //    for (int i = 0; i < array.Length; i++)
        //    {
        //        for (int j = 0; j < array.Length - 1 - i; j++)
        //        {
        //            if (array[j] > array[j + 1])
        //            {
        //                Helper<int>.Swap(ref array[j], ref array[j + 1]);
        //            }
        //        }
        //    }
        //} 
        #endregion

        public static void BubbleSort(T[] array)
        {
            if (array is null) return;
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    // Operator '>' '<' not in T  
                    //if (array[j] > array[j + 1])

                    // You Must Obligate The T That
                    // Implement IComparable
                    if (array[j].CompareTo(array[j + 1]) > 0)
                    {
                        Helper<int>.Swap(ref array[j], ref array[j + 1]);
                    }
                }
            }
        }

        public static void BubbleSort(T[] array, IComparer<T> comparer)
        {
            if (array is null) return;
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    // Operator '>' '<' not in T  
                    //if (array[j] > array[j + 1])

                    // You Must Obligate The T That
                    // Implement IComparable
                    //if (array[j].CompareTo(array[j + 1]) > 0)
                    if (comparer.Compare(array[j], array[j + 1]) > 0)
                    {
                        Helper<int>.Swap(ref array[j], ref array[j + 1]);
                    }
                }
            }
        }

    }


}