using System.ComponentModel.Design;
using System.Net;

namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<double> numbers = new List<double>();
            char choice = ' ';


            do
            {
                Console.WriteLine(" P - Print numbers");
                Console.WriteLine(" A - Add a number");
                Console.WriteLine(" M - Display mean of the numbers");
                Console.WriteLine(" S - Display the smallest number");
                Console.WriteLine(" L - Display the largest number");
                Console.WriteLine(" C - Clear the numbers");
                Console.WriteLine(" Q - Quit");

                Console.WriteLine("Enter your choice  ");
                choice = Convert.ToChar(Console.ReadLine());


                if (choice == 'P' || choice == 'p')
                {
                    if (numbers.Count == 0) Console.WriteLine("[] - the list is empty");
                    else
                    {
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            Console.WriteLine($"the number is {numbers[i]}");
                        }
                    }
                }


                else if (choice == 'A' || choice == 'a')
                {
                    Console.WriteLine("Enter a number to add  ");
                    double n1 = Convert.ToDouble(Console.ReadLine());
                    numbers.Add(n1);
                    Console.WriteLine($"{n1} added");
                }


                else if (choice == 'M' || choice == 'm')
                {
                    if (numbers.Count == 0) Console.WriteLine("Unable to calculate the mean - no data");
                    else
                    {
                        double sum = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            sum += numbers[i];
                        }
                        double mean = sum / numbers.Count;
                        Console.WriteLine($"the mean is {mean}");
                    }
                }


                else if (choice == 'S' || choice == 's')
                {
                    if (numbers.Count == 0) Console.WriteLine("Unable to determine the smallest number - list is empty");
                    else
                    {
                        int smallnum = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] < numbers[smallnum])
                            {
                                smallnum = i;
                            }
                        }
                        Console.WriteLine($"the smallest number is {numbers[smallnum]}");

                    }
                }



                else if (choice == 'L' || choice == 'l')
                {
                    if (numbers.Count == 0) Console.WriteLine("Unable to determine the largest number - list is empty");
                    else
                    {
                        int largenum = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] > numbers[largenum])
                            {
                                largenum = i;
                            }
                        }
                        Console.WriteLine($"the largest number is {numbers[largenum]}");
                    }
                }



                else if (choice == 'C' || choice == 'c')
                {
                    numbers.Clear();
                    Console.WriteLine("Numbers cleared");
                }
                else if (choice == 'Q' || choice == 'q')
                {
                    Console.WriteLine("Goodbye!");
                }
                else
                {
                    Console.WriteLine("Unknown selection, please try again");
                }


            }
            while (choice != 'Q' && choice != 'q');


        }
    }
}
