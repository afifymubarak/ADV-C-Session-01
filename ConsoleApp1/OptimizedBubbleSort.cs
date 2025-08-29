using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public  class OptimizedBubbleSort<T> where T : IComparable<T>
    {
        public static void Sort(T[] array)
        {
            for (int i=0;i<array.Length;i++)
            { 
            bool Flag= false;
                for (int j=0;j<array.Length-i-1;j++)
                {
                    if (array[j].CompareTo(array[j + 1])>0)
                    { 
                        T temp=array[j];
                       array[j]=array[j+1];
                        array[j + 1]=temp;
                        Flag=true;
                    }
                }
                if (!Flag)
                    break;
            }
        }
    }
}
