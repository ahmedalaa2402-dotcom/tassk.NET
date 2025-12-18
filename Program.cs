using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tassk.NET
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            string input;
            while (true)
            {
                Console.WriteLine("Enter input");
                input = Console.ReadLine().ToLower();
                if (input == "quit")
                {
                    Console.WriteLine("Exciting program");
                }
                else if (input == "print")
                {
                    Console.WriteLine("enter to add numebrs");
                    int value = int.Parse(Console.ReadLine());
                    numbers.Add(value);
                    Console.WriteLine("number  is add");

                }
                else if (input == "clear")
                {
                    numbers.Clear();
                    Console.WriteLine("list is clear");

                }
                else if (input == "find")
                {
                    Console.WriteLine("enter number to search ");
                    int value = int.Parse(Console.ReadLine());
                    bool found = false;
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        if (numbers[i] == value)
                        {
                            found = true;
                            break;

                        }
                        if (found)
                            Console.WriteLine("number found");
                        else
                            Console.WriteLine("number not found");
                    }

                }
                else if (input.StartsWith("display"))
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("list is empty");
                        continue;
                    }
                    string[] parts = input.Split(' ');
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("specifiy largest or small or mean");

                    }
                    else if (parts[1] == "mean")
                    {
                        int sum = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            sum += numbers[i];
                            double mean = (double)sum / numbers.Count;
                            Console.WriteLine("mean" + mean);
                        }
                    }
                    else if (parts[1] == "largest")
                    {
                        int largest = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] > largest)
                                largest = numbers[i];
                        }
                        Console.WriteLine("largest:" + largest);
                    }
                    else if (parts[1] == "smallest")
                    {
                        int smallest = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] < smallest)
                                smallest = numbers[i];
                        }
                        Console.WriteLine("largest:" + smallest);
                    }
                    else
                    {
                        Console.WriteLine("unknown display option");

                    }


                }
                else
                {
                    Console.WriteLine("Invalid operation.");

                }

            }

        }
    }
    }
