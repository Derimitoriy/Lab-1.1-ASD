using Lab_1._1_ASD;
using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;


namespace project 
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ЗАВДАННЯ 1");
            ArrayQueue queue = new ArrayQueue(5);
            queue.Enqueue(1.35f);
            queue.Enqueue(2.5f);
            queue.Enqueue(51.7f);
            queue.Enqueue(578.2f);
            queue.Print();

            Console.WriteLine("Два елементи видалено");
            queue.Dequeue();
            queue.Dequeue();
            queue.Print();

            Console.WriteLine(" ЗАВДАННЯ 2");
            DoublyLinkedList list = new DoublyLinkedList();
            list.AddLast("12");
            list.AddLast("123");
            list.AddLast("4567");
            list.AddLast("8");
            list.Print();

            Console.WriteLine("Перший елемент видалено.");
            list.RemoveFirst();
            list.Print();

            Console.WriteLine("\n ЗАВДАННЯ 3");
            DoublyLinkedList task3List = new DoublyLinkedList();
            ArrayQueue task3Queue = new ArrayQueue(10);

            task3List.AddLast("24");     
            task3List.AddLast("123");    
            task3List.AddLast("8888");  
            task3List.AddLast("7");      
            task3List.AddLast("15");     

            Console.WriteLine("До обробки:");
            task3List.Print();

            task3List.RemoveOddLengthElements();

            Node current = task3List.GetHead();
            while (current != null)
            {
                float sum = 0;
                foreach (char digit in current.Data)
                {
                    sum += (float)char.GetNumericValue(digit);
                }
                float average = sum / current.Data.Length;

                task3Queue.Enqueue(average); 
                current = current.Next;
            }

            Console.WriteLine("\nРезультат: ");
            Console.Write("Список після видалення непарних: ");
            task3List.Print();
            Console.Write("Черга середніх арифметичних: ");
            task3Queue.Print();

        }
    }
}