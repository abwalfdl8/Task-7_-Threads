namespace _01_Text_Search_Engine
{
    internal class Program
    {
        static bool Found = false;
        static object locker = new object();
        static void Main(string[] args)
        {

            string longText = "Hello in MultiThreading program\n"+
                               "MultiThreading improve Performance\n"+
                               "but we must use it Wisely ...because\n"+
                               "it`s Also cause many proplems\n";

           string wordToFind = "Performance";

           string[] lines=  longText.Split('\n');

           List<Thread> threads = new List<Thread>();


           for(int i=0; i< lines.Length ;i++)
            {
                int lineNumber = i;
                string currentLine= lines[lineNumber];

                Thread t = new Thread(()=>SearchInLine(currentLine,lineNumber,wordToFind));
                threads.Add(t);
                t.Start();
            }
            foreach(Thread t in threads)
            {
                t.Join();
            }
          
        }

        static void SearchInLine(string line ,int lineNumber,string word)
        {
            if (Found) return;

            if(line.Contains(word))
            {
                 lock(locker)
                 {
                        if (!Found)
                        {
                            Found = true;
                            Console.WriteLine($"Found Word '{word}' in Line {lineNumber + 1}");
                        }
                 }
            }

        }




    }
}
