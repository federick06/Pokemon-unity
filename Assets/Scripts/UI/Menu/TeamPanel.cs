using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokemonGame.UI
{
    public class TeamPanel : SelectionPanel<Pokemon>
    {
        Color SelectedColor = Color.orange;
        Color DefaultColor = Color.white;
        protected override void Draw(Button button, Pokemon pokemon)
        {
            button.GetComponentInChildren<TMP_Text>(true).text = pokemon.GetName();
            if (pokemon.GetTrainer().GetCurrentPokemon() == pokemon) button.image.color = SelectedColor;
            else button.image.color = DefaultColor;
            Slider healthBar = button.GetComponentInChildren<Slider>(true);
            healthBar.maxValue = pokemon.GetMaxHealth();
            healthBar.value = pokemon.GetHealth();
        }
    }
}
