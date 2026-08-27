using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp2
{

    class Program
    {


        static void Main(string[] args)
        {

            /*
             * DSA Activity 3.1 - [Pacia, Chad Pacia]
           */
            int[] scores = new int[10];
            int sum = 0;
            int average = 0;
            string remark = "";

            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter score " + (i + 1) + ":");
                scores[i] = Convert.ToInt32(Console.ReadLine());
                sum += scores[i];
            }
            average = sum / 10;

            if (average == 1)
            {
                remark = "Poor";
            }
            else if (average == 2)
            {
                remark = "Fair";
            }
            else if (average == 3)
            {
                remark = "Good";
            }
            else if (average == 4)
            {
                remark = "Very Good";
            }
            else if (average == 5)
            {
                remark = "Excellent";
            }
            else
            {
           
            }

            Console.Write("Scores: ");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(scores[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Average score is " + average);
            Console.WriteLine("Remark: " + remark);

            Console.ReadKey();
        }
    }
}


