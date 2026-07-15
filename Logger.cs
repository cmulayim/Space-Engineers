using System.IO;

namespace FSD_Animation_Patch
{
    internal static class Logger
    {
        private const string LogFile = @"D:\Projects\FSDAnimationPatch.txt";

        public static void Log(string text)
        {
            File.AppendAllText(LogFile, text + "\r\n");
        }
    }
}