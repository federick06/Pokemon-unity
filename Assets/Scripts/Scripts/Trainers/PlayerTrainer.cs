using System;
using UnityEngine;

namespace PokemonGame
{
    /*
        Allenatore controllato dal giocatore.
        L'interfaccia sceglie l'azione con SelectMove, SelectItem o SelectSwitch;
        quando HasSelectedAction() è true si può eseguire il turno.
    */
    public class PlayerTrainer : Trainer
    {
        private BattleAction selectedAction = null;

        public PlayerTrainer(string name, Pokemon[] team) : base(name, team)
        {
        }

        public bool HasSelectedAction() { return selectedAction != null; }

        /*
            Annulla la scelta fatta, per esempio se il giocatore torna indietro nel menu.
        */
        public void ClearSelectedAction() { selectedAction = null; }

        /*
            Sceglie una mossa del Pokémon attivo. L'indice parte da 0.
        */
        public bool SelectMove(int moveIndex)
        {
            Move[] moves = GetCurrentPokemon().GetMoves();
            if (moves == null || moveIndex < 0 || moveIndex >= moves.Length || moves[moveIndex] == null)
            {
                Debug.Log("Move index out of range.");
                return false;
            }

            selectedAction = moves[moveIndex];
            return true;
        }

        /*
            Sceglie un oggetto dell'inventario in base al suo id.
        */
        public bool SelectItem(int itemId)
        {
            if (!items.TryGetValue(itemId, out ItemStruct entry))
            {
                Debug.Log("Item not available.");
                return false;
            }

            selectedAction = entry.item;
            return true;
        }

        /*
            Sceglie il Pokémon da mandare in campo: dev'essere vivo e diverso da quello attivo.
        */
        public bool SelectSwitch(int pokemonId)
        {
            Pokemon selected = Array.Find(team, p => p != null && p.GetId() == pokemonId);
            if (selected == null || selected.GetHealth() <= 0 || selected == GetCurrentPokemon())
            {
                Debug.Log("Choose a living Pokemon other than the currently active one.");
                return false;
            }

            selectedAction = new Switch(pokemonId);
            return true;
        }

        /*
            Restituisce l'azione scelta dal giocatore e la azzera per il turno successivo.
        */
        public override BattleAction ChooseAction(Pokemon activePokemon, Pokemon opponentPokemon, Field context)
        {
            if (selectedAction == null)
            {
                throw new InvalidOperationException("The player has not selected an action yet");
            }

            BattleAction action = selectedAction;
            selectedAction = null;
            return action;
        }

        /*
            Stampa gli oggetti disponibili e le rispettive quantità.
        */
        public void PrintItems()
        {
            Debug.Log("Available items:");
            foreach (ItemStruct entry in items.Values)
            {
                Debug.Log($"id: {entry.itemId} {entry.counter}x {entry.item.GetName()}");
            }
        }
    }
}
