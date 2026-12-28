using TMPro;
using UnityEngine.UI;

namespace PokemonGame.UI
{
    public class ItemPanel : SelectionPanel<ItemStruct>
    {
        protected override void Draw(Button button, ItemStruct itemStruct)
        {
            button.GetComponentInChildren<TMP_Text>(true).text = $"{itemStruct.item.GetName()} {itemStruct.counter}x";
        }
    }
}
