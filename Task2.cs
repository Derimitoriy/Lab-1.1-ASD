using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1._1_ASD
{
    public class Node
    {
        public string Data { get; set; }
        public Node Next { get; set; }
        public Node Prev { get; set; }

        public Node(string data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }

    public class DoublyLinkedList
    {
        private Node head;
        private Node tail;

        public bool IsEmpty()
        {
            return head == null;
        }

        public void AddLast(string data)
        {
            Node newNode = new Node(data);
            if (IsEmpty())
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }

        public string RemoveFirst()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Помилка: Список порожній!");

            string data = head.Data;
            head = head.Next;

            if (head != null)
                head.Prev = null;
            else
                tail = null;

            return data;
        }

        public void Print()
        {
            Console.Write("Вміст списку: ");
            if (IsEmpty())
            {
                Console.WriteLine("порожньо.");
                return;
            }

            Node current = head;
            while (current != null)
            {
                Console.Write($"[{current.Data}] ");
                current = current.Next;
            }
            Console.WriteLine();
        }
        public void RemoveOddLengthElements()
        {
            Node current = head;
            while (current != null)
            {
                Node nextNode = current.Next;

                if (current.Data.Length % 2 != 0) 
                {
                 
                    if (current.Prev != null)
                        current.Prev.Next = current.Next;
                    else
                        head = current.Next;

                    if (current.Next != null)
                        current.Next.Prev = current.Prev;
                    else
                        tail = current.Prev;
                }

                current = nextNode;
            }
        }

        
        public Node GetHead() => head;
    }
}
