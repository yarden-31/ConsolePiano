namespace ConsolePiano
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n--- Mission 3: Console Piano ---");
            RunMission3();
        }

        //-----------------------------------------------

        public static void RunMission3()
        {
            Dictionary<string, int> noteFrequencies = new Dictionary<string, int>()
            {
                {"B3", 247}, {"C4", 262}, {"C4S", 277}, {"D4", 294}, {"D4S", 311},
                {"E4", 330}, {"F4", 349}, {"F4S", 370}, {"G4", 392}, {"G4S", 415},
                {"A4", 440}, {"A4S", 466}, {"B4", 494}, {"R", 400 }
            };

            List<string> song = new List<string>()
            {
                "E4", "E4", "G4", "E4", "R", "D4", "C4", "B4", "R",
                "E4", "E4", "G4", "E4", "R", "D4", "C4", "B4", "D4", "C4", "B4", "R", 
                "E4", "E4", "G4", "E4", "R", "D4", "C4", "B4"
            };

            Console.WriteLine("RunMission3() is not implemented yet.");
            Play(noteFrequencies, song);

        }

        //-----------------------------------------------

        public static void Play(Dictionary<string, int> noteFrequencies, List<string> song)
        {
            int songLength = song.Count;
            for (int i = 0; i < songLength; i++)
            {
                string currentNote = song[i];
                int frequency = noteFrequencies[currentNote];
                int noteDuration = 300;
                int restDuration = 400;

                if (currentNote == "R")
                {
                    Thread.Sleep(restDuration);
                }

                if (currentNote != "R")
                {
                    Console.Beep(frequency, noteDuration);
                }
            }
        }
    }
}
