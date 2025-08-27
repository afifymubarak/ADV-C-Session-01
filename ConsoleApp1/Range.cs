using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Range<T> where T : IComparable<T>
    {
        #region Attributes
        private T min;
        private T max;
        #endregion
        #region Constractor
        public Range(T min, T max)
        {
            this.min = min;
            this.max = max;
        }
        #endregion

        public bool IsInRange(T value)
        {
            return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
        }

        public double Length()
        {
            double dMin = Convert.ToDouble(min);
            double dMax = Convert.ToDouble(max);
            return dMax - dMin;

        }



    }
}
