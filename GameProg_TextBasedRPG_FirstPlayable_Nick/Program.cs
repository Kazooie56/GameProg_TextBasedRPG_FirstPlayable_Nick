using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

namespace GameProg_TextBasedRPG_FirstPlayable_Nick
{
    internal class Program
    {
        // usage: map[y, x] MAP IS 15 by 15 vertical, but if maps use y, x, then idk

        // map legend:
        // ▓ = ground
        // ▒ = water
        // ░ = walls

        
        static string path = "map.txt"; // Read all lines from the text file
        static char[,] map;
        static int mapHeight = 17; // +2 for top and bottom border, I use this to write the combat messages, also it's hardcoded because i don't know how to grab the map's height since map.GetLength(0) has exceptions. If you were to change the map, you would have to make this number the amount of rows it has +2
        static (int y, int x, int health)[] enemyPositions =
        {
            (9, 1, 16), /* barbarian */
            (10, 7, 16), /* barbarian */
            (11, 4, 16), /* myrmidon */
            (2, 8, 32), /* Boss barbarian */
            (3, 6, 16), /* barbarian */
            (4, 7, 16), /* myrmidon */
            (3, 8, 16), /* mage */
            (4, 9, 16), /* myrmidon */
            (3, 10, 16), /* barbarian */
            (7, 10, 16), /* mage */
            // this is done by doing their y position first, then x second. Also the only enemies are the barbarians and the boss one. everything else was scrapped for time
        };

        static int playerY = 15; // 15th line down
        static int playerX = 2; // 2nd from the left

        static bool sparkleCollected = false;   // This is just a dumb bool to handle logic in a probably extremely suboptimal way.
        static bool isInFort = false;           // dumb "if inside fort" bool
        static bool enemyIsInFort = false;

        static int playerHealth = 60;

        static int[] enemyDamageRange = { 3, 4, 5 };
        static string enemyDamageRangeDescription = "3-5";

        static int bronzeSwordDamageRange = 5;
        static int[] ironSwordDamageRange = { 7, 9 };
        static int[] steelSwordDamageRange = { 11, 13, 15 };
        static int[] silverSwordDamageRange = { 15, 17, 19, 23 };
        static Random random = new Random();

        static int bronzeSwordDurability = 8;                   // Weapon durabilities
        static int ironSwordDurability = 6;
        static int steelSwordDurability = 4;
        static int silverSwordDurability = 2;

        static bool GameOver = false;

        static void Main(string[] args)
        {

            Console.CursorVisible = false;

            map = MakeMap();

            while (GameOver == false)
            {
                Console.Clear();

                DrawMap(map);

                ConsoleKey key = Console.ReadKey(true).Key;

                MovePlayer(key);
                MoveEnemies();
            }
        }

        static char[,] MakeMap()
        {
            string[] lines = File.ReadAllLines(path); // We're calling it lines, this grabs the map

            int rows = lines.Length;    // the length of how many rows there are in the map from our file, this one counts the rows, so 1-15
            int cols = lines[0].Length; // length of the rows is lines[0].Length, it's the length of the rows itself so -------------- = 15

            // Create the 2D array
            char[,] map = new char[rows, cols]; // this makes the map consist of a new map where the number for each row and column makes the tuple for the 2d array.

            // Fill it row by row like we've done a million times now
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    map[y, x] = lines[y][x];
                }
            }

