
/**************************************************************
 * Course: DEV110
 * Instructor: Phil Duncan
 * Term: Fall 2026
 *
 * Programmer: Jacob Forister
 * Assignment: Avatar Battle System - Match Counter
 *
 * Description:
 * Imports two completed avatar cards and conducts a
 * turn-based battle of up to seven exchanges.
 * Determines a winner and supports repeated playtesting
 * of Attack, Defense, and Health allocations.
 * Tracks and displays the Match number throughout each
 * Battle Session.
 *
 * Revision  Date        Comment
 * --------  ----------  -------------------------------
 * 1.0       11/18/2026  Initial prototype
 * 1.1       11/29/2026  Added Match Counter and removed previous warnings
 * 2.0       12/01/2026  Added inventory system
 * 2.1       12/02/2026  Added a random selection of 3 weapons
 *                       to choose from before beginning a match
 * 2.2       12/03/2026  Added random critical hits and announcements
 **************************************************************/

using System;
using System.IO;
using static System.Console;
using static System.IO.File;

namespace AvatarBattleArena
{
    class BattleSystem
    {
        /*
		 * Controls avatar selection, equipment,
		 * battle execution, and the option to play
		 * additional battles.
		 */
        static void Main(string[] args)
        {
            // Weapon table: { Name, AtkBonus, CritChance, CritDamage }
            // CritDamage is only added when a critical hit occurs
            string[][] weapons = new string[][]
            {
                new string[]
                    { "Rusty Sword", "9", "10", "5" },
                new string[]
                    { "Dual Daggers", "6", "20", "3" },
                new string[]
                    { "Crossbow", "7", "15", "4" },
                new string[]
                    { "Iron Axe", "12", "5", "10" },
                new string[]
                    { "Fire Staff", "10", "12", "5" },
                new string[]
                    { "Thunder Cannon", "15", "5", "10" }
            };

            // Armor table: { Name, DefenseBonus }
            string[][] armors = new string[][]
            {
                new string[]
                    { "Cloth Robes", "2" },
                new string[]
                    { "Leather Vest", "5" },
                new string[]
                    { "Chain Mail", "8" },
                new string[]
                    { "Arcane Barrier", "10" },
                new string[]
                    { "Iron Plate", "12" },
                new string[]
                    { "Dragon Scale", "15" }
            };

            string[] avatarOne;
            string[] avatarTwo;
            string[] equippedOne;
            string[] equippedTwo;
            bool keepPlaying = true;
            bool avatarOneStarts = true;
            int menuChoice;
            int matchCounter = 0;
            Random random = new Random();
            int[] offeredWeapons;

            // Equipment choices: [0]=weapon, [1]=armor
            int[] gearOne = new int[2];
            int[] gearTwo = new int[2];

            WriteLine(
                "================================\n" +
                "       AVATAR BATTLE ARENA      \n" +
                "================================"
            );

            avatarOne = ImportAvatar("Avatar 1");
            avatarTwo = ImportAvatar("Avatar 2");

            WriteLine("\n--- Choose Armor for " +
                avatarOne[0] + " ---");
            gearOne[1] = PickItem(armors, "armor");

            WriteLine("\n--- Choose Armor for " +
                avatarTwo[0] + " ---");
            gearTwo[1] = PickItem(armors, "armor");

            while (keepPlaying)
            {
                matchCounter++;

                // Offer the same three random weapons
                // to both avatars before each match
                offeredWeapons = GetRandomWeaponOptions(
                    weapons, random
                );

                WriteLine("\n--- Choose a Weapon for " +
                    avatarOne[0] + " ---");
                gearOne[0] = PickWeapon(
                    weapons, offeredWeapons
                );

                WriteLine("\n--- Choose a Weapon for " +
                    avatarTwo[0] + " ---");
                gearTwo[0] = PickWeapon(
                    weapons, offeredWeapons
                );

                // Build equipped copies so base
                // avatar stats stay untouched
                equippedOne = ApplyGear(
                    avatarOne, weapons, armors,
                    gearOne
                );
                equippedTwo = ApplyGear(
                    avatarTwo, weapons, armors,
                    gearTwo
                );

                ShowEquipment(
                    avatarOne, weapons, armors,
                    gearOne
                );
                ShowEquipment(
                    avatarTwo, weapons, armors,
                    gearTwo
                );

                RunBattle(
                    equippedOne,
                    equippedTwo,
                    avatarOneStarts,
                    matchCounter,
                    random
                );

                //Each time a battle ends, the program switches
                //which avatar gets to go first next time.
                avatarOneStarts = !avatarOneStarts;

                WriteLine(
                    "\n1. Fight again\n" +
                    "2. Change equipment\n" +
                    "3. Import different avatars\n" +
                    "4. Exit"
                );

                menuChoice = ReadMenuChoice();

                switch (menuChoice)
                {
                    case 1:
                        WriteLine(
                            "\nPreparing another battle..."
                        );
                        break;
                    case 2:
                        WriteLine("\n--- Change Armor for " +
                            avatarOne[0] + " ---");
                        gearOne[1] = PickItem(
                            armors, "armor"
                        );
                        WriteLine("\n--- Change Armor for " +
                            avatarTwo[0] + " ---");
                        gearTwo[1] = PickItem(
                            armors, "armor"
                        );
                        break;
                    case 3:
                        avatarOne =
                            ImportAvatar("Avatar 1");
                        avatarTwo =
                            ImportAvatar("Avatar 2");
                        WriteLine("\n--- Choose Armor for " +
                            avatarOne[0] + " ---");
                        gearOne[1] = PickItem(
                            armors, "armor"
                        );
                        WriteLine("\n--- Choose Armor for " +
                            avatarTwo[0] + " ---");
                        gearTwo[1] = PickItem(
                            armors, "armor"
                        );
                        matchCounter = 0;
                        break;
                    default:
                        // Player chose to exit
                        keepPlaying = false;
                        break;
                }
            }

            WriteLine(
                "\nThanks for playing!\n" +
                "Press a key to continue..."
            );

            ReadKey();
        }

