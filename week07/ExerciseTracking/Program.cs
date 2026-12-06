using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the ExerciseTracking Project.");
        Console.WriteLine();

        List<Activity> activities = new List<Activity>();

        Running run1 = new Running("03 Nov 2022", 30, 4.8);
        Cycling bike1 = new Cycling("04 Nov 2022", 45, 18.5);
        Swimming swim1 = new Swimming("05 Nov 2022", 40, 20);

        activities.Add(run1);
        activities.Add(bike1);
        activities.Add(swim1);

        foreach (Activity a in activities)
        {
            Console.WriteLine(a.GetSummary());
        }
    }
}
