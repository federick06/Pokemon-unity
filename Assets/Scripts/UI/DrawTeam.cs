using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokemonGame.UI
{
    public class DrawTeam : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        //SerializeField indica ceh devo trascinare qualcosa direttamente dall'editor
        [SerializeField] private Transform teamPanel;
        [SerializeField] private Transform actionPanel;


        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public void DrawTeamButton(PlayerTrainer trainer, System.Action onPokemonSelected)
        {
            actionPanel.gameObject.SetActive(false);
            teamPanel.parent.gameObject.SetActive(true);


            Pokemon[] team = trainer.GetTeam();
            Button[] buttons = teamPanel.GetComponentsInChildren<Button>(true); //i bottoni dei pokemon

            for (int i = 0; i < buttons.Length; i++)
            {
                bool hasPokemon = i < team.Length;
                buttons[i].gameObject.SetActive(hasPokemon);
                buttons[i].onClick.RemoveAllListeners();
                if (!hasPokemon) continue;

                Slider healthBar = buttons[i].GetComponentInChildren<Slider>(true);
                healthBar.maxValue = team[i].GetMaxHealth();
                healthBar.value = team[i].GetHealth();

                int id = team[i].GetId(); // copia per la lambda
                buttons[i].GetComponentInChildren<TMP_Text>(true).text = team[i].GetName();
                buttons[i].onClick.AddListener(() => OnSwitchClicked(trainer, id, onPokemonSelected));
            }

            void OnSwitchClicked(PlayerTrainer trainer, int pokemonId, System.Action onPokemonSelected)
            {

                if (!trainer.SelectSwitch(pokemonId)) return;

                teamPanel.parent.gameObject.SetActive(false);
                actionPanel.gameObject.SetActive(true);
                onPokemonSelected(); // esegue PlayTurn

            }
        }
    }
}
