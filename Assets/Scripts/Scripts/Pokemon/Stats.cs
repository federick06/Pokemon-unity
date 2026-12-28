using System;
using UnityEngine;

namespace PokemonGame
{
    /*
        Statistiche base di una specie.
        Serializable permette a Unity di mostrarle nell'Inspector dentro l'asset Specie.
    */
    [Serializable]
    public class Stats
    {
        [SerializeField] private int health;
        [SerializeField] private int attack;
        [SerializeField] private int specialAttack;
        [SerializeField] private int defense;
        [SerializeField] private int specialDefense;
        [SerializeField] private int speed;

        public int GetHealth() { return this.health; }
        public int GetAttack() { return this.attack; }
        public int GetSpecialAttack() { return this.specialAttack; }
        public int GetDefense() { return this.defense; }
        public int GetSpecialDefense() { return this.specialDefense; }
        public int GetSpeed() { return this.speed; }
    }
}
