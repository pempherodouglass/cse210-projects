using System;
using System.Collections.Generic;

public class BodyScanActivity : Activity
{
    private List<string> _bodyAreas;

    public BodyScanActivity()
        : base("Body Scan Activity",
               "This activity will help you release physical tension by focusing your attention on different parts of your body one at a time.")
    {
        _bodyAreas = new List<string>
        {
            "your forehead and eyes",
            "your jaw and neck",
            "your shoulders and upper back",
            "your arms and hands",
            "your stomach and lower back",
            "your legs and feet"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        int index = 0;

        while (DateTime.Now < endTime)
        {
            string area = _bodyAreas[index % _bodyAreas.Count];
            Console.WriteLine();
            Console.Write($"Focus on {area} and let go of any tension... ");
            ShowCountDown(5);
            Console.WriteLine();
            index++;
        }

        DisplayEndingMessage();
    }
}
