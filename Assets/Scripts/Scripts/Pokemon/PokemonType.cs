using System.Collections.Generic;

namespace PokemonGame
{
    public class PokemonType
    {
        private readonly string name;
        private readonly int code;
        private List<int> weaknesses = new List<int>();
        private List<int> strengths = new List<int>();
        private List<int> immunities = new List<int>();

        // Crea un tipo con il nome e il codice identificativo specificati.
        public PokemonType(string name, int code)
        {
            this.name = name;
            this.code = code;
        }

        public string GetName() { return this.name; }
        public int GetCode() { return this.code; }
        public IReadOnlyList<int> GetWeaknesses() { return this.weaknesses; } //IReadOnlyList lista senza funzioni che permettono di modificarla
        public IReadOnlyList<int> GetStrengths() { return this.strengths; }
        public IReadOnlyList<int> GetImmunities() { return this.immunities; }

        public void SetWeaknesses(IEnumerable<int> values) => this.weaknesses = new List<int>(values);
        public void SetStrengths(IEnumerable<int> values) => this.strengths = new List<int>(values);
        public void SetImmunities(IEnumerable<int> values) => this.immunities = new List<int>(values);
    }
}
