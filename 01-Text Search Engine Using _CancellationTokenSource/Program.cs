namespace _01_Text_Search_Engine_Using__CancellationTokenSource
{
    internal class Program
    {
        static CancellationTokenSource cts= new CancellationTokenSource();
        static void Main(string[] args)
        {
            string longText = "Hello in MultiThreading program\n" +
                               "MultiThreading improve Performance\n" +
                               "but we must use it Wisely ...because\n" +
                               "it`s Also cause many proplems\n";
            string wordToFind = "program";

            string[] lines= longText.Split('\n');
            List<Thread> threads = new List<Thread>();

            for(int i=0;i<lines.Length ;i++)
            {
                int lineNumber = i;
                string currentLine= lines[lineNumber];

                Thread t = new Thread(()=>SearchInLine(currentLine,lineNumber,wordToFind,cts.Token));
                threads.Add(t);
                t.Start();

            }
            foreach(Thread t in threads)
            {
                t.Join();
            }

        }

        static void SearchInLine(string line ,int lineNumber,string word,CancellationToken token)
        {
            if (token.IsCancellationRequested) return;

            if(line.Contains(word))
            {
                Console.WriteLine($"Found '{word}' in line {lineNumber + 1}");
                cts.Cancel();
            }


        }






    }
}
