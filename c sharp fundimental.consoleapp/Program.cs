using csharpfundimintal.core.Models;
using System.ComponentModel;
using System.Reflection.Metadata;
using System.Text;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CodeforcesSolution
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1
            //1 - Write a program that allow user to enter number then print it

            //Console.WriteLine("enter number to print");
            //int number = int.Parse(Console.ReadLine());
            //Console.WriteLine($" your number is :  {number}"); 
            #endregion

            #region 2
            //2 - Write C# program that converts a string to an integer, but the string contains non-numeric characters. And mention what will happen 
            //Console.WriteLine("enter string to convert ");
            //string s = Console.ReadLine();
            //int x = int.Parse(s);
            //Console.WriteLine($"your number is : {x}");
            //when enter "123" code runs and print 123 but when enter 123a print formatexeption


            #endregion

            #region 3
            //3 - Write C# program that Perform a simple arithmetic operation with floating-point numbers And mention what will happen
            //double x = 12.12;
            //double y = 13.13;
            //Console.WriteLine(x / y);
            //float a = 12.12f;
            //float b = 13.13f;
            //Console.WriteLine(a / b);
            //decimal n = 12.12m;
            //decimal m = 13.13m;
            //Console.WriteLine(n / m);

            //decimal  is very good but more memory waste but double is good flout is not good 
            #endregion

            #region 4
            //4 - Write C# program that Extract a substring from a given string.
            //Console.WriteLine("enter your  string :");
            //string s = Console.ReadLine();
            //Console.WriteLine($" string is {s.Substring(2, 3)}");

            //for (int i = 3; i < s.Length; i++) { Console.Write($"{s[i]}"); }

            #endregion
            #region 5
            //5 - Write C# program that Assigning one value type variable to another and modifying the value of one variable and mention what will happen
            //int x = 5;
            //int y = 3;
            //y = x;
            //x++;
            //Console.WriteLine($" x is : {x}");
            //Console.WriteLine($" y is : {y}");

            //x is increased but y still equal x because it value type
            #endregion
            #region 6
            //6 - Write C# program that Assigning one reference type variable to another and modifying the object through one variable and mention what will happen
            //int[] numbers1 = { 1 };
            //int[] numbers2 = numbers1;
            //numbers1[0] = 10;
            //Console.WriteLine($"numbers1 [0] is : {numbers1[0]}");
            //Console.WriteLine($" numbers2 [0] is :{numbers2[0]}");
            //both are equals because they are refrence type


            #endregion


            #region 7
            //7 - Write C# program that take two string variables and print them as one variable 
            //Console.WriteLine("enter string number 1 ");
            //string s1 = Console.ReadLine();
            //Console.WriteLine("enter string number 2 ");
            //string s2 = Console.ReadLine();
            //Console.WriteLine(s1 + s2);

            #endregion

            #region 8
            //8 - Write a program that calculates the simple interest given the principal amount, rate of interest, and time. The formula for simple interest is Interest = (principal * rate * time) / 100.
            //double principal, rate, time;
            //Console.WriteLine("enter prencipal amount ");
            //principal = double.Parse(Console.ReadLine());
            //Console.WriteLine("rate of interest  ");
            //rate = double.Parse(Console.ReadLine());
            //Console.WriteLine("enter time ");
            //time = double.Parse(Console.ReadLine());
            //Console.WriteLine($" Result is : {(principal * rate * time) / 100}");


            #endregion

            #region 9
            // 9-	Write a program that calculates the Body Mass Index (BMI) given a person's weight in kilograms and height in meters. The formula for BMI is BMI = (Weight) / (Height * Height)
            //double weight, height;
            //weight = double.Parse(Console.ReadLine());
            //height = double.Parse(Console.ReadLine());
            //Console.WriteLine(weight/(weight*height));



            #endregion

            #region 10
            /*  10 - Write a program that uses the ternary operator to check if the temperature is too hot, too cold, or just good. Assign the result in a variable then display the result. 
                  Assume that below 10 degrees is "Just Cold", above 30 degrees is "Just Hot", and anything else is "Just Good".*/
            //double degree=double.Parse(Console.ReadLine());
            //if (degree <= 10) { Console.WriteLine("Just Cold"); }
            //else if (degree >= 30) { Console.WriteLine("Just Hot"); }
            //else { Console.WriteLine("just good "); }


            #endregion

            #region 11


            //Console.Write("enter day: ");
            //int day =int .Parse(Console.ReadLine());
            // Console.Write("enter month : ");
            //int month = int.Parse(Console.ReadLine());
            //Console.Write("enter year : ");
            //int year = int.Parse(Console.ReadLine());


            //Console.WriteLine($"Today's date : {day} , {month} , {year}");
            //Console.WriteLine($"Today's date : {day} / {month} / {year}");
            //Console.WriteLine($"Today's date : {day} - {month} - {year}");



            #endregion
            //12//c
            //13//f

            //14//d
            //15//d


            
        }


    }
}