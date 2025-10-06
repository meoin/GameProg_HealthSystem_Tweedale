using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg_HealthSystem_Tweedale
{
    internal class Program
    {
        public static int health = 100;
        public static string healthStatus;
        public static int shield = 100;
        public static int lives = 3;


        static void Main(string[] args)
        {
            health = -1;
            ShowHUD();
        }

        static void ShowHUD() 
        {
            Console.WriteLine($"Health: {health}% ({GetHealthStatus(health)}) | Shield: {shield} | Lives: {lives}");
        }

        static string GetHealthStatus(int hp) 
        {
            if (hp == 100) return "Perfect Health";
            else if (hp >= 90) return "Healthy";
            else if (hp >= 75) return "Okay";
            else if (hp >= 50) return "Hurt";
            else if (hp > 10) return "Badly Hurt";
            else if (hp == 0) return "Dead";
            else return "Imminent Danger";
        }
    }
}
