using System.Collections.Generic;
using UnityEngine;

namespace PokemonGame
{
    [CreateAssetMenu(menuName = "Pokemon/Type")] //crea la voce nel menu "Create"
    public class PokemonType : ScriptableObject
    {
        [SerializeField] private string typeName;
        [SerializeField] private int code;
        [SerializeField] private List<int> weaknesses = new List<int>();
        [SerializeField] private List<int> strengths = new List<int>();
        [SerializeField] private List<int> immunities = new List<int>();

        public string GetName() { return this.typeName; }
        public int GetCode() { return this.code; }
        public IReadOnlyList<int> GetWeaknesses() { return this.weaknesses; } //IReadOnlyList lista senza funzioni che permettono di modificarla
        public IReadOnlyList<int> GetStrengths() { return this.strengths; }
        public IReadOnlyList<int> GetImmunities() { return this.immunities; }

        public void SetWeaknesses(IEnumerable<int> values) => this.weaknesses = new List<int>(values);
        public void SetStrengths(IEnumerable<int> values) => this.strengths = new List<int>(values);
        public void SetImmunities(IEnumerable<int> values) => this.immunities = new List<int>(values);
    }

}
