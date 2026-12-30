using UnityEngine;

namespace PokemonGame.UI
{
    [RequireComponent(typeof(SpriteRenderer))] // aggiunge da solo lo SpriteRenderer
    public class PokemonUI : MonoBehaviour
    {
        // Attivo per il giocatore (di spalle), spento per l'avversario (di fronte)
        private bool showBack;

        private Pokemon pokemon;

        public void SetPokemon(Pokemon pokemon)
        {
            this.pokemon = pokemon;

            if (pokemon == null) return;

            showBack = pokemon.GetTrainer() is PlayerTrainer;

            Specie specie = pokemon.GetSpecie();
            GetComponent<SpriteRenderer>().sprite =
                showBack ? specie.GetBackSprite() : specie.GetFrontSprite();
        }
    }
}

