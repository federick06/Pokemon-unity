using UnityEngine;

namespace PokemonGame
{
    public enum WeatherType
    {
        RAIN,
        SUN,
        SANDSTORM,
    };

    /*
        Dati di un meteo (es. pioggia). È un asset: Create > Pokemon > Weather.

        Contiene solo dati che non cambiano durante la battaglia. I turni rimasti
        stanno in ActiveWeather: scritti qui modificherebbero l'asset, e nell'Editor
        il valore resterebbe anche dopo essere usciti da Play Mode.
    */
    [CreateAssetMenu(menuName = "Pokemon/Weather")] //crea la voce nel menu "Create"
    public class Weather : ScriptableObject
    {
        [SerializeField] private string weatherName;
        [SerializeField, Min(1)] private int turnsDuration = 5;

        // La classe che si occupa degli effetti
        [SerializeField] private WeatherEffect effect;

        // Quando si attiva l'effetto. Se modifica il danno serve 
        [SerializeField] private TriggerTiming activationTiming;
        [SerializeField] private string activationString = ""; // vuota = nessun messaggio

        public string GetName() { return this.weatherName; }
        public int GetTurnsDuration() { return this.turnsDuration; }

        private void ActivationNotification()
        {
            if (!string.IsNullOrEmpty(activationString))
            {
                Debug.Log(activationString);
            }
        }

        /*
            Applica l'effetto se l'evento è quello giusto.
            Restituisce true se l'effetto ha fatto qualcosa.
        */
        public bool OnEvent(Field context, BattleEvent battleEvent)
        {
            if (battleEvent.timing != activationTiming)
            {
                return false;
            }

            if (effect != null && effect.Apply(context, battleEvent))
            {
                ActivationNotification();
                return true;
            }
            return false;
        }
    }
}