        /*
		 * Reads and validates an avatar card from a file.
		 *
		 * Input: A label identifying the avatar.
		 * Output: An array containing five avatar fields.
		 *
		 * Card format:
		 * 0 = Name, 1 = Description, 2 = Attack,
		 * 3 = Defense, 4 = Health.
		 */
        static string[] ImportAvatar(string avatarLabel)
        {
            string[] avatar = new string[5];
            string[] fileContents;
            string fileName;
            bool validCard = false;
            int attack;
            int defense;
            int health;

            while (!validCard)
            {
                Write(
                    "\nEnter file name for " +
                    avatarLabel + ": "
                );

                fileName = ReadLine() ?? "";

                if (Exists(fileName))
                {
                    try
                    {
                        fileContents =
                            ReadAllLines(fileName);

                        if (fileContents.Length == 5)
                        {
                            validCard = ValidateAvatar(
                                fileContents
                            );

                            if (validCard)
                            {
                                avatar = fileContents;

                                WriteLine(
                                    "\nAvatar imported: " +
                                    avatar[0]
                                );
                            }
                            else
                            {
                                WriteLine(
                                    "Invalid avatar attributes."
                                );
                            }
                        }
                        else
                        {
                            WriteLine(
                                "Invalid card format."
                            );
                        }
                    }
                    catch (IOException)
                    {
                        WriteLine(
                            "Unable to read the file."
                        );
                    }
                    catch (UnauthorizedAccessException)
                    {
                        WriteLine(
                            "Access to the file was denied."
                        );
                    }
                }
                else
                {
                    WriteLine(
                        "File not found. Try again."
                    );
                }
            }

            return avatar;
        }

