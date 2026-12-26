namespace PokemonGame {
    public static class Core
    {
        public static bool ApplyTrigger(TriggerTiming triggerTiming,
                                        TriggerTiming currentTiming,
                                        System.Action use)
        {
            if (triggerTiming != currentTiming) return false;
            use();
            return true;
        }
    }
}

