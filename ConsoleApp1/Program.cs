using System.Collections;
using System.Runtime.Intrinsics.X86;

namespace ConsoleApp1
{
    internal class Program
    {
        #region 2
        static void ReverseArrayList(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;

            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }
        #endregion

        #region 3
        static ArrayList GetEvenNumbers(ArrayList numbers)
        {
            ArrayList evens = new ArrayList();

            foreach (int num in numbers)
            {
                if (num % 2 == 0)  
                {
                    evens.Add(num);
                }
            }

            return evens;
        }
        #endregion
        #region 5
        static int FirstNonRepeatedChar(string text)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in text)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (freq[text[i]] == 1)
                    return i; 
            }

            return -1;
        }

        #endregion
        static void Main(string[] args)
        {
            #region 1.	Create a generic Range<T> class that represents a range of values from a minimum value to a maximum value. The range should support basic operations such as checking if a value is within the range and determining the length of the range.

            //Range<int> range = new Range<int>(1, 10);
            //Console.WriteLine(range.IsInRange(5));
            //Console.WriteLine(range.IsInRange(12));
            //Console.WriteLine(range.Length()); 
            #endregion

            #region 2.	You are given an ArrayList containing a sequence of elements. try to reverse the order of elements in the ArrayList in-place(in the same arrayList) without using the built-in Reverse. Implement a function that takes the ArrayList as input and modifies it to have the reversed order of elements.
            //ArrayList myList = new ArrayList() { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Before Reverse:");
            //foreach (var item in myList)
            //    Console.Write(item + " ");

            //ReverseArrayList(myList);

            //Console.WriteLine("\nAfter Reverse:");
            //foreach (var item in myList)
            //    Console.Write(item + " "); 
            #endregion

            #region 3.	You are given a list of integers. Your task is to find and return a new list containing only the even numbers from the given list.
            //ArrayList nums = new ArrayList() { 1, 2, 3, 4, 5, 6 };

            //ArrayList evenNums = GetEvenNumbers(nums);

            //Console.WriteLine("Even");
            //foreach (int n in evenNums)
            //{
            //    Console.Write(n + " ");
            //}
            #endregion

            #region 4
            //FixedSizeList<int> list = new FixedSizeList<int>(3);

            //list.Add(10);
            //list.Add(20);
            //list.Add(30);

            //Console.WriteLine("Elements:");
            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list.Get(i));
            //}
            //list.Add(40);
            //int result = list.Get(5);
            //Console.WriteLine("value: " + result); 
            #endregion
            #region 5.	Given a string, find the first non-repeated character in it and return its index. If there is no such character, return Hint: you can use dictionary

            //string str = "swiss";
            //int index = FirstNonRepeatedChar(str);

            //if (index != -1)
            //    Console.WriteLine($"The first letter that does not repeat is '{str[index]}'  index = {index}");
            //else
            //    Console.WriteLine("There is no single letter that is not repeated.");
            #endregion
        }
    }
}
