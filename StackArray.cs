using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6._2
{
    internal class StackArray
    {
        private int[] data;
        private int top;
        public StackArray(int size)
        {
            data = new int[size];
            top = -1;
        }
        public bool IsEmpty()
        {
            return top == -1;
        }
        public bool IsFull()
        {
            return top == data.Length - 1;
        }
        public void Push(int val)
        {
            if (IsFull())
            {
                Console.WriteLine("Stack is full");
                return;
            }
            top++;
            data[top] = val;
        }
        public int Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty");
            }
            int val = data[top];
            top--;
            return val;
        }
    }
}
