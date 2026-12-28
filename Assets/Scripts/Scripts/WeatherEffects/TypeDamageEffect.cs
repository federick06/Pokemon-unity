using UnityEngine;

namespace PokemonGame
{
    /*
        Potenzia le mosse di un tipo e indebolisce quelle di un altro.
        Per la pioggia: Water potenziato, Fire indebolito. Per il sole basta un altro
        asset con i tipi invertiti.

        Va usato con ON_DAMAGE_RECEIVE, l'unico momento in cui il danno è già calcolato.
    */
    [CreateAssetMenu(menuName = "Pokemon/Weather Effect/Type Damage")]
    public class TypeDamageEffect : WeatherEffect
    {
        // Prima la lambda li prendeva da Manager, ora si trascinano nell'Inspector
        [SerializeField] private PokemonType boostedType;
        [SerializeField] private PokemonType weakenedType;
        [SerializeField, Min(1f)] private float multiplier = 1.5f;

        public override bool Apply(Field field, BattleEvent battleEvent)
        {
            // action non è una mossa se il danno viene da altro, es. la tempesta di sabbia
            var move = battleEvent.action as Move;
            if (move == null || battleEvent.damage == null) return false;

            // Move.GetType() è il metodo del gioco: restituisce il tipo della mossa
            PokemonType moveType = move.GetType();

            // Ogni tipo è un solo asset condiviso, quindi si confronta direttamente
            if (moveType == boostedType)
            {
                battleEvent.damage = (int)(battleEvent.damage * multiplier);
                return true;
            }
            if (moveType == weakenedType)
            {
                battleEvent.damage = (int)(battleEvent.damage / multiplier);
                return true;
            }
            return false;
        }
    }
}
