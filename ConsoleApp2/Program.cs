using System;
using System.Diagnostics;
using System.Text;
namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ////// Question 01 
            ////Stopwatch sw = new Stopwatch();

            ////// Using string (inefficient)
            ////// A new string is created in memory on every loop
            ////sw.Start();
            ////string text = "";
            ////for (int i = 1; i <= 5000; i++)
            ////{
            ////    text += i + ",";
            ////}
            ////sw.Stop();
            ////Console.WriteLine("Q1 - String time: " + sw.ElapsedMilliseconds + " ms");

            ////// Using StringBuilder (efficient)
            ////// Works on the same memory location
            ////sw.Restart();
            ////StringBuilder sb = new StringBuilder();
            ////for (int i = 1; i <= 5000; i++)
            ////{
            ////    sb.Append(i);
            ////    sb.Append(",");
            ////}
            ////string finalText = sb.ToString();
            ////sw.Stop();
            ////Console.WriteLine("Q1 - StringBuilder time: " + sw.ElapsedMilliseconds + " ms");

            ////Console.WriteLine("----------------------------------");
        }
    }
}
