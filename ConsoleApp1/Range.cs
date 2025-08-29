using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Range<T> where  T:IComparable<T>
    {

        public T Min { get; set; }
        public T Max { get; set; }
        public Range(T min ,T max)
        {
            Min = min;  
            Max = max;
            
        }

        public  bool IsInRange(T num)
        {
            return num.CompareTo(Min) >= 0 && num.CompareTo(Max) <= 0;
        
        }

        public  T Length()
        {
            dynamic x= Min;
            dynamic y= Max;

            return y - x;
        }

    }
}
