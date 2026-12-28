using UnityEngine;

namespace PokemonGame.UI
{
    [RequireComponent(typeof(SpriteRenderer))] //insieme al componente importa automaticamente lo SpriteRendere
    public class PokemonUI : MonoBehaviour
    {
        private Pokemon pokemon;

        public void SetPokemon(Pokemon pokemon)
        {
            this.pokemon = pokemon;
            if (pokemon != null)
            {
                GetComponent<SpriteRenderer>().sprite = pokemon.GetSpecie().GetBackSprite();
            }
        }
    }
}
