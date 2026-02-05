using System;
using System.Collections.Generic;
using System.Text;
using Treasury;

namespace Adventure
{
    public class Program
    {
        public static void Main()
        {
            TreasureChest myTreasure = new();

            myTreasure.DisplayGold();
            myTreasure.LockChest();

            myTreasure.GiveGold();
            myTreasure.GetGold();

            myTreasure.UnlockChest();
            myTreasure.GiveGold();
            myTreasure.GetGold();

            myTreasure.DisplayGold();

        }
    }
}
