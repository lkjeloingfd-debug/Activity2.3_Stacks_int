using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Activity2._3_Stacks_int
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to my stacks\nEnter what you want to do\n1-PUSH\n2-POP\n3-SEARCH\n4-PEEK\n5-DISPLAY\n6-COUNT\n7-EXIT");
            int uInput;
            Stack<int> stack = new Stack<int>();

            do
            {
                uInput = Convert.ToInt32(Console.ReadLine());
                switch (uInput)
                {
                    case 1:
                        Console.Write("enter a number to push: ");
                        int push = Convert.ToInt32(Console.ReadLine());
                        stack.Push(push);
                        Console.WriteLine($"pushed[{push}]");
                        break;
                    case 2:
                        Console.WriteLine($"popping[{stack.Pop()}]");
                        break;
                    case 3:
                        Console.WriteLine(" Enter A Stacks To The Searched: ");
                        int num = Convert.ToInt32(Console.ReadLine());
                        if (stack.Contains(num))
                        {
                            Console.WriteLine($"The Stack Number [{num}] is found");
                        }
                        else
                        {
                            Console.WriteLine($"The Stack Number [{num}] is not found");
                        }
                        break;
                    case 4:
                        Console.WriteLine($"peek[{stack.Peek()}]");
                        break;
                    case 5:                        
                        if (stack.Count == 0)
                        {
                            Console.WriteLine("Stack is empty");
                            break;
                        }
                        else 
                        {
                            print(stack);
                            break;
                        }
                    case 6:
                        Console.WriteLine($"count[{stack.Count}]");
                        break;
                    default:
                        Console.WriteLine("eciting stacks....");
                        break;
                }

                if (uInput != 7)
                {
                    Console.WriteLine("\nWelcome to my stacks");
                    Console.WriteLine("Enter what you want to do\n1-PUSH\n2-POP\n3-SEARCH\n4-PEEK\n5-DISPLAY\n6-COUNT\n7-EXIT");
                }
            } while (uInput !=7);//ai used for !=7 to exit the loop
            Console.ReadKey();
        }
        private static void print (Stack<int> stack)
        {
            foreach (int item in stack)
            {
                Console.WriteLine($"[{item}]");
            }
        }

    }
}