        /*
		 * Verifies that an imported card contains valid
		 * attributes totaling exactly 100 points.
		 *
		 * Input: An array containing avatar information.
		 * Output: True when the card is valid.
		 */
        static bool ValidateAvatar(string[] avatar)
        {
            const int TotalPoints = 100;
            const int MinimumAttribute = 5;
            const int MaximumAttribute = 90;

            //const int MinimumAttack = 10;
            //const int MaximumAttack = 70;

            //const int MinimumDefense = 10;
            //const int MaximumDefense = 80;

            //const int MinimumHealth = 20;
            //const int MaximumHealth = 80;

            bool valid = false;
            bool validAttack;
            bool validDefense;
            bool validHealth;
            int attack;
            int defense;
            int health;

            validAttack = int.TryParse(
                avatar[2], out attack
            );

            validDefense = int.TryParse(
                avatar[3], out defense
            );

            validHealth = int.TryParse(
                avatar[4], out health
            );

            if (validAttack &&
                validDefense &&
                validHealth &&
                !string.IsNullOrWhiteSpace(avatar[0]) &&
                !string.IsNullOrWhiteSpace(avatar[1]))
            {
                if (attack >= MinimumAttribute &&
                    attack <= MaximumAttribute &&
                    defense >= MinimumAttribute &&
                    defense <= MaximumAttribute &&
                    health >= MinimumAttribute &&
                    health <= MaximumAttribute


                    //attack >= MinimumAttack &&
                    //attack <= MaximumAttack &&
                    //defense >= MinimumDefense &&
                    //defense <= MaximumDefense &&
                    //health >= MinimumHealth &&
                    //health <= MaximumHealth

                    )
                {
                    if (attack + defense + health ==
                        TotalPoints)
                    {
                        valid = true;
                    }
                }
            }

            return valid;
        }

        /*
		 * Displays an item list and returns the
		 * player's choice as an index.
		 *
		 * Input: Item table, category label.
		 * Output: Index of the chosen item.
		 */
        static int PickItem(
            string[][] items,
            string category)
        {
            int choice = 0;
            bool valid = false;
            string input;
            int index;

            WriteLine("\nChoose " + category + ":");

            for (index = 0;
                index < items.Length;
                index++)
            {
                if (items[index].Length >= 3)
                {
                    // Weapon: show Atk and Crit
                    WriteLine(
                        "  " + (index + 1) + ". " +
                        items[index][0] +
                        " (+" + items[index][1] +
                        " Atk, " + items[index][2] +
                        "% Crit Chance, +" +
                        items[index][3] + " Crit Damage)"
                    );
                }
                else
                {
                    // Armor: show Def only
                    WriteLine(
                        "  " + (index + 1) + ". " +
                        items[index][0] +
                        " (+" + items[index][1] +
                        " Def)"
                    );
                }
            }

            while (!valid)
            {
                Write("Your choice (1-" +
                    items.Length + "): ");
                input = ReadLine() ?? "";

                valid = int.TryParse(
                    input, out choice
                );

                if (valid)
                {
                    valid = choice >= 1 &&
                        choice <= items.Length;
                }

                if (!valid)
                {
                    WriteLine(
                        "Please enter 1 through " +
                        items.Length + "."
                    );
                }
            }

            WriteLine(
                "Equipped: " + items[choice - 1][0]
            );

            return choice - 1;
        }

        /*
         * Randomly selects three different weapons
         * from the available weapon table.
         *
         * Input: Weapon table and Random object.
         * Output: Three weapon indexes.
         */
        static int[] GetRandomWeaponOptions(
            string[][] weapons,
            Random random)
        {
            int[] offeredWeapons = new int[3];
            int candidate;
            int index;
            int check;
            bool duplicate;

            for (index = 0;
                index < offeredWeapons.Length;
                index++)
            {
                duplicate = true;

                while (duplicate)
                {
                    candidate = random.Next(weapons.Length);
                    duplicate = false;

                    for (check = 0; check < index; check++)
                    {
                        if (offeredWeapons[check] == candidate)
                        {
                            duplicate = true;
                        }
                    }

                    if (!duplicate)
                    {
                        offeredWeapons[index] = candidate;
                    }
                }
            }

            return offeredWeapons;
        }

