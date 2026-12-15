using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Sololearn
{
    class Program
    {
        static void Main(string[] args)
        {
            //this code will show how many minutes you lived
            int secondInMin = 60;
            int MinInHour = 60;
            int secondInAHour = secondInMin * MinInHour;//determine how many seconds in 1 minute
            int hourInADay = 24;
            int secondInAday = hourInADay * secondInAHour;
            int secondInAYear = secondInAday * 365;
            int Year =Convert.ToInt32(Console.ReadLine());//we convert and write so that a person enters something
            Console.WriteLine((Year * secondInAYear)+" Second");//and here is the final code in which we determine by the number entered how many minutes in this amount
            
            //when you see that the program asks you to enter              something, enter any number that will denote the years
        }
    }
}