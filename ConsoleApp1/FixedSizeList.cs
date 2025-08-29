using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class FixedSizeList<T> :IEnumerable<T>
    {
        public int Capacity { get; set; }
        public List<T> List { get; set; }

        public FixedSizeList(int capacity)
        {
            this.Capacity = capacity;
            List = new List<T>(capacity);
            
        }

        public  void Add(T item)
        {
            if (List.Count>=Capacity)
            {
                throw new InvalidOperationException("list is  maximum");
            }
        List.Add(item);
        }

        public T get(int index)
        {
            return List[index];
        }

        public IEnumerator<T> GetEnumerator()
        {
            return List.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