        /*
         * Displays the three offered weapons and
         * returns the player's selected weapon index.
         *
         * Input: Weapon table and offered weapon indexes.
         * Output: Index of the selected weapon.
         */
        static int PickWeapon(
            string[][] weapons,
            int[] offeredWeapons)
        {
            int choice = 0;
            bool valid = false;
            string input;
            int index;
            int weaponIndex;

            WriteLine("\nChoose one of these weapons:");

            for (index = 0;
                index < offeredWeapons.Length;
                index++)
            {
                weaponIndex = offeredWeapons[index];

                WriteLine(
                    (index + 1) + ". " +
                    weapons[weaponIndex][0] +
                    " (+" + weapons[weaponIndex][1] +
                    " Atk, " + weapons[weaponIndex][2] +
                    "% Crit Chance, +" + weapons[weaponIndex][3] +
                    " Crit Damage)"
                );
            }

            while (!valid)
            {
                Write("Your choice (1-3): ");
                input = ReadLine() ?? "";

                valid = int.TryParse(input, out choice);

                if (valid)
                {
                    valid = choice >= 1 && choice <= 3;
                }

                if (!valid)
                {
                    WriteLine("Please enter 1, 2, or 3.");
                }
            }

            weaponIndex = offeredWeapons[choice - 1];

            WriteLine(
                "Equipped: " + weapons[weaponIndex][0]
            );

            return weaponIndex;
        }

        /*
		 * Creates a copy of an avatar array with
		 * equipment bonuses applied to Attack and
		 * Defense. The original array is not changed.
		 *
		 * Input: Base avatar, item tables, gear
		 *        indices.
		 * Output: New avatar array with boosted stats.
		 */
        static string[] ApplyGear(
            string[] avatar,
            string[][] weapons,
            string[][] armors,
            int[] gear)
        {
            // 7 elements: Name, Desc, Atk, Def,
            // Health, CritChance, CritDamage
            string[] equipped = new string[7];
            int baseAttack;
            int baseDefense;
            int weaponBonus;
            int armorBonus;

            equipped[0] = avatar[0];
            equipped[1] = avatar[1];
            equipped[4] = avatar[4];

            baseAttack = int.Parse(avatar[2]);
            baseDefense = int.Parse(avatar[3]);

            weaponBonus = int.Parse(
                weapons[gear[0]][1]
            );
            armorBonus = int.Parse(
                armors[gear[1]][1]
            );

            equipped[2] = (baseAttack + weaponBonus)
                .ToString();
            equipped[3] = (baseDefense + armorBonus)
                .ToString();

            // Store critical chance and damage for battle
            equipped[5] = weapons[gear[0]][2];
            equipped[6] = weapons[gear[0]][3];

            return equipped;
        }

        /*
		 * Displays an avatar's base stats, equipped
		 * items, and the modified totals.
		 *
		 * Input: Base avatar, item tables, gear
		 *        indices.
		 */
        static void ShowEquipment(
            string[] avatar,
            string[][] weapons,
            string[][] armors,
            int[] gear)
        {
            string weaponName;
            string armorName;
            string weaponBonus;
            string weaponCritChance;
            string weaponCritDamage;
            string armorBonus;

            weaponName = weapons[gear[0]][0];
            armorName = armors[gear[1]][0];
            weaponBonus = weapons[gear[0]][1];
            weaponCritChance = weapons[gear[0]][2];
            weaponCritDamage = weapons[gear[0]][3];
            armorBonus = armors[gear[1]][1];

            WriteLine(
                "\n" + avatar[0] +
                "  |  Weapon: " + weaponName +
                " (+" + weaponBonus + " Atk, " +
                weaponCritChance + "% Crit Chance, +" +
                weaponCritDamage + " Crit Damage)" +
                "  |  Armor: " + armorName +
                " (+" + armorBonus + " Def)"
            );
        }

