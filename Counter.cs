using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class Counter
    {
        public int Value { get; set; }

        public static Counter operator +(Counter counter1, Counter counter2)
        {
            return new Counter { Value = counter1.Value + counter2.Value };
        }
        public static bool operator >(Counter counter1, Counter counter2)
        {
            return counter1.Value > counter2.Value;
        }
        public static bool operator <(Counter counter1, Counter counter2)
        {
            return counter1.Value < counter2.Value;
        }
        public static int operator +(Counter counter1, int val)
        {
            return counter1.Value + val;
        }
        public static bool operator true(Counter counter1)
        {
            return counter1.Value != 0;
        }
        public static bool operator false(Counter counter1)
        {
            return counter1.Value == 0;
        }

        public static Counter operator ++(Counter counter1)
        {
            return new Counter { Value = counter1.Value + 10 };
        }


    }
}
