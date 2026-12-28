using UnityEngine;

namespace PokemonGame
{
    /*
        Dati comuni a tutti i Pokémon della stessa specie (es. Volcanion).
        È un asset: si crea da Create > Pokemon > Specie e si compila dall'Inspector.

        Contiene solo dati che non cambiano durante la battaglia. Vita, livello e
        soprannome sono del singolo esemplare, quindi stanno in Pokemon.
    */
    [CreateAssetMenu(menuName = "Pokemon/Specie")]
    public class Specie : ScriptableObject
    {
        // Niente readonly e niente costruttore: è Unity a creare l'oggetto e a riempire
        // i campi, e quelli readonly non li salva.
        [SerializeField] private int specieId;
        [SerializeField] private string specieName;
        [SerializeField] private PokemonType[] types;
        [SerializeField] private Stats baseStats;

        [Header("Sprite")]
        [SerializeField] private Sprite frontSprite; // visto di fronte: avversario
        [SerializeField] private Sprite backSprite;  // visto di spalle: giocatore

        public int GetSpecieId() { return this.specieId; }
        public string GetSpecieName() { return this.specieName; }
        public PokemonType[] GetTypes() { return this.types; }
        public Stats GetBaseStats() { return this.baseStats; }
        public Sprite GetFrontSprite() { return this.frontSprite; }
        public Sprite GetBackSprite() { return this.backSprite; }

        private void OnValidate()
        {
            if (types == null || types.Length == 0 || types.Length > 2)
                Debug.LogError("Una specie deve avere 1 o 2 tipi", this);
        }
    }
}
