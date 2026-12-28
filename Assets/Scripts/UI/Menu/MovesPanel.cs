using TMPro;
using UnityEngine.UI;

namespace PokemonGame.UI
{
    public class MovesPanel : SelectionPanel<Move>
    {
        protected override void Draw(Button button, Move move)
        {
            button.GetComponentInChildren<TMP_Text>(true).text = move.GetName();
        }
    }
}
