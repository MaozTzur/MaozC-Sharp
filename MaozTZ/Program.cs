using Microsoft.VisualBasic;
using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using static System.Net.Mime.MediaTypeNames;

namespace MaozTZ
{
    public enum Weapons
    {
        Sword,
        PoisionedKnife,
        Bow,
        Wand
    }

    public enum GameDifficulty
    {
        Easy,
        Normal,
        Hard
    }

    class GameSettings
    {
        Random rand = new Random();

        public GameDifficulty difficulty;
        private int potionCounter;

        public Weapons Weapon;
        public int arrowCounter = 3;

        Dictionary<Weapons, (float miss, float crit, int minDamage, int maxDamage)> WeaponStats =
            new Dictionary<Weapons, (float miss, float crit, int minDamage, int maxDamage)>()
        {
            {Weapons.Sword,(0.10f,0.20f,9,13)},
            {Weapons.Bow,(0.15f,0.30f,6,9)},
            {Weapons.PoisionedKnife,(0.05f,0.10f,1,3)},
            {Weapons.Wand,(0.20f,0.40f,12,16)}
        };

        Dictionary<GameDifficulty, int> PotionCap = new Dictionary<GameDifficulty, int>()
        {
            {GameDifficulty.Easy,5},
            {GameDifficulty.Normal,4},
            {GameDifficulty.Hard,3}
        };

        public int ArrowCounter
        {
            get { return arrowCounter; }
            set
            {
                if (value < 0)
                {
                    value = 0;
                    arrowCounter = value;
                }
                else
                {
                    arrowCounter = value;
                }
            }
        }

        public int PotionCounter
        {
            get { return potionCounter; }
            set
            {
                if (value > PotionCap[difficulty])
                {
                    value = PotionCap[difficulty];
                    Console.WriteLine($"\n[!] You can hold up to {value} potion [!]\n");
                    potionCounter = value;
                }
                else if (value < 0)
                {
                    value = 0;
                    potionCounter = value;
                }
                else
                {
                    potionCounter = value;
                }
            }
        }

        public bool MissedAttack(Weapons Weapon)
        {
            return rand.NextDouble() < WeaponStats[Weapon].miss;
        }

        public bool CritAttack(Weapons Weapon)
        {
            return rand.NextDouble() < WeaponStats[Weapon].crit;
        }

        public float Damage(Weapons Weapon)
        {
            float damage;

            if (MissedAttack(Weapon))
            {
                damage = 0;
                Console.WriteLine($"\n[!] Attack Was Missed [!]\n");
                return damage;
            }
            else
            {
                var range = WeaponStats[Weapon];
                int min = range.minDamage;
                int max = range.maxDamage;
                damage = rand.Next(min, max + 1);

                if (CritAttack(Weapon))
                {
                    damage *= 1.25f;
                }

                return damage;
            }
        }

        public GameSettings(GameDifficulty difficulty)
        {
            difficulty = this.difficulty;
        }
    }
    class Player : GameSettings
    {
        public Player(GameDifficulty difficulty, string name) : base(difficulty)
        {
            Name = name;
            this.difficulty = difficulty;

            switch (difficulty)
            {
                case GameDifficulty.Easy:
                    health = 125;
                    mana = 50;
                    break;

                case GameDifficulty.Normal:
                    health = 100;
                    mana = 40;
                    break;

                case GameDifficulty.Hard:
                    health = 75;
                    mana = 30;
                    break;
            }

        }

        private int health;
        private string Name;
        private int mana;

        public int Mana
        {
            get { return mana; }
            set
            {
                if (value < 0)
                {
                    value = 0;
                    mana = value;
                }
            }
        }

        public int Health
        {
            get { return health; }
            set
            {
                if (value < 0)
                {
                    value = 0;
                    health = value;
                }
            }
        }

    }

    class Enemy
    {
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            bool system1 = true;
            Console.WriteLine("Welcome to Mini RPG!");
            while (system1 == true)
            {
                Console.WriteLine("\nPlease enter your hero's name:\n");

                string input = Console.ReadLine().Trim();

                if (int.TryParse(input, out int notPlayerName))
                {
                    Console.WriteLine("\n[!] Player name must be a name [!]\n");
                    continue;
                }
                else if (input.Length <= 3)
                {
                    Console.WriteLine("\n[!] Player name must be at least 3 characters [!]\n");
                    continue;
                }
                else
                {
                    string playerName = input;
                    bool system2 = true;

                    while (system2 == true)
                    {
                        Console.WriteLine($"\nHello {playerName} choose your game difficulty:\n");
                        Console.WriteLine($"\n1) {GameDifficulty.Easy}\n2) {GameDifficulty.Normal}\n3) {GameDifficulty.Hard}\n");

                        input = Console.ReadLine();

                        if (Enum.TryParse(input, true, out GameDifficulty gameDifficulty))
                        {
                            Console.WriteLine($"\nGame difficulty was set to {gameDifficulty}\n");
                            Player player = new Player(gameDifficulty, playerName);

                            Console.WriteLine($"\n\n");
                        }
                        else
                        {
                            Console.WriteLine("\nUnknown difficulty\n");
                            continue;
                        }
                    }
                }
            }
        }
    }
}