        /*
		 * Conducts a battle between two imported avatars.
		 *
		 * Each exchange allows two attacks unless an
		 * avatar is defeated.
		 *
		 * The starting attacker alternates between
		 * successive battles.
		 */
        static void RunBattle(
            string[] avatarOne,
            string[] avatarTwo,
            bool avatarOneStarts,
            int matchNumber,
            Random random)
        {
            const int MaximumExchanges = 7;
            const int BannerWidth = 32;

            string[] names = new string[2];
            int[] attacks = new int[2];
            int[] defenses = new int[2];
            int[] critChances = new int[2];
            int[] critDamages = new int[2];
            int[] remainingHealth = new int[2];

            int exchange = 1;
            int turn;
            int attacker;
            int defender;
            int damage;
            int winner = -1;
            int loser;
            bool criticalHit;
            bool battleOver = false;
            string matchTitle;
            string matchup;

            names[0] = avatarOne[0];
            names[1] = avatarTwo[0];

            attacks[0] = int.Parse(avatarOne[2]);
            attacks[1] = int.Parse(avatarTwo[2]);

            defenses[0] = int.Parse(avatarOne[3]);
            defenses[1] = int.Parse(avatarTwo[3]);

            critChances[0] = int.Parse(avatarOne[5]);
            critChances[1] = int.Parse(avatarTwo[5]);

            critDamages[0] = int.Parse(avatarOne[6]);
            critDamages[1] = int.Parse(avatarTwo[6]);

            remainingHealth[0] = int.Parse(avatarOne[4]);
            remainingHealth[1] = int.Parse(avatarTwo[4]);

            matchTitle = "MATCH #" + matchNumber;
            matchup = names[0] + " vs. " + names[1];

            WriteLine(
                "\n================================\n" +
                "          BATTLE BEGINS!        \n" +
                "================================\n" +
                matchTitle.PadLeft(
                    (BannerWidth +
                    matchTitle.Length) / 2
                ) + "\n" +
                matchup.PadLeft(
                    (BannerWidth +
                    matchup.Length) / 2
                ) + "\n" +
                "================================"
            );

            DisplayAvatar(avatarOne);
            DisplayAvatar(avatarTwo);

            if (avatarOneStarts)
            {
                WriteLine(
                    "\nFirst attacker: " + names[0]
                );
            }
            else
            {
                WriteLine(
                    "\nFirst attacker: " + names[1]
                );
            }

            while (exchange <= MaximumExchanges &&
                !battleOver)
            {
                WriteLine(
                    "\n---------- EXCHANGE " +
                    exchange + " ----------"
                );

                for (turn = 0;
                    turn < 2 && !battleOver;
                    turn++)
                {
                    if (avatarOneStarts)
                    {
                        attacker = turn;
                    }
                    else
                    {
                        attacker = 1 - turn;
                    }

                    defender = 1 - attacker;

                    damage = CalculateDamage(
                        attacks[attacker],
                        defenses[defender],
                        critChances[attacker],
                        critDamages[attacker],
                        random,
                        out criticalHit
                    );

                    remainingHealth[defender] =
                        ApplyDamage(
                            names[attacker],
                            names[defender],
                            remainingHealth[defender],
                            damage,
                            criticalHit
                        );

                    if (remainingHealth[defender] == 0)
                    {
                        winner = attacker;
                        battleOver = true;
                    }
                }

                if (!battleOver)
                {
                    WriteLine("\nPress a key to bring" +
                        " on the next exchange...");
                    ReadKey(true);
                }

                exchange++;
            }

            if (!battleOver)
            {
                WriteLine(
                    "\nSeven exchanges completed."
                );

                if (remainingHealth[0] >
                    remainingHealth[1])
                {
                    winner = 0;
                }
                else if (remainingHealth[1] >
                    remainingHealth[0])
                {
                    winner = 1;
                }
                else
                {
                    winner = SuddenDeath(
                        names,
                        attacks,
                        defenses,
                        critChances,
                        critDamages,
                        random
                    );
                }
            }

            loser = 1 - winner;

            AnnounceWinner(
                names[winner],
                names[loser],
                remainingHealth[winner]
            );
        }

        /*
         * Calculates normal damage and then checks
         * whether the attack becomes a critical hit.
         */
        static int CalculateDamage(
            int attack,
            int defense,
            int critChance,
            int critDamage,
            Random random,
            out bool criticalHit)
        {
            const int AttackDivisor = 5;
            const int DefenseDivisor = 10;
            const int MinimumDamage = 1;

            int attackPower;
            int defenseReduction;
            int damage;
            int roll;

            attackPower = attack / AttackDivisor;
            defenseReduction = defense / DefenseDivisor;

            damage = attackPower - defenseReduction;

            if (damage < MinimumDamage)
            {
                damage = MinimumDamage;
            }

            // Roll from 1 to 100 to check critical chance
            roll = random.Next(1, 101);
            criticalHit = roll <= critChance;

            if (criticalHit)
            {
                damage = damage + critDamage;
            }

            return damage;
        }

