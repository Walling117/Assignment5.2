using System;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;

namespace Assignment5._2
{
    internal class Program
    {
        public static int ReturnLengthOfLastWord(string s)
        {          
            int count = 0;
            for (int i = s.Length-1; i > 0; i--)
            {
                if (s[i] == ' ')
                    return count;
                count++;
            }
            return count;
        }

        public static void Print_N_NaturalNumbers_Head(int n)
        {
            // Head recurrsion
            if(n == 0) return;
            Print_N_NaturalNumbers_Head(n-1);
            Console.WriteLine(n);
        }

        public static void Print_N_NaturalNumbers_Tail(int n) 
        {
            if (n == 0) return;
            Console.WriteLine(n);
            Print_N_NaturalNumbers_Tail(n - 1);
        }

       public static bool IsPalinDrome(string s)
        {
            if (s.Length <= 1)
                return true;

            if (s[0] != s[s.Length-1])
                return false;

            return (IsPalinDrome(s.Substring(1, s.Length - 2)));
        }




        //Given a non-empty array of integers nums, every element appears twice except for one.Find that single one.
        //You must implement a solution with a linear runtime complexity and use only constant extra space.
        public static int SingleNumber(int[] nums) // Leet Code question. Mine is not very optimal haha!
        {
            List<int> list = new List<int>();
            foreach (int num in nums)
            {
                if (list.Contains(num))
                {
                    list.Remove(num);
                }
                else
                    list.Add(num);
            }    
            
            return list[0];
        }
        static void Main(string[] args)
        {
           
            // --- TEST 1: Length of Last Word ---
            Console.WriteLine("--- 1. Testing ReturnLengthOfLastWord ---");
            string sentence = "fly me to the moon";
            Console.WriteLine($"Input String: \"{sentence}\"");
            int length = ReturnLengthOfLastWord(sentence);
            Console.WriteLine($"Result: {length}"); // Expected: 4
            Console.WriteLine("\nPress any key for the next test...");
            Console.ReadKey();
            Console.Clear();

            // --- TEST 2: Natural Numbers (Head Recursion) ---
            Console.WriteLine("--- 2. Testing Print_N_NaturalNumbers_Head ---");
            int n1 = 5;
            Console.WriteLine($"Input N: {n1}");
            Console.WriteLine("Output:");
            Print_N_NaturalNumbers_Head(n1); // Expected: 1 2 3 4 5
            Console.WriteLine("\nPress any key for the next test...");
            Console.ReadKey();
            Console.Clear();

            // --- TEST 3: Natural Numbers (Tail Recursion) ---
            Console.WriteLine("--- 3. Testing Print_N_NaturalNumbers_Tail ---");
            int n2 = 5;
            Console.WriteLine($"Input N: {n2}");
            Console.WriteLine("Output:");
            Print_N_NaturalNumbers_Tail(n2); // Expected: 5 4 3 2 1
            Console.WriteLine("\nPress any key for the next test...");
            Console.ReadKey();
            Console.Clear();

            // --- TEST 4: Is Palindrome ---
            Console.WriteLine("--- 4. Testing IsPalinDrome ---");

            string p1 = "racecar";
            string p2 = "hello";

            Console.WriteLine($"Is \"{p1}\" a palindrome? {IsPalinDrome(p1)}"); // Expected: True
            Console.WriteLine($"Is \"{p2}\" a palindrome? {IsPalinDrome(p2)}");   // Expected: False

            Console.WriteLine("\nPress any key for the next test...");
            Console.ReadKey();
            Console.Clear();

            // --- TEST 5: Single Number ---
            Console.WriteLine("--- 5. Testing SingleNumber ---");
            int[] nums = new int[] { 4, 1, 2, 1, 2 };
            Console.WriteLine($"Input Array: {{ 4, 1, 2, 1, 2 }}");

            int single = SingleNumber(nums);
            Console.WriteLine($"The single number is: {single}"); // Expected: 4

            Console.WriteLine("\nTests Complete. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
