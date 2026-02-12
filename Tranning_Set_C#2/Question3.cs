using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tranning_Set_C_2
{
    internal class Question3
    {
        static void Main(string[] args)
        {
            List<string> oldlist = new List<string>()
            {
                "Rose",
                "Lotus",
                "SunFlower"
            };


            List<string> newList = new List<string>();
            newList.Add("Lily");
            newList.Add("Champa");
            newList.Add("MariGold");


            oldlist.Remove("Lotus");

            Console.WriteLine("Oldlist element : ");

            foreach(var item in oldlist)
            {
                Console.WriteLine(item);
            }



            Console.WriteLine("NewList element : ");
            foreach(var item in newList)
            {
                Console.WriteLine(item);
            }

               
        }
    }
}
