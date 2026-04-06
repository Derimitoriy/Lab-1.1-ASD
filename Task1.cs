using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1._1_ASD
{
    public class ArrayQueue
    {
        private float[] array;
        private int head;
        private int tail;
        private int count;

        public ArrayQueue(int capacity)
        {
            array = new float[capacity];
            head = 0;
            tail = 0;
            count = 0;
        }

        public bool IsFull()
        {
            return count == array.Length;
        }

        public bool IsEmpty()
        {
            return count == 0;
        }

        public bool Enqueue(float item)
        {
            if (IsFull()) return false;

            array[tail] = item;
            tail = (tail + 1) % array.Length;
            count++;
            return true;
        }

        public float Dequeue()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Помилка: Черга порожня!");

            float item = array[head];
            head = (head + 1) % array.Length;
            count--;
            return item;
        }

        public void Print()
        {
            Console.Write("Вміст черги: ");
            if (IsEmpty())
            {
                Console.WriteLine("порожньо.");
                return;
            }

            int current = head;
            for (int i = 0; i < count; i++)
            {
                Console.Write($"{array[current]} ");
                current = (current + 1) % array.Length;
            }
            Console.WriteLine();
        }
    }
}
