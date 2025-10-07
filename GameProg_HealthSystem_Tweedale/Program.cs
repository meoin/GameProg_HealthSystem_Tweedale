using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace GameProg_HealthSystem_Tweedale
{
    internal class Program
    {
        public static int health = 100;
        public static string healthStatus;
        public static int shield = 100;
        public static int lives = 3;
        public static int xp = 0;
        public static int level = 1;

        static void Main(string[] args)
        {
            UnitTestHealthSystem();
            UnitTestXPSystem();;

            // The unit tests for XP all only cover single level ups (1->2, 2->3, etc) but none are provided that multiple levels can be gained from a single level up
            // This is a worthwhile test to include in my opinion, as its easy to only run "check for level up and level up if so" code once and then overlook extra XP that could lead to more levels
            Debug.WriteLine("Testing multiple level-ups from one single EXP gain...");
            xp = 0;
            level = 1;
            IncreaseXP(399);
            Debug.Assert(xp == 99);
            Debug.Assert(level == 3);
            Debug.WriteLine("Multiple level ups passes unit testing");
        }

        static void ShowHUD() 
        {
            Console.WriteLine($"Health: {health}% ({GetHealthStatus(health)}) | Shield: {shield} | Lives: {lives} | Level: {level} ({xp} XP)");
        }

        static void TakeDamage(int damage) 
        {
            Debug.WriteLine($"Player about to take {damage} hit points of damage...");

            if (damage < 0)
            {
                Debug.WriteLine("Damage cannot be a negative number!");
                return;
            }
            else 
            {
                if (shield >= damage)
                {
                    shield -= damage;
                }
                else 
                {
                    health = Math.Max(0, health - (damage - shield));
                    shield = 0;
                }
            }
        }

        static void Heal(int heal) 
        {
            Debug.WriteLine($"Player about to heal {heal} hit points...");

            if (heal < 0)
            {
                Debug.WriteLine("Healing cannot be a negative number!");
                return;
            }
            else 
            {
                health = Math.Min(100, health + heal);
            }
        }

        static void RegenerateShield(int regen) 
        {
            Debug.WriteLine($"Player about to regen {regen} shield hit points...");

            if (regen < 0)
            {
                Debug.WriteLine("Shield regen cannot be a negative number!");
                return;
            }
            else
            {
                shield = Math.Min(100, shield + regen);
            }
        }

        static void Revive() 
        {
            Debug.WriteLine($"Player about to revive with {lives} lives...");

            if (lives > 0)
            {
                health = 100;
                shield = 100;
                lives--;
            }
            else 
            {
                Debug.WriteLine("You're out of lives, bozo! You can't revive!");
            }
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

        static void IncreaseXP(int xpGain) 
        {
            Debug.WriteLine($"Player about to gain {xpGain} xp...");

            xp += xpGain;

            CheckForLevelUp();
        }

        static void CheckForLevelUp() 
        {
            int xpRequiredToLevel = (level * 100);

            Debug.WriteLine($"Player has {xp} xp and required {xpRequiredToLevel} xp to level up...");

            if (xp >= xpRequiredToLevel)
            {
                Debug.WriteLine($"Player about to level up from level {level} since they have {xp} xp...");

                level++;
                xp = xp - xpRequiredToLevel;
                CheckForLevelUp();
            }
        }

        static void UnitTestHealthSystem()
        {
            Debug.WriteLine("Unit testing Health System started...");

            // TakeDamage()

            // TakeDamage() - only shield
            shield = 100;
            health = 100;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield and health
            shield = 10;
            health = 100;
            lives = 3;
            TakeDamage(50);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 60);
            Debug.Assert(lives == 3);

            // TakeDamage() - only health
            shield = 0;
            health = 50;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 40);
            Debug.Assert(lives == 3);

            // TakeDamage() - health and lives
            shield = 0;
            health = 10;
            lives = 3;
            TakeDamage(25);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield, health, and lives
            shield = 5;
            health = 100;
            lives = 3;
            TakeDamage(110);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            TakeDamage(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Heal()

            // Heal() - normal
            shield = 0;
            health = 90;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 95);
            Debug.Assert(lives == 3);

            // Heal() - already max health
            shield = 90;
            health = 100;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // Heal() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            Heal(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // RegenerateShield()

            // RegenerateShield() - normal
            shield = 50;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 60);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - already max shield
            shield = 100;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            RegenerateShield(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Revive()

            // Revive()
            shield = 0;
            health = 0;
            lives = 2;
            Revive();
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 1);

            Debug.WriteLine("Unit testing Health System completed.");
            Console.Clear();
        }

        static void UnitTestXPSystem()
        {
            Debug.WriteLine("Unit testing XP / Level Up System started...");

            // IncreaseXP()

            // IncreaseXP() - no level up; remain at level 1
            xp = 0;
            level = 1;
            IncreaseXP(10);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 1);

            // IncreaseXP() - level up to level 2 (costs 100 xp)
            xp = 0;
            level = 1;
            IncreaseXP(105);
            Debug.Assert(xp == 5);
            Debug.Assert(level == 2);

            // IncreaseXP() - level up to level 3 (costs 200 xp)
            xp = 0;
            level = 2;
            IncreaseXP(210);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 3);

            // IncreaseXP() - level up to level 4 (costs 300 xp)
            xp = 0;
            level = 3;
            IncreaseXP(315);
            Debug.Assert(xp == 15);
            Debug.Assert(level == 4);

            // IncreaseXP() - level up to level 5 (costs 400 xp)
            xp = 0;
            level = 4;
            IncreaseXP(499);
            Debug.Assert(xp == 99);
            Debug.Assert(level == 5);

            Debug.WriteLine("Unit testing XP / Level Up System completed.");
            Console.Clear();
        }
    }
}
