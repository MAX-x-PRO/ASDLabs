using System;

namespace ASDLabs.Labs.Lab2
{
    internal class CharQueue
    {
        private Node head;
        private Node tail;

        public bool IsEmpty() => head == null;

        public void Enqueue(char data)
        {
            Node newNode = new Node(data);
            if (tail != null) tail.Next = newNode;
            tail = newNode;
            if (head == null) head = newNode;
        }

        public char Dequeue()
        {
            if (IsEmpty()) throw new InvalidOperationException("Queue is empty");
            char data = head.Data;
            head = head.Next;
            if (head == null) tail = null;
            return data;
        }

        public void Print()
        {
            if (IsEmpty())
            {
                Console.WriteLine("[Empty]");
                return;
            }
            Node current = head;
            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }

        public void Clear()
        {
            head = null;
            tail = null;
        }
    }
}
