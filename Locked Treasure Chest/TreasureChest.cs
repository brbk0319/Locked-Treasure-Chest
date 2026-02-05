using System;
using System.Collections.Generic;
using System.Text;

namespace Treasury
{
    public class TreasureChest
    {
        private int Gold { get; set; }
        private bool IsLocked { get; set; }
        public TreasureChest() { Gold = 0; IsLocked = false; }

        public void GetGold()
        {
            int withdrawal;
            if (IsLocked) { Console.WriteLine("Sorry, the Chest is Locked."); }
            else
            {
                while (true)
                {
                    Console.WriteLine("How much Gold would you like to remove?");
                    string request = Console.ReadLine() ?? "";
                    if (int.TryParse(request, out withdrawal))
                    {
                        RemoveGold(withdrawal);
                        break;
                    }
                    else { Console.WriteLine("hey something's not working, try again"); }
                }
            }
        }

        public void GiveGold()
        {
            int deposit;
            if (IsLocked) { Console.WriteLine("Sorry, the Chest is Locked."); }
            else
            {
                while (true)
                {
                    Console.WriteLine("How much Gold would you like to add?");
                    string request = Console.ReadLine() ?? "";
                    if (int.TryParse(request, out deposit))
                    {
                        AddGold(deposit);
                        break;
                    }
                    else { Console.WriteLine("hey something's not working, try again"); }
                }
            }
        }
        public void AddGold(int deposit)
        {
            if (deposit >= 0)
            {
                Console.WriteLine($"Gold added: {deposit}");
                Gold += deposit;
            }
            else { Console.WriteLine("Sorry, that amount can't be added."); }
        }

        public void RemoveGold(int cashRequest)
        {
            if (cashRequest <= Gold)
            {
                Console.WriteLine($"Gold removed: {cashRequest}");
                Gold -= cashRequest;
            }
            else { Console.WriteLine("Sorry, you aren't that rich :("); }
        }

        public void DisplayGold()
        {
            Console.WriteLine($"The Treasure Chest has {Gold} amount of Gold.");
        }

        public void LockChest()
        {
            Console.WriteLine("Would you like to lock the Chest?\n   1. Yes\n   2. No");
            string answer = Console.ReadLine()??"";
            if (answer.ToUpper() == "YES")
            {
                Console.WriteLine("Alright, the Chest is now locked.");
                IsLocked = true;
            }
            else { Console.WriteLine("Okay."); }
        }
        public void UnlockChest()
        {
            Console.WriteLine("Would you like to unlock the Chest?\n   1. Yes\n   2. No");
            string answer = Console.ReadLine() ?? "";
            if (answer.ToUpper() == "YES")
            {
                Console.WriteLine("Alright, the Chest is unlocked.");
                IsLocked = false;
            }
            else { Console.WriteLine("Okay."); }
        }
    }
}
