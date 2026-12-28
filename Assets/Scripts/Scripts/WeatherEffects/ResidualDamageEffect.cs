using System.Linq;
using UnityEngine;

namespace PokemonGame
{
    /*
        Danneggia tutti i Pokémon in campo, tranne quelli dei tipi immuni.
        Per la tempesta di sabbia gli immuni sono Ground e Rock. Va usato con AFTER_TURN.
    */
    [CreateAssetMenu(menuName = "Pokemon/Weather Effect/Residual Damage")]
    public class ResidualDamageEffect : WeatherEffect
    {
        [SerializeField] private PokemonType[] immuneTypes;

        // Il danno è vita massima / questo numero: 16 toglie un sedicesimo a turno
        [SerializeField, Min(1)] private int healthDivisor = 16;

        public override bool Apply(Field field, BattleEvent battleEvent)
        {
            bool hasDamaged = false;
            foreach (Pokemon pokemon in field.GetCurrentPokemons())
            {
                if (pokemon.GetHealth() <= 0) continue;

                // Basta che uno dei suoi tipi sia immune
                if (pokemon.GetTypes().Any(type => immuneTypes.Contains(type))) continue;

                // Almeno 1, altrimenti con poca vita massima la divisione darebbe 0
                int damage = Mathf.Max(1, pokemon.GetMaxHealth() / healthDivisor);
                pokemon.Damage(damage, field);
                hasDamaged = true;
            }
            return hasDamaged;
        }
    }
}
