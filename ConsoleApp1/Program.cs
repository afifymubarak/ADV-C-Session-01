using System.Collections;
using System.Runtime.Intrinsics.X86;

namespace ConsoleApp1
{
    internal class Program
    {
   
        static void Main(string[] args)

        {
            #region 1
            /*   int[] arr = { 64, 34, 25, 12, 22, 11, 90 };
                OptimizedBubbleSort<int>.Sort(arr);
                foreach (var i in arr)
                {
                    Console.WriteLine(i);
                }
    */
            #endregion

            #region Question 1
/*
            Range<int> range = new Range<int>(5, 10);
            Console.WriteLine(range.IsInRange(20));
            Console.WriteLine(range.Length());*/
         
            #endregion

            #region Question 2
            
            //ArrayList myList = new ArrayList() { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Before Reverse:");
            //foreach (var item in myList)
            //    Console.Write(item + " ");

            //ReverseArrayList(myList);

            //Console.WriteLine("\nAfter Reverse:");
            //foreach (var item in myList)
            //    Console.Write(item + " "); 
            #endregion

            #region Question 3	
            
            /*    ArrayList arrayList= new ArrayList() { 1,2,3,4,5,6};
            Helper.ReverseOrder(arrayList);
            foreach (var i in arrayList)
            {
                Console.WriteLine(i);
            }*/
            #endregion

             #region Question 4

    /*        FixedSizeList<int> list=new FixedSizeList<int> (3);
            list.Add (4);
            list.Add (2);
            list.Add (5);
            foreach(var i in list)
                Console.WriteLine(i);
            int result=list.get(1);
            Console.WriteLine(result);
*/
            #endregion
        
        }
    }
}
