using System;

namespace SnakeAndLadderSimulator
{
    internal class UC2_RollDice
    {
        internal static int RollDice(Random random)
        {
            return random.Next(1, 7);
        }
    }
}
