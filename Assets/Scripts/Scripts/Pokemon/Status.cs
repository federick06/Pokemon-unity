namespace PokemonGame
{

    public class StatModifiers
    {
        public float attackMultiplier = 1.0f;
        public float specialAttackMultiplier = 1.0f;
        public float defenseMultiplier = 1.0f;
        public float specialDefenseMultiplier = 1.0f;
        public float speedMultiplier = 1.0f;
    }

    public class Status
    {

        public delegate bool EffectCallback(Field context, BattleEvent battleEvent);
        public delegate bool ValidationCallback(Pokemon owner, Field context);
        public delegate bool OnCallback(Pokemon owner, Field context);

        private readonly int id;
        private readonly string name;
        private readonly int duration; //-1 if infinite
        private readonly EffectCallback effectCallback;
        private readonly ValidationCallback validationCallback;
        private readonly TriggerTiming triggerTiming;
        private readonly bool isPersistent;
        private StatModifiers statModifiers = new StatModifiers();

        public Status(int id, string name, int duration, EffectCallback effectCallback,
               ValidationCallback validationCallback, TriggerTiming triggerTiming,
               bool isPersistent = true, StatModifiers statModifiers = null)
        {
            this.id = id;
            this.name = name;
            this.duration = duration;
            this.effectCallback = effectCallback;
            this.validationCallback = validationCallback;
            this.triggerTiming = triggerTiming;
            this.isPersistent = isPersistent;
            this.statModifiers = statModifiers ?? this.statModifiers;// se non viene passato prende il valore di default
        }

        public int GetId() { return this.id; }
        public string GetName() { return this.name; }
        public int GetDuration() { return this.duration; }
        public TriggerTiming GetTriggerTiming() { return this.triggerTiming; }
        public bool GetIsPersistent() { return this.isPersistent; }
        public StatModifiers GetStatModifiers() { return this.statModifiers; }

        public bool OnEvent(Field context, BattleEvent battleEvent)
        {
            if (battleEvent.timing != triggerTiming) return false;
            if (validationCallback != null && !validationCallback(battleEvent.source, context)) return false;
            return effectCallback != null && effectCallback(context, battleEvent);
        }

    }
}