        /*
         * Applies one attack and announces critical hits.
         */
        static int ApplyDamage(
            string attackerName,
            string defenderName,
            int defenderHealth,
            int damage,
            bool criticalHit)
        {
            defenderHealth -= damage;

            if (defenderHealth < 0)
            {
                defenderHealth = 0;
            }

            WriteLine(
                "\nAttacker: " + attackerName +
                "\n\nDefender: " + defenderName
            );

            if (criticalHit)
            {
                WriteLine("!!! CRITICAL HIT !!!");
            }

            WriteLine(
                "Damage: " + damage +
                "\nRemaining health: " + defenderHealth
            );

            return defenderHealth;
        }

        /*
		 * Resolves a battle tied after seven exchanges.
		 *
		 * Each avatar's potential attack damage is
		 * compared. A random selection resolves an
		 * otherwise equal result.
		 *
		 * Input: Names, Attack, and Defense arrays.
		 * Output: Index of the winning avatar.
		 */
        static int SuddenDeath(
            string[] names,
            int[] attacks,
            int[] defenses,
            int[] critChances,
            int[] critDamages,
            Random random)
        {
            int damageOne;
            int damageTwo;
            int winner;
            bool criticalOne;
            bool criticalTwo;

            damageOne = CalculateDamage(
                attacks[0], defenses[1],
                critChances[0], critDamages[0],
                random, out criticalOne
            );

            damageTwo = CalculateDamage(
                attacks[1], defenses[0],
                critChances[1], critDamages[1],
                random, out criticalTwo
            );

            WriteLine(
                "\n================================\n" +
                "          SUDDEN DEATH!         \n" +
                "================================\n" +
                names[0] + " damage: " + damageOne +
                (criticalOne ? " (CRITICAL HIT!)" : "") +
                "\n" + names[1] + " damage: " + damageTwo +
                (criticalTwo ? " (CRITICAL HIT!)" : "")
            );

            if (damageOne > damageTwo)
            {
                winner = 0;
            }
            else if (damageTwo > damageOne)
            {
                winner = 1;
            }
            else
            {
                WriteLine(
                    "\nEqual damage. Random tiebreaker."
                );

                winner = random.Next(0, 2);
            }

            return winner;
        }

        /*
		 * Displays an imported avatar's information.
		 *
		 * Input: The five fields of an avatar card.
		 */
        static void DisplayAvatar(string[] avatar)
        {
            WriteLine(
                "\nName: " + avatar[0] +
                "\nDescription: " + avatar[1] +
                "\nAttack: " + avatar[2] +
                "\nDefense: " + avatar[3] +
                "\nHealth: " + avatar[4]
            );
        }

        /*
		 * Displays the final battle result.
		 *
		 * Input: Winner, loser, and winner's health.
		 */
        static void AnnounceWinner(
            string winner,
            string loser,
            int remainingHealth)
        {
            WriteLine(
                "\n================================\n" +
                "           BATTLE OVER!         \n" +
                "================================\n" +
                "Winner: " + winner +
                "\nLoser: " + loser +
                "\nWinner remaining health: " +
                remainingHealth +
                "\n================================"
            );
        }

        /*
		 * Accepts a menu selection between 1 and 4.
		 *
		 * Output: A validated integer menu choice.
		 */
        static int ReadMenuChoice()
        {
            int choice = 0;
            bool validChoice = false;
            string input;

            while (!validChoice)
            {
                Write("\nYour choice (1-4): ");
                input = ReadLine() ?? "";

                validChoice = int.TryParse(
                    input, out choice
                );

                if (validChoice)
                {
                    validChoice =
                        choice >= 1 && choice <= 4;
                }

                if (!validChoice)
                {
                    WriteLine(
                        "Please enter 1, 2, 3, or 4."
                    );
                }
            }

            return choice;
        }
    }
}