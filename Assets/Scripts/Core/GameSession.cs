namespace CoreEscape
{
    public static class GameSession
    {
        public static bool HasResult { get; private set; }
        public static bool Won { get; private set; }
        public static int Crystals { get; private set; }
        public static int RequiredCrystals { get; private set; }
        public static int Health { get; private set; }
        public static float Seconds { get; private set; }

        public static void Reset()
        {
            HasResult = false;
            Won = false;
            Crystals = RequiredCrystals = Health = 0;
            Seconds = 0;
        }

        public static void Complete(bool won, int crystals, int required, int health, float seconds)
        {
            HasResult = true;
            Won = won;
            Crystals = crystals;
            RequiredCrystals = required;
            Health = health;
            Seconds = seconds;
        }
    }
}
