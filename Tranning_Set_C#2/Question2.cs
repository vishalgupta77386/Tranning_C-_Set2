using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tranning_Set_C_2
{
    class GenericClass<T>
    {
        private List<T> items = new List<T>();

        public void AddItem(T item)
        {
            items.Add(item);
        }

        public int GetCount()
        {
            return items.Count;
        }

        public void DisplayName()
        {
            foreach(T item in items)
            {
                Console.WriteLine(item);
            }
        }

    }


    internal class Question2
    {
        static void Main(string[] args)
        {

            GenericClass<int> intList = new GenericClass<int>();
            intList.AddItem(10);
            intList.AddItem(20);
            intList.AddItem(30);

            Console.WriteLine("InterCount : " + intList.GetCount());
            intList.DisplayName();


            GenericClass<string> stringList = new GenericClass<string>();
            stringList.AddItem("Hello");
            stringList.AddItem("World");
            stringList.AddItem("EveryOne");

            Console.WriteLine("StringCount : " + stringList.GetCount());
            intList.DisplayName();


            GenericClass<DateTime> dateTimeList = new GenericClass<DateTime>();
            dateTimeList.AddItem(new DateTime(2025, 1, 2));
            dateTimeList.AddItem(new DateTime(2026, 12, 2));
            dateTimeList.AddItem(new DateTime(2024, 11, 11));

            Console.WriteLine("Date count : " + dateTimeList.GetCount());
            dateTimeList.DisplayName();








        }
    }
}
