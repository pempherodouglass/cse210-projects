// Exceeding Requirements:
// 1. Added a fourth activity class (BodyScanActivity) to help users relax physical tension.
// 2. Added a simple activity counter that tracks how many times each activity was completed
//    during the session and saves/loads the log to a text file ("activity_log.txt").
// 3. Ensured random prompts and questions are not repeated until all items in the list
//    have been used at least once during the session.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Mindfulness Project.");
        Thread.Sleep(1500);

        Dictionary<string, int> activityCounts = LoadActivityLog();
        string choice = "";

        while (choice != "6")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start body scan activity");
            Console.WriteLine("  5. View activity log");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                RecordActivity(activityCounts, "Breathing Activity");
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                RecordActivity(activityCounts, "Reflecting Activity");
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                RecordActivity(activityCounts, "Listing Activity");
            }
            else if (choice == "4")
            {
                BodyScanActivity bodyScan = new BodyScanActivity();
                bodyScan.Run();
                RecordActivity(activityCounts, "Body Scan Activity");
            }
            else if (choice == "5")
            {
                DisplayActivityLog(activityCounts);
            }
        }

        SaveActivityLog(activityCounts);
    }

    static void RecordActivity(Dictionary<string, int> counts, string activityName)
    {
        if (counts.ContainsKey(activityName))
        {
            counts[activityName]++;
        }
        else
        {
            counts[activityName] = 1;
        }
    }

    static void DisplayActivityLog(Dictionary<string, int> counts)
    {
        Console.Clear();
        Console.WriteLine("Completed Activities Log:");
        Console.WriteLine();

        if (counts.Count == 0)
        {
            Console.WriteLine("No activities completed yet.");
        }
        else
        {
            foreach (KeyValuePair<string, int> entry in counts)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value} time(s)");
            }
        }

        Console.WriteLine();
        Console.Write("Press enter to return to the menu.");
        Console.ReadLine();
    }

    static Dictionary<string, int> LoadActivityLog()
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        string fileName = "activity_log.txt";

        if (File.Exists(fileName))
        {
            string[] lines = File.ReadAllLines(fileName);
            foreach (string line in lines)
            {
                string[] parts = line.Split(':');
                if (parts.Length == 2)
                {
                    counts[parts[0]] = int.Parse(parts[1]);
                }
            }
        }

        return counts;
    }

    static void SaveActivityLog(Dictionary<string, int> counts)
    {
        List<string> lines = new List<string>();

        foreach (KeyValuePair<string, int> entry in counts)
        {
            lines.Add($"{entry.Key}:{entry.Value}");
        }

        File.WriteAllLines("activity_log.txt", lines);
    }
}
