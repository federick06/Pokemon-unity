using UnityEngine;

namespace PokemonGame
{
    public enum WeatherType
    {
        RAIN,
        SUN,
        SANDSTORM,
    };
    public class Weather
    {
        public delegate bool Callback(Field field, BattleEvent battleEvent);

        private readonly string name;
        private readonly int turnsDuration;
        private int turnsLeft;
        private Callback effect;
        private readonly TriggerTiming activationTiming;
        private readonly string activationString = "";

        private void ActivationNotification()
        {
            if (activationString != null && activationString != "")
            {
                Debug.Log(activationString);
            }

        }

        public Weather(string name, int totalDuration, Callback effect,
                TriggerTiming activationTiming, string activationString)
        {
            this.name = name;
            this.turnsDuration = totalDuration;
            this.turnsLeft = totalDuration;
            this.effect = effect;
            this.activationTiming = activationTiming;
            this.activationString = activationString;
        }

        public bool OnEvent(Field context, BattleEvent battleEvent)
        {
            if (battleEvent.timing != activationTiming)
            {
                return false;
            }

            if (effect != null && effect(context, battleEvent))
            {
                ActivationNotification();
                return true;
            }
            return false;
        }
    }
}
