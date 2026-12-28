using UnityEngine;

namespace PokemonGame
{
    /*
        Base di tutti gli effetti del meteo. Sostituisce il vecchio delegate Callback.

        È astratta: dice solo che ogni effetto ha un Apply, e ogni sottoclasse decide cosa fa.
        Per un effetto nuovo si crea una sottoclasse, senza toccare Weather né Field.
    */
    public abstract class WeatherEffect : ScriptableObject
    {
        // Restituisce true se l'effetto ha fatto qualcosa (serve per mostrare il messaggio)
        public abstract bool Apply(Field field, BattleEvent battleEvent);
    }
}
