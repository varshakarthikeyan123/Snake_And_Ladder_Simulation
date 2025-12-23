using System;

namespace SnakeAndLadderSimulator
{
    internal class UC3_CheckOption
    {
        internal static int GetOption(Random random)
        {
            return random.Next(0, 3); // 0-NoPlay, 1-Ladder, 2-Snake
        }
    }
}
