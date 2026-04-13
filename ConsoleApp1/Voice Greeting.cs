using System.Media;
using NAudio.Wave;

namespace CyberBotApp
{
    public static class AudioPlayer
    {
        public static void PlayGreeting()
        {
            try
            {
                using(var audioFile = new AudioFileReader("C:\\Users\\Student\\source\\repos\\POE part 1\\kyuygguiggjygugghihgiuhg\\ConsoleApp1\\ConsoleApp1\\WhatsApp-Audio-2026-04-13-at-12.52.36.wav"))
                using (var outputDevice = new WaveOutEvent())
                while (outputDevice.PlaybackState == PlaybackState.Playing)
                    {
                        System.Threading.Thread.Sleep(100);

                    }
            }
            catch (Exception)
            {
                System.Console.WriteLine("Audio could not be played.");
            }
        }
    }
}