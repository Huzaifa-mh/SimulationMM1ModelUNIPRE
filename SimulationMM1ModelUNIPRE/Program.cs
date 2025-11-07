using System;
using System.IO;
internal class Program
{

class MM1QueueSimulation
{
    const int Q_LIMIT = 100; // Limit on queue length
    const int BUSY = 1;
    const int IDLE = 0;

    static int nextEventType, numCustsDelayed, numDelaysRequired, numEvents, numInQ, serverStatus;
    static double areaNumInQ, areaServerStatus, meanInterarrival, meanService, simTime, timeLastEvent, totalOfDelays;
    static double[] timeArrival = new double[Q_LIMIT + 1];
    static double[] timeNextEvent = new double[4];
    static Random rand = new Random();

    static void Main()
    {
        // Input parameters
        Console.Write("Enter mean interarrival time: ");
        meanInterarrival = double.Parse(Console.ReadLine());
        Console.Write("Enter mean service time: ");
        meanService = double.Parse(Console.ReadLine());
        Console.Write("Enter number of customers: ");
        numDelaysRequired = int.Parse(Console.ReadLine());

        Initialize();

        while (numCustsDelayed < numDelaysRequired)
        {
            Timing();
            UpdateTimeAvgStats();

            switch (nextEventType)
            {
                case 1: Arrive(); break;
                case 2: Depart(); break;
            }
        }

        Report();
    }

    static void Initialize()
    {
        simTime = 0.0;
        serverStatus = IDLE;
        numInQ = 0;
        timeLastEvent = 0.0;

        numCustsDelayed = 0;
        totalOfDelays = 0.0;
        areaNumInQ = 0.0;
        areaServerStatus = 0.0;

        timeNextEvent[1] = simTime +
                      Expon(meanInterarrival);
        timeNextEvent[2] = double.MaxValue;

        numEvents = 2;
    }

    static void Timing()
    {
        double minTimeNextEvent = double.MaxValue;
        nextEventType = 0;

        for (int i = 1; i <= numEvents; ++i)
        {
            if (timeNextEvent[i] < minTimeNextEvent)
            {
                minTimeNextEvent = timeNextEvent[i];
                nextEventType = i;
            }
        }

        if (nextEventType == 0)
        {
            Console.WriteLine("Event list empty at time: " 
                + simTime);
            Environment.Exit(0);
        }

        simTime = minTimeNextEvent;
    }

    static void Arrive()
    {
        timeNextEvent[1] = simTime + Expon(meanInterarrival);

        if (serverStatus == BUSY)
        {
            numInQ++;
            if (numInQ > Q_LIMIT)
            {
                Console.WriteLine("Overflow at time: " + simTime);
                Environment.Exit(0);
            }
            timeArrival[numInQ] = simTime;
        }
        else
        {
            double delay = 0.0;
            totalOfDelays += delay;
            numCustsDelayed++;
            serverStatus = BUSY;
            timeNextEvent[2] = simTime + Expon(meanService);
        }
    }

    static void Depart()
    {
        if (numInQ == 0)
        {
            serverStatus = IDLE;
            timeNextEvent[2] = double.MaxValue;
        }
        else
        {
            numInQ--;
            double delay = simTime - timeArrival[1];
            totalOfDelays += delay;
            numCustsDelayed++;
            timeNextEvent[2] = simTime + Expon(meanService);
            for (int i = 1; i <= numInQ; i++)
                timeArrival[i] = timeArrival[i + 1];
        }
    }

    static void UpdateTimeAvgStats()
    {
        double timeSinceLastEvent = simTime - timeLastEvent;
        timeLastEvent = simTime;
        areaNumInQ += numInQ * timeSinceLastEvent;
        areaServerStatus += serverStatus * timeSinceLastEvent;
    }

    static void Report()
    {
        Console.WriteLine("\n--- Simulation Report ---");
        Console.WriteLine($"Average delay in queue: {totalOfDelays / numCustsDelayed:F3}");
        Console.WriteLine($"Average number in queue: {areaNumInQ / simTime:F3}");
        Console.WriteLine($"Server utilization: {areaServerStatus / simTime:F3}");
        Console.WriteLine($"Time simulation ended: {simTime:F3}");
    }

    static double Expon(double mean)
    {
        return -mean * Math.Log(rand.NextDouble());
    }
}

}