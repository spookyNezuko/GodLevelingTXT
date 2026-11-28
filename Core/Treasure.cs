using System;
using System.Collections.Generic;
using System.Text;

namespace Core
{
    public static class Treasure
    {
        public static void GiveReward(Player player)
        {
            int roll = Random.Shared.Next(0, 2);
            ItemsEnum chosenItem = ItemsEnum.None;

            if (roll == 0)
            {
                chosenItem = ItemsEnum.HealingPotion;
            }
            else if (roll == 1)
            {
                chosenItem = ItemsEnum.SwordWooden;
            }

            if (player._inventory.AddItem(chosenItem) == true) 
                RenderSuccessful(chosenItem);

            else RenderUnsuccessful(chosenItem);
            
        }

        internal static void RenderSuccessful(ItemsEnum item)
        {
            string TreasureMessage = $"""
                __________________________________

                    You found a treasure!

                    you found: {item}
                __________________________________
                """;

            Console.WriteLine(TreasureMessage);
        }

        internal static void RenderUnsuccessful(ItemsEnum item)
        {
            string treasureMessage = $"""
                ----------------------------------
                    you found a treasure!

                    you found: {item}

                    your inventory is full,
                    you leave the item behind.
                ----------------------------------
                """;

            Console.WriteLine(treasureMessage);
        }
    }
}
