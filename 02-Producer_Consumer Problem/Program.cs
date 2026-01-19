namespace _02_Producer_Consumer_Problem
{
    internal class Program
    {
        static Queue<int> queue = new Queue<int>();
        static int maxSize = 3;
        static SemaphoreSlim itemsCount = new SemaphoreSlim(0);//count of items
        static SemaphoreSlim SlotsCount = new SemaphoreSlim(maxSize);//Avalible slots
        static object locker = new object();
        static void Produce(int item)
        {

            //lock (locker)
            //{
            //    while (queue.Count == maxSize)
            //    {
            //        Monitor.Wait(locker);
            //    }
            //    queue.Enqueue(item);
            //    Console.WriteLine($"Produced: {item}");
            //    Monitor.Pulse(locker);
            //}

            SlotsCount.Wait();
            lock (locker)
            {
                queue.Enqueue(item);
                Console.WriteLine($"Produced: {item}\tQueueCount: {queue.Count}");
            }
            itemsCount.Release();
        }
        static void Consume()
        {
            //int item;
            //lock (locker)
            //{
            //    while(queue.Count==0)
            //    {
            //        Monitor.Wait(locker); 
            //    }
            //    queue.Dequeue();
            //    Console.WriteLine($"consumed: {item}");
            //    Monitor.Pulse(locker);
            //}
            int item;
            itemsCount.Wait();
            lock (locker)
            {
                item = queue.Dequeue();
                Console.WriteLine($"consumed: {item}\tQueueCount: {queue.Count}");
            }
           SlotsCount.Release();

        }
        static void Main(string[] args)
        {
            Thread producer = new Thread(()=>
            {
                for(int i = 1;i<=10;i++)
                {
                    Produce(i);
                    Thread.Sleep(500);
                }

            });

            Thread consumer = new Thread(() =>
            {
                for (int i = 1; i <= 10; i++)
                {
                    Consume();
                    Thread.Sleep(800);
                }

            });

            producer.Start();
            consumer.Start();

            producer.Join();
            consumer.Join();

            Console.WriteLine("Done !");
        }

    }
}
