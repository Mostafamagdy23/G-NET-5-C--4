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
            ///



            //// Question 02 – Ticket Pricing System


            //Console.Write("Enter age: ");
            //int age = int.Parse(Console.ReadLine());

            //Console.Write("Enter day of week (1-7): ");
            //int day = int.Parse(Console.ReadLine());

            //Console.Write("Do you have a student ID? (yes/no): ");
            //string isStudent = Console.ReadLine().ToLower();

            //double price = 0;

            //// Base price based on age
            //if (age < 5)
            //    price = 0;
            //else if (age <= 12)
            //    price = 30;
            //else if (age <= 59)
            //    price = 50;
            //else
            //    price = 25;

            //// Weekend surcharge
            //if (price > 0 && (day == 6 || day == 7))
            //    price += 10;

            //// Student discount after surcharge
            //if (price > 0 && isStudent == "yes")
            //    price *= 0.8;

            //Console.WriteLine("Final ticket price = " + price + " LE");

            //Console.WriteLine("----------------------------------");





            //// ==================================================
            //// Question 03 – if-else to switch
            //// ==================================================

            //char grade = 'A';

            //// Traditional switch
            //switch (grade)
            //{
            //    case 'A':
            //        Console.WriteLine("Excellent");
            //        break;
            //    case 'B':
            //        Console.WriteLine("Very Good");
            //        break;
            //    default:
            //        Console.WriteLine("Fail");
            //        break;
            //}

            //// Switch expression
            //string gradeResult = grade switch
            //{
            //    'A' => "Excellent",
            //    'B' => "Very Good",
            //    _ => "Fail"
            //};

            //Console.WriteLine(gradeResult);

            //Console.WriteLine("----------------------------------");





            //// Question 04 – Ternary Operator


            //int score = 65;

            //// Ternary operator instead of if-else
            //string result = score >= 50 ? "Pass" : "Fail";
            //Console.WriteLine(result);

            //Console.WriteLine("----------------------------------");




            //// Question 05 – Password Validation


            //int attempts = 0;

            //do
            //{
            //    Console.Write("Enter password: ");
            //    string password = Console.ReadLine();
            //    attempts++;

            //    bool hasUpper = false;
            //    bool hasDigit = false;
            //    bool hasSpace = false;

            //    // Check each character
            //    foreach (char c in password)
            //    {
            //        if (char.IsUpper(c)) hasUpper = true;
            //        if (char.IsDigit(c)) hasDigit = true;
            //        if (char.IsWhiteSpace(c)) hasSpace = true;
            //    }

            //    if (password.Length < 8)
            //        Console.WriteLine("Password must be at least 8 characters");

            //    if (!hasUpper)
            //        Console.WriteLine("Password must contain an uppercase letter");

            //    if (!hasDigit)
            //        Console.WriteLine("Password must contain a digit");

            //    if (hasSpace)
            //        Console.WriteLine("Password must not contain spaces");

            //    if (password.Length >= 8 && hasUpper && hasDigit && !hasSpace)
            //    {
            //        Console.WriteLine("Password accepted!");
            //        break;
            //    }

            //} while (attempts < 5);

            //if (attempts == 5)
            //    Console.WriteLine("Account locked");

            //Console.WriteLine("----------------------------------");



            //// Question 06 – Array Processing
            //// ==================================================

            //int[] scores = { 95, 45, 88, 30, 72, 60, 100, 39, 55 };

            //// (a) Display failing scores
            //foreach (int s in scores)
            //{
            //    if (s < 50)
            //        Console.WriteLine("Failing score: " + s);
            //}

            //// (b) First score above 90
            //foreach (int s in scores)
            //{
            //    if (s > 90)
            //    {
            //        Console.WriteLine("First score above 90: " + s);
            //        break;
            //    }
            //}

            //// (c) Average excluding scores below 40
            //int sum = 0, count = 0;
            //foreach (int s in scores)
            //{
            //    if (s >= 40)
            //    {
            //        sum += s;
            //        count++;
            //    }
            //}
            //Console.WriteLine("Average = " + (sum / count));

            //// (d) Grade ranges
            //int A = 0, B = 0, C = 0, D = 0, F = 0;

            //foreach (int s in scores)
            //{
            //    if (s >= 90) A++;
            //    else if (s >= 80) B++;
            //    else if (s >= 70) C++;
            //    else if (s >= 60) D++;
            //    else F++;
            //}

            //Console.WriteLine("A: " + A);
            //Console.WriteLine("B: " + B);
            //Console.WriteLine("C: " + C);
            //Console.WriteLine("D: " + D);
            //Console.WriteLine("F: " + F);


        }
    }
}
