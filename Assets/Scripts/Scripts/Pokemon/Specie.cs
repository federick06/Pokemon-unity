using System;

namespace PokemonGame {
    public class Specie
    {
        protected readonly string name;
        protected readonly PokemonType[] types;
        protected readonly int specieId;
        protected readonly Stats baseStats;

        public Specie(string name, int specieId, Stats baseStats, PokemonType[] types) {
            if (types.Length != 2)
                throw new ArgumentException("2 type needed");
            this.name = name;
            this.specieId = specieId;
            this.baseStats = baseStats;
            this.types = types;
        }

        public string GetName() {
            return this.name;
        }
        public PokemonType[] GetTypes() {
            return types;
        }
        public int GetSpecieId() {
            return this.specieId;
        }
        public Stats GetBaseStats() {
            return this.baseStats;
        }

    }

}
