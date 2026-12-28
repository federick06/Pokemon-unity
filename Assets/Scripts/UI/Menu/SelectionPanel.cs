using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PokemonGame.UI
{
    /*
        Pannello che mostra una lista di elementi, uno per bottone.
        Le classi figlie decidono solo come disegnare un singolo bottone.
    */
    public abstract class SelectionPanel<T> : MonoBehaviour
    {
        protected abstract void Draw(Button button, T item);

        /*
            Apre il pannello. onSelected riceve l'indice dell'elemento cliccato.
        */
        public void Show(IReadOnlyList<T> items, Action<int> onSelected)
        {
            gameObject.SetActive(true);
            Button[] buttons = GetComponentsInChildren<Button>(true);

            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i; // copia per la lambda
                bool hasItem = i < items.Count;
                buttons[i].gameObject.SetActive(hasItem); // nasconde i bottoni in più
                buttons[i].onClick.RemoveAllListeners();
                if (!hasItem) continue;

                Draw(buttons[i], items[i]);
                buttons[i].onClick.AddListener(() => onSelected(index));
            }
        }

        public void Hide() { gameObject.SetActive(false); }
    }
}
