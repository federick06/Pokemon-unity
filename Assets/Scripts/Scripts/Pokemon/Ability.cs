using UnityEngine;

namespace PokemonGame
{
    public class Ability
    {
        public delegate bool Callback(Pokemon abilityOwner, Field field, BattleEvent battleEvent);

        private readonly string name;
        private readonly string activationString;
        private readonly TriggerTiming triggerTiming;
        private readonly Callback effect = null;

        private void ActivationNotification(Pokemon owner)
        {
            if (!string.IsNullOrEmpty(activationString))
            {
                Debug.Log($"{owner.GetName()}'s {name} {activationString}");
            }
        }

        public Ability(string name, TriggerTiming triggerTiming, Callback effect,
                string activationString = "")
        {
            this.name = name;
            this.triggerTiming = triggerTiming;
            this.effect = effect;
            this.activationString = activationString;
        }

        public TriggerTiming GetTriggerTiming() { return this.triggerTiming; }
        public string GetName() { return this.name; }
        public bool OnEvent(Pokemon owner, BattleEvent battleEvent, Field context)
        {
            return Core.ApplyTrigger(
                triggerTiming, battleEvent.timing,
                () =>
                {
                    if (effect != null && effect(owner, context, battleEvent))
                    {
                        ActivationNotification(owner); // si attiva solo se l'effetto si attiva
                    }
                });
        }
    }
}

