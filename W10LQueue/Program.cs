using System;

public class Program
{
    public static void Main()
    {
        // 1) Run unit tests
        Tests.RunAllTests();

        // 2) Run performance experiments
        Performance.Run();

        // 3) Run capacity growth experiment
        CapacityTest.Run();

        Console.WriteLine("\nDone. Press any key to exit...");
        Console.ReadKey();
    }
}
