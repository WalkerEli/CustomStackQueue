using System;

namespace CustomStackQueue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StackDriver();
            Console.WriteLine();
            QueueDriver();
        }

        private static void StackDriver()
        {
            var stack = new MyStack<int>(2);

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            Console.WriteLine("Stack:");
            Console.WriteLine($"Count: {stack.Count}");
            Console.WriteLine($"Peek: {stack.Peek()}");
            Console.WriteLine($"Pop: {stack.Pop()}");
            Console.WriteLine($"Count: {stack.Count}");

            stack.Clear();
            Console.WriteLine($"Count after Clear: {stack.Count}");

            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            Console.WriteLine("foreach:");
            foreach (var value in stack)
                Console.WriteLine(value);

            Try("Peek empty", () => stack.Peek());
            Try("Pop empty", () => stack.Pop());
        }

        private static void QueueDriver()
        {
            var queue = new MyQueue<int>(2);

            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);

            Console.WriteLine("Queue:");
            Console.WriteLine($"Count: {queue.Count}");
            Console.WriteLine($"Peek: {queue.Peek()}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()}");
            Console.WriteLine($"Count: {queue.Count}");

            queue.Clear();
            Console.WriteLine($"Count after Clear: {queue.Count}");

            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            Console.WriteLine("foreach:");
            foreach (var value in queue)
                Console.WriteLine(value);

            Try("Peek empty", () => queue.Peek());
            Try("Dequeue empty", () => queue.Dequeue());
        }

        private static void Try(string label, Action action)
        {
            try
            {
                action();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"{label}: {ex.Message}");
            }
        }
    }
}
