using System;
using System.Threading;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing Activity", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {      
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while(DateTime.Now < endTime)
        {
            int inhaleSeconds = Math.Min(4, (int)Math.Ceiling((endTime-DateTime.Now).TotalSeconds));
            if (inhaleSeconds <= 0)
            {
                break;
            }

            Console.Write("Breathe in...");
            ShowBreathingBar(inhaleSeconds, expanding : true);
            Console.WriteLine();
            
            int exhaleSeconds = Math.Min(6, (int)Math.Ceiling((endTime-DateTime.Now).TotalSeconds));
            if (exhaleSeconds <= 0)
            {
                break;
            }
            Console.Write("Now breathe out....");
            ShowBreathingBar(exhaleSeconds, expanding : false);
            Console.WriteLine("\n");
        }

        DisplayEndingMessage();    
    }

    public void ShowBreathingBar(int seconds, bool expanding)
    {
        for(int i = seconds;i > 0; i--)
        {
            int barLength = expanding?(seconds - i +1)*2:i*2;
            string bar = new string('▓', barLength).PadRight(seconds * 2, '░');
            string display = $"{i}[{bar}]";

            Console.Write(display);
            Thread.Sleep(1000);

            for(int j = 0; j < display.Length; j++)
            {
                Console.Write("\b \b");
            }
        }
    }
        
}