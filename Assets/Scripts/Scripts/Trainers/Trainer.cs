using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PokemonGame
{
    public class ItemStruct
    {
        public int itemId;
        public ItemInterface item;
        public int counter;

        public ItemStruct(int itemId, ItemInterface item, int counter)
        {
            this.itemId = itemId;
            this.item = item;
            this.counter = counter;
        }
    };
    public abstract class Trainer
    {

        protected readonly string name;
        protected Pokemon[] team;
        protected readonly Dictionary<int, ItemStruct> items = new Dictionary<int, ItemStruct>();

        protected int currentPokemonIndex = 0; // Index of the currently active Pokemon
        protected Trainer[] opponents = new Trainer[0];

        protected static void ValidateTeam(Pokemon[] team)
        {
            if (team == null || team.Length == 0 || team.Length > 6)
            {
                throw new ArgumentException("A trainer's team must contain between 1 and 6 Pokemon");
            }
        }

        public Trainer(string name, Pokemon[] team)
        {
            this.name = name;
            this.team = team;
            Trainer.ValidateTeam(this.team);

            foreach (var member in team)
            {
                member.SetTrainer(this);
            }
        }

        public string GetName() { return this.name; }
        public Pokemon[] GetTeam() { return this.team; }
        public Pokemon GetCurrentPokemon() { return this.team[this.currentPokemonIndex]; }
        public Trainer[] GetOpponents() { return this.opponents; }
        public List<ItemStruct> GetItems() { return this.items.Values.ToList(); } // trasforma tutti i valori del dictionary in una lista

        public void SetPokemon(Pokemon newPokemon, int index) { this.team[index] = newPokemon; }
        public void SetTeam(Pokemon[] newTeam) { this.team = newTeam; }
        public void SetOpponents(Trainer[] newOpponents) { this.opponents = newOpponents; }

        /*
        Aggiunge oggetti all'inventario o incrementa la quantità già presente.
        */
        public void AddItem(ItemInterface item, int count = 1)
        {
            this.items.Add(item.GetId(), new ItemStruct(item.GetId(), item, count));
        }

        /*
            Consuma un'unità dell'oggetto indicato e lo rimuove quando la quantità raggiunge zero.
        */
        public void ConsumeItem(int itemId)
        {
            if (--(this.items[itemId].counter) == 0) this.items.Remove(itemId);
        }

        /*
            Seleziona l'azione che l'allenatore intende eseguire nel turno.
        */
        public abstract BattleAction ChooseAction(Pokemon activePokemon, Pokemon opponentPokemon, Field context);

        /*
            Indica se almeno un Pokémon della squadra è ancora in grado di combattere.
        */
        public bool HasLivingPokemon()
        {
            return Array.Exists(team, p => p != null && p.GetHealth() > 0);
        }

        public void SwitchPokemon(int outPokemonId, int inPokemonId)
        {
            // cerca il pokemon che deve entrare in base al suo id
            int inIndex = Array.FindIndex(team, p => p != null && p.GetId() == inPokemonId);

            if (inIndex == -1)
                throw new ArgumentException("Pokemon not found");
            if (team[inIndex].GetHealth() <= 0)
                throw new ArgumentException("Pokemon not alive");

            team[currentPokemonIndex].OnSwitch();
            currentPokemonIndex = inIndex;
        }

        public void PrintTeam()
        {
            foreach (var member in team)
            {
                int percent = member.GetHealth() * 100 / member.GetMaxHealth();
                bool isCurrent = member == GetCurrentPokemon();
                string current = isCurrent ? " CURRENT" : "";

                Debug.Log($"id: {member.GetId()} name: {member.GetName()} " +
                          $"currentHealth: {member.GetHealth()} {percent}%{current}");

            }
        }

    }
}
