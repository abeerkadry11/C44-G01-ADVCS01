using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal class FixedSizeList<T>
    {
        int count;
        T[] values;
        public int Capacity { get; }

        public FixedSizeList(int size)
        {
            if (size < 0)
                throw new ArgumentOutOfRangeException("Invalid size < 0");
            Capacity = size;
            values = new T[size];
            count = 0;
        }

        public void Add(T value)
        {
            if (count >= Capacity)
                throw new ArgumentOutOfRangeException("Overflow Exception");
            values[count++] = value;
        }
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException("Invalid index.");

                return values[index];
            }
        }

    }
}
