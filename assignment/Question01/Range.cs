using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Question01
{
    internal class Range <T> where T : IComparable<T> 
    {
        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
            {
                T swap = min;
                min = max;
                max = swap;
            }
            Min = min;
            Max = max;
        }

        public T Min { get; set; }
        public T Max { get; set; }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0; 
        }

        public dynamic Length()
        {
            return (dynamic)Max - Min;
        }
        
    }
}
