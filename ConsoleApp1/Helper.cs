using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
   internal class Helper
    {
        public static void ReverseOrder(ArrayList arraylist)
        {
            int left = 0, right = arraylist.Count - 1;
            while (left<right)
            { 
            object temp= arraylist[left];
                arraylist[left] = arraylist[right];
                arraylist[right] = temp;
                left++;
                right--;
            }
        }

        public static List<int> GetEvenNumber(List<int> list )
        {
            List<int> result=new List<int>();

            foreach (int i in list)
            { 
            if(i %2==0)
                    result.Add(i);
            }
            return result;
        }

    }
}
