using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokemonGame.UI
{
    public class DrawMoves : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        //SerializeField indica ceh devo trascinare qualcosa direttamente dall'editor
        [SerializeField] private Transform movesPanel;
        [SerializeField] private Transform actionPanel;


        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public void DrawMovesButton(PlayerTrainer trainer, System.Action onMoveSelected)
        {
            actionPanel.gameObject.SetActive(false);
            movesPanel.gameObject.SetActive(true);


            Move[] moves = trainer.GetCurrentPokemon().GetMoves();
            Button[] buttons = movesPanel.GetComponentsInChildren<Button>(true); //i bottoni delle mosse

            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i; // copia per la lambda
                bool inBound = i < moves.Length;
                buttons[i].gameObject.SetActive(inBound); //nasconde i bottoni senza mosse
                if (!inBound) continue;

                buttons[i].GetComponentInChildren<TMP_Text>(true).text = moves[i].GetName();
                buttons[i].onClick.RemoveAllListeners();
                buttons[i].onClick.AddListener(() => OnMoveClicked(trainer, index, onMoveSelected));
            }
        }

        void OnMoveClicked(PlayerTrainer trainer, int index, System.Action onMoveSelected)
        {

            if (!trainer.SelectMove(index)) return;

            movesPanel.gameObject.SetActive(false);
            actionPanel.gameObject.SetActive(true);
            onMoveSelected(); // esegue PlayTurn

        }
    }
}
