using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nUnitdemo
{
    internal class Mycode
    {
        public int addnums(int a, int b)
        {
            return a + b;
        }
        public int greatest(int a, int b)
        {
            if (a > b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }
        public int divide(int a, int b)
        {
            return a / b;
        }
        public string show(string a)
        {
            return a;
        }
        public List<string> showcountries()
        {
            List<string> list = new List<string>() { "India", "Australia", "Brazil", "china", "japan" };

            return list;

        }
        public bool IsPalindrome(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            var reversed = new string(input.Reverse().ToArray());
            return input.Equals(reversed, StringComparison.OrdinalIgnoreCase);
        }
        public bool IsWeekend(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek ==
            DayOfWeek.Sunday;
        }

        public bool IsEven(int number)
        {
            return number % 2 == 0;


        }
        public void CheckAge(int age)
        {
            if (age < 18)
                throw new ArgumentException("Age must be 18 or older");
        }
    }
}
