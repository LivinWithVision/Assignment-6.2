using System.Security.Cryptography.X509Certificates;

namespace Assignment_6._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StackArray myStack = new StackArray(25);
            myStack.Push(12);
            myStack.Push(23);
            myStack.Push(34);
            myStack.Pop();


            int[] nums = { 1, 2, 3, 4, 5 };
            int[] answer = FindProduct(nums);
            Console.Write("Products: ");
            foreach (int val in answer)
            {
                Console.Write(val + " ");
            }
        }

        public static int[] FindProduct(int[] nums)
        {
            int[] answer = new int[nums.Length];
            for (int i = 0; i < nums.Length; i++)
            {
                int product = 1;
                for (int j = 0; j < nums.Length; j++)
                {
                    if (i != j)
                    {
                        product *= nums[j];
                    }
                }
                answer[i] = product;
            }
            return answer;
        }
    }
}
