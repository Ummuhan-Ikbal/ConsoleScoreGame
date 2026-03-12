// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

class Program
{
    static List<(int x, int y)> items = new List<(int x, int y)>();
    static int playerX = 20, playerY = 15;
    static int score = 0;
    static int targetScore = 10; 
    static DateTime startTime = DateTime.Now;
    static Random rand = new Random();
    static int speedDivider = 3; 
    static int frameCounter = 0;
    static string logFile = "log.txt";

    static void Log(string message)
    {
        string logEntry = $"{DateTime.Now:HH:mm:ss.fff} | {message}";
        File.AppendAllText(logFile, logEntry + Environment.NewLine);
    }

    static void Main()
    {
        Console.CursorVisible = false;
        if (File.Exists(logFile)) File.Delete(logFile);
        for (int i = 0; i < 5; i++)
        {
            int startX = rand.Next(0, Console.WindowWidth - 1);
            int startY = rand.Next(0, 5);
            items.Add((startX, startY));
            Log($"UPDATE → itemSpawned x={startX} y={startY}");
        }

        while (true)
        {
            Console.Clear();
            frameCounter++;
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                Log($"INPUT → key={key} playerX={playerX} playerY={playerY}");

                if (key == ConsoleKey.LeftArrow && playerX > 0) playerX--;
                if (key == ConsoleKey.RightArrow && playerX < Console.WindowWidth - 1) playerX++;
                if (key == ConsoleKey.UpArrow && playerY > 1) playerY--;
                if (key == ConsoleKey.DownArrow && playerY < Console.WindowHeight - 1) playerY++;

                Log($"PLAYER_MOVED → x={playerX} y={playerY}");
            }

            if (frameCounter % speedDivider == 0)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    item.y++;

                    if (item.y >= Console.WindowHeight)
                    {
                        item.y = 0;
                        item.x = rand.Next(0, Console.WindowWidth - 1);
                        Log($"UPDATE → itemSpawned x={item.x} y={item.y}");
                    }
                    else
                    {
                        Log($"OBJECT_MOVE → itemIndex={i} x={item.x} y={item.y}");
                    }
                    items[i] = item;
                }
            }
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (item.x == playerX && item.y == playerY)
                {
                    score++;
                    Log($"COLLISION → score={score} playerX={playerX} playerY={playerY}");
                    item.y = 0;
                    item.x = rand.Next(0, Console.WindowWidth - 1);
                    items[i] = item;
                    Log($"UPDATE → itemSpawned after collision x={item.x} y={item.y}");
                }
            }

            Console.SetCursorPosition(0, 0);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Skor: {score}/{targetScore} | Kalan Sure: {Math.Max(0, 30 - (int)(DateTime.Now - startTime).TotalSeconds)}s");
            Console.ResetColor();

            foreach (var item in items)
            {
                Console.SetCursorPosition(item.x, item.y);
                Console.Write("*");
            }

            Console.SetCursorPosition(playerX, playerY);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("@");
            Console.ResetColor();
            if (score >= targetScore || (DateTime.Now - startTime).TotalSeconds > 30)
            {
                string bitisNedeni = score >= targetScore ? "Hedef Skora Ulasildi" : "Sure Doldu";
                Log($"GAME OVER → Reason={bitisNedeni} FinalScore={score}");

                Console.Clear();
                Console.WriteLine("***************************");
                Console.WriteLine($"   OYUN BITTI: {bitisNedeni}");
                Console.WriteLine($"   Toplam Skorun: {score}");
                Console.WriteLine("   Loglar log.txt dosyasina yazildi.");
                Console.WriteLine("***************************");
                break;
            }

            Thread.Sleep(30);
        }
    }
}