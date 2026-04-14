using System;

namespace ASDLabs.Labs.Lab2
{
    internal class Lab2Main
    {
        private static void TransferReversed(CharQueue source, CharQueue destination)
        {
            if (source.IsEmpty()) return;

            char current = source.Dequeue();
            TransferReversed(source, destination);
            destination.Enqueue(current);
        }

        public static void TestLab2()
        {
            Console.Write(" n (n > 0): ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;

            CharQueue q1 = new CharQueue();
            CharQueue q2 = new CharQueue();

            for (int i = 0; i < n; i++)
            {
                char c = Console.ReadKey().KeyChar;
                Console.WriteLine();
                q1.Enqueue(c);
            }

            Console.WriteLine("\nQueue 1:");
            q1.Print();
            Console.WriteLine("Queue 2:");
            q2.Print();

            TransferReversed(q1, q2);

            Console.WriteLine("\n After transfering");
            Console.WriteLine("Queue 1:");
            q1.Print();
            Console.WriteLine("Queue 2 (reversed):");
            q2.Print();

            q1.Clear();
            q2.Clear();
        }
    }
}
