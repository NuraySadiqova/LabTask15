namespace LabTask15
{
    internal class Program
    {
        static async Task Main()
        {
            #region thread
            //Thread t1 = new Thread(() =>
            //{
            //    for (int i = 1; i <= 5; i++)
            //    {
            //        Console.WriteLine("Fast: " + i);
            //    }
            //});
            //Thread t2 = new Thread(() =>
            //{
            //    for (int i = 1; i <= 5; i++)
            //    {
            //        Console.WriteLine("Slow: " + i);
            //        Thread.Sleep(500);
            //    }
            //});

            //t1.Start();
            //t2.Start();


            //Console.WriteLine("Bitti!");
            #endregion 

            //Task t1 = Task.Run(() =>
            //{
            //    int sum = 0;
            //    for (int i = 1; i <= 5; i++)
            //    {
            //        sum += i;
            //        Console.WriteLine($"{i} toplanır");
            //        Task.Delay(400).Wait();
            //    }

            //    Console.WriteLine(sum);

            //});
            //t1.Wait();
            //Console.WriteLine($"Bitdi");




            //Task t1 = Task.Run(() => 
            //{ 
            //    int sum = 0;
            //    for (int i = 0; i <= 5; i++)
            //    {
            //        sum += i;
            //        Console.WriteLine( $"Toplanir");
            //        Task.Delay( 200 ).Wait();
            //    }
            //});



            //Task t2 = Task.Run(() =>
            //{
            //    int fakt = 1;
            //    for(int i = 1;i <= 5; i++)
            //    {
            //        fakt *= i;
            //        Console.WriteLine($"Faktorial hesablanir");
            //        Task.Delay( 200 ).Wait();
            //    }
            //});

            //Task.WaitAll( t1,t2 );
            

            Numbers numbers = new Numbers();
            await numbers.BigNum();
        }

    }
}