            return map;
        }

        static void DrawMap(char[,] map)
        {
            int rows = map.GetLength(0);
            int cols = map.GetLength(1);

            Console.Write("+");             // Top border
            for (int i = 0; i < cols; i++)
                Console.Write("-");
            Console.WriteLine("+");

            for (int y = 0; y < rows; y++)
            {
                Console.Write("|");             // Left border
                for (int x = 0; x < cols; x++)
                {
                    char tile = map[y, x];
                    switch (tile)                                           // For each tile we draw we're gonna change it's color
                    {
                        case '▓': // ground
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                        case '*': // collectable
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                        case '▒': // water
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        case '░': // walls
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                        case '█': // fort
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                        default:
                            Console.ResetColor();
                            break;
                    }

                    Console.Write(tile);                                    // draw tile
                    Console.ResetColor();                                   // reset the color for the next tile drawn
                }
                Console.WriteLine("|");     // Right border
            }

            Console.Write("+");             // Bottom border
            for (int i = 0; i < cols; i++)
                Console.Write("-");
            Console.WriteLine("+");

            // Draw player
            Console.SetCursorPosition(playerX, playerY);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("0");
            Console.ResetColor();

            if (sparkleCollected == true)
            {
                int messageLine = mapHeight;                    
                Console.SetCursorPosition(0, messageLine);
                Console.Write("Your Silver Sword has gained a little more endurance!");
                Thread.Sleep(1000); // show message briefly

                // Clear the message
                Console.SetCursorPosition(0, messageLine);
                Console.Write("                                                     ");

                sparkleCollected = false;
            }

            if (isInFort == true)
            {
                int messageLine = mapHeight;
                Console.SetCursorPosition(0, messageLine);
                Console.Write("You take 1 less damage while inside the fort!");
            }
            else
            {
                int messageLine = mapHeight;
                Console.SetCursorPosition(0, messageLine);
                Console.Write("                                                     ");
            }

                // Draw enemies
                foreach (var enemy in enemyPositions)
                {
                    if (enemy.health <= 0)
                        continue; // do not draw dead enemies

                    Console.SetCursorPosition(enemy.x, enemy.y);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("X");
                }
            Console.ResetColor();
        }

        static void MovePlayer(ConsoleKey key)
        {
            int newY = playerY;
            int newX = playerX;

            switch (key)
            {
                case ConsoleKey.W: newY--; break;
                case ConsoleKey.S: newY++; break;
                case ConsoleKey.A: newX--; break;
                case ConsoleKey.D: newX++; break;
            }

            // Adjust for the border: subtract 1 to get the correct map index
            int mapY = newY - 1;
            int mapX = newX - 1;

            // if the place you're trying to move is within the map's boundaries, and it is either the ground, fort, or a sparkle
            if (mapY >= 0 && mapY < map.GetLength(0) && mapX >= 0 && mapX < map.GetLength(1) && (map[mapY, mapX] == '▓' || map[mapY, mapX] == '*' || map[mapY, mapX] == '█'))
            {
                char tile = map[mapY, mapX]; // we grab the map again so we can know what tiles we'll be landing on
                if (tile == '*')             // starts are meant to be weapon pickups
                {
                    silverSwordDurability++;
                    map[mapY, mapX] = '▓';   // remove the sparkle
                    sparkleCollected = true;
                }

                isInFort = (tile == '█');

                var enemyIndex = GetEnemyIndexAtPosition(mapY, mapX);
                if (enemyIndex != null)
                {
                    StartCombat(enemyIndex.Value);
                    return;
                }

                playerY = newY;
                playerX = newX;
            }
        }
        static void MoveEnemies()
        {
            for (int i = 0; i < enemyPositions.Length; i++)
            {
                var enemy = enemyPositions[i];

                if (enemy.health <= 0)
                    continue;

                int y = enemy.y;
                int x = enemy.x;
                int health = enemy.health;

                int newY = y;
                int newX = x;

                // Decide movement toward player
                if (y < playerY) newY++;
                else if (y > playerY) newY--;

                if (x < playerX) newX++;
                else if (x > playerX) newX--;

                // Check bounds and terrain
                int newMapY = newY - 1;
                int newMapX = newX - 1;

                if (newMapY >= 0 && newMapY < map.GetLength(0) && newMapX >= 0 && newMapX < map.GetLength(1) && (map[newMapY, newMapX] == '▓' || map[newMapY, newMapX] == '*' || map[newMapY, newMapX] == '█'))
                {
                    // Check if enemy would move onto player
                    if (newY == playerY && newX == playerX)
                    {
                        StartCombat(i);
                        continue; // don't move enemy onto player
                    }

                    // Check if another enemy is there
                    if (GetEnemyIndexAtPosition(newY, newX) == null)
                    {
                        y = newY;
                        x = newX;
                    }
                }

                enemyPositions[i] = (y, x, health);
            }
        }
        static int? GetEnemyIndexAtPosition(int playerY, int playerX)
        {
            int mapY = playerY - 1;
            int mapX = playerX - 1;

            // Check if within bounds
            if (mapY < 0 || mapY >= map.GetLength(0) || mapX < 0 || mapX >= map.GetLength(1))
                return null;

            enemyIsInFort = (map[mapY, mapX] == '█');

            for (int i = 0; i < enemyPositions.Length; i++)
            {
                if (enemyPositions[i].health <= 0)
                    continue; // ignore dead ones

                // Compare with player coordinates, not map indices
                if (enemyPositions[i].y == playerY && enemyPositions[i].x == playerX)
                    return i;
            }

            return null;
        }
        static void StartCombat(int enemyIndex)
        {
            int mapY = playerY - 1;
            int mapX = playerX - 1;

            if (mapY >= 0 && mapY < map.GetLength(0) && mapX >= 0 && mapX < map.GetLength(1))
            {
                isInFort = (map[mapY, mapX] == '█');
            }
            else
            {
                isInFort = false;
            }

            Console.Clear();
            DrawMap(map);

            CheckForDeaths();
            if (GameOver) return; // stop combat instantly

            if (enemyPositions[enemyIndex].health <= 0)
                return;

            Console.SetCursorPosition(0, mapHeight);
            Console.Write(new string(' ', Console.WindowWidth));

            var enemy = enemyPositions[enemyIndex];
            string enemyName = "Barbarian"; // or pull type from data if you extend it
            int enemyHealth = enemy.health;

            Console.WriteLine($"A {enemyName} attacks!");
            Console.WriteLine($"Player Health: {playerHealth} | {enemyName} Health: {enemyHealth}\n");

            Console.WriteLine($"1: Bronze Sword: Damage: 5. Durability: {(bronzeSwordDurability == 0 ? "Broken" : bronzeSwordDurability.ToString())}");
            Console.WriteLine($"2: Iron Sword: Damage: 7-9. Durability: {(ironSwordDurability == 0 ? "Broken" : ironSwordDurability.ToString())}");
            Console.WriteLine($"3: Steel Sword: Damage: 11-15. Durability: {(steelSwordDurability == 0 ? "Broken" : steelSwordDurability.ToString())}");
            Console.WriteLine($"4: Silver Sword: Damage: 15-21. Durability: {(silverSwordDurability == 0 ? "Broken" : silverSwordDurability.ToString())}\n");

            Console.WriteLine($"The enemy is going to deal {enemyDamageRangeDescription} next turn. What will you use?\n");
            int playerDamage = 0;
            string weaponName = "";

            while (true)
            {
                string input = Console.ReadLine();  

                switch (input)              // these are your options for attack.
                {
                    case "1":
                        if (bronzeSwordDurability <= 0)
                        {
                            Console.WriteLine("This weapon is unusable in its current state!");
                            continue; // ask again
                        }
                        playerDamage = bronzeSwordDamageRange;
                        bronzeSwordDurability--;
                        weaponName = "Bronze Sword";
                        break;

                    case "2":
                        if (ironSwordDurability <= 0)
                        {
                            Console.WriteLine("This weapon is unusable in its current state!");
                            continue;
                        }
                        playerDamage = ironSwordDamageRange[random.Next(ironSwordDamageRange.Length)];
                        ironSwordDurability--;
                        weaponName = "Iron Sword";
                        break;

                    case "3":
                        if (steelSwordDurability <= 0)
                        {
                            Console.WriteLine("This weapon is unusable in its current state!");
                            continue;
                        }
                        playerDamage = steelSwordDamageRange[random.Next(steelSwordDamageRange.Length)];
                        steelSwordDurability--;
                        weaponName = "Steel Sword";
                        break;

                    case "4":
                        if (silverSwordDurability <= 0)
                        {
                            Console.WriteLine("This weapon is unusable in its current state!");
                            continue;
                        }
                        playerDamage = silverSwordDamageRange[random.Next(silverSwordDamageRange.Length)];
                        silverSwordDurability--;
                        weaponName = "Silver Sword";
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Try again.");
                        continue;
                }

                break; // valid choice made, exit loop
            }

            enemyHealth -= playerDamage;
            Console.WriteLine($"\nPlayer used {weaponName} and dealt {playerDamage} damage!");

            if (enemyHealth <= 0)
                {
                    Console.WriteLine($"You defeated {enemyName}!");
                }
                else
                {
                    int enemyDamage = enemyDamageRange[random.Next(enemyDamageRange.Length)];
                    if (isInFort)
                    {
                        enemyDamage = Math.Max(0, enemyDamage - 1); // reduce by 1, minimum 0

                    }
                Console.WriteLine($"The {enemyName} counterattacks and deals {enemyDamage}!");
                    playerHealth -= enemyDamage;
                }

            enemyPositions[enemyIndex] = (enemy.y, enemy.x, enemyHealth);

            CheckForDeaths();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        static void CheckForDeaths()
        {
            if (playerHealth <= 0)
            {
                Console.WriteLine($"Game Over.");
                Console.WriteLine("Press any key to close the game.");
                Console.ReadKey();
                GameOver = true;
            }
        }
    }
}
//Submit the following:

//build
//GitHub link

