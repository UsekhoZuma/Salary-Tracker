
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModuleTest1
{
    class Program
    {
        static void Main(string[] args)
        {
            int iStandardWorkweek = 40; //Number of hours in a standard work week
            double overtimePayMultiplier = 1.5;
            int performanceBonus = 100;
            int highPerformanceBonus = 50;

            Console.Write("Enter hourly wage: "); //Prompt user for hourly wage and store value
            int houlyWage = int.Parse(Console.ReadLine());

            Console.Write("Enter total hours worked: "); //Prompt user for hours worked and store value
            int totalHoursWorked = int.Parse(Console.ReadLine());

            int standardpay = houlyWage * totalHoursWorked; //Calculate the standard pay

            if (totalHoursWorked > 40) //Overtime
            {
                int overtimeHours = totalHoursWorked - iStandardWorkweek; //Calculate overtime hours
                double overtimepay = overtimeHours * (houlyWage * overtimePayMultiplier); //Calculate overtime pay

                double totalearnings = overtimepay + standardpay; //Calculate the total earnings

                if (totalearnings > 1000) //Performance bonus requirements
                {
                    double pay = totalearnings + performanceBonus; //Add the performance bonus

                    if (totalHoursWorked > 50) //High performance bonus requirements
                    {
                        Console.WriteLine("Congratulations, you,ve earned a performance bonus of $100,00");
                        Console.WriteLine("Congratulations, you,ve also earned a high performance bonus of $50,00");

                        double actualpay = pay + highPerformanceBonus; //Calculation of total earnings

                        Console.Write($"Your total earnings: ${actualpay}");
                    }
                    else //Only meets requirements for a performance bonus
                    {
                        Console.WriteLine("Congratulations, you, ve earned a performance bonus of $100, 00");
                        Console.WriteLine("You did not qualify for a high-performance bonus of $50");

                        Console.Write($"Your total earnings: ${pay}");
                    }
                }
                else if (totalearnings < 1000) //Does not meet requirements for a performance bonus
                {
                 Console.WriteLine("You did not meet the requirements for a performance bonus. Earn more than $1000 to qualify");
                 Console.Write($"Your total earnings: ${totalearnings}");
                    
                }

            }
            else if (totalHoursWorked > 0 && totalHoursWorked <= 40) //Normal hours worked
            {
                if (standardpay > 1000) //Performance bonus requirements met
                {
                    Console.WriteLine("Congratulations, you, ve earned a performance bonus of $100, 00");
                    int pay = standardpay + performanceBonus;

                    Console.Write($"Your total earnings: ${pay}");
                }
                else //Performance bonus requirements not me
                {
                    Console.Write($"Your total earnings: ${standardpay}");
                }
            }




            Console.WriteLine("\n\nEnter any key to exit..."); //User input to exit
            Console.ReadKey();
        }
    }
}
