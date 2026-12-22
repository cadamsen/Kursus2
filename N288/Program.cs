using System;

namespace App2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Test1();
            Test2("a");
            Test3("a", 1);
            Test4();
            T4();
            Test5("a");
            T5("a");
            Console.WriteLine(Test6());
            T10(1);
            Console.WriteLine(T6());
            Console.WriteLine(Test7());
            Console.WriteLine(T7());
            Console.WriteLine(Test8(1));
            Console.WriteLine(T8(1));
            Console.WriteLine(Test9(1, 1));
            Console.WriteLine(T9(1, 1));
            Console.WriteLine(Test10(1));
            Console.WriteLine(T10(1));
            Console.Beep();
        }



        static Action T4 = () => Console.WriteLine($"I Test 4");


        static void Test4()
        {
            Console.WriteLine($"I Test 4");
        }

        static Action<string> T5 = txt => Console.WriteLine($"I Test 5 med {txt}");

        static void Test5(string txt)
        {
            Console.WriteLine($"I Test 5 med {txt}");
        }

        static Func<int> T6 = () => { Console.WriteLine($"I Test 6"); return 1; };

        static int Test6()
        {
            Console.WriteLine($"I Test 6");
            return 1;
        }

        static Func<int> T7 = () => 1;

        static int Test7()
        {
            return 1;
        }

        static Func<int, int > T8 = a => a;

        static int Test8(int a)
        {
            return a;
        }

        static Func<int, int, int> T9 = (a, b) => a + b;

        static int Test9(int a, int b)
        {
            return a + b;
        }

        static Predicate<int> T10 = a => a < 10;

        static bool Test10(int a)
        {
            return a < 10;
        }

        static void Test1()
        {
            Console.WriteLine("I Test 1 - a");
            Console.WriteLine("I Test 1 - b");
            Console.WriteLine("I Test 1 - c");
        }

        static void Test2(string txt)
        {
            Console.WriteLine($"I Test 2 med {txt} - a");
            Console.WriteLine($"I Test 2 med {txt} - b");
            Console.WriteLine($"I Test 2 med {txt} - c");
        }

        static void Test3(string txt, int n)
        {
            Console.WriteLine($"I Test 3 med {txt} og {n} - a");
            Console.WriteLine($"I Test 3 med {txt} og {n} - b");
            Console.WriteLine($"I Test 3 med {txt} og {n} - c");
        }
    }
}