using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PokemonGame.UI
{
    public class Manager : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        //SerializeField indica che devo trascinare qualcosa direttamente dall'editor
        [SerializeField] private Transform actionPanel;
        [SerializeField] private PokemonUI playerUI;
        [SerializeField] private PokemonUI enemyUI;


        // Asset delle specie, da trascinare dall'Inspector.
        // Provvisorio: più avanti la squadra starà in un asset dell'allenatore.
        [SerializeField] private Specie volcanionData;
        [SerializeField] private Specie bulbasaurData;
        [SerializeField] private Specie dreepyData;

        [SerializeField] private PokemonType fire;
        [SerializeField] private PokemonType water;
        [SerializeField] private PokemonType poison;
        [SerializeField] private PokemonType grass;
        [SerializeField] private PokemonType dragon;
        [SerializeField] private PokemonType ghost;
        [SerializeField] private PokemonType normal;
        [SerializeField] private PokemonType fighting;
        [SerializeField] private PokemonType ground;
        [SerializeField] private PokemonType rock;
        [SerializeField] private PokemonType electric;

        // Asset dei meteo: effetto, durata e messaggio si cambiano dall'Inspector
        [SerializeField] private Weather rain;
        [SerializeField] private Weather sandStorm;

        // questi si trovano da soli in Awake
        private MovesPanel movesPanel;
        private TeamPanel teamPanel;
        private ItemPanel itemPanel;


        Field field = new Field();
        PlayerTrainer trainer1;
        AITrainer trainer2;


        void Awake()
        {
            // Include: li trova anche se nella scena sono disattivati
            movesPanel = FindAnyObjectByType<MovesPanel>(FindObjectsInactive.Include);
            teamPanel = FindAnyObjectByType<TeamPanel>(FindObjectsInactive.Include);
            itemPanel = FindAnyObjectByType<ItemPanel>(FindObjectsInactive.Include);
            movesPanel.Hide();
            teamPanel.Hide();
            itemPanel.Hide();
        }

        void Start()
        {

            // abilities
            Ability intimidate = new Ability(
                "Intimidate", TriggerTiming.ON_SWITCH_IN,
                (PokemonGame.Pokemon owner, Field context, BattleEvent battleEvent) => {
                    var opponentTrainers = owner.GetTrainer().GetOpponents();
                    foreach (var trainer in opponentTrainers)
                    {
                        if (trainer == null) return false;
                        trainer.GetCurrentPokemon().ChangeStatStage(BattleStat.Attack, -1); // diminuisce l'attacco di 1
                        return true;
                    }
                    return false;
                },
                "lowers the opponent's attack"
            );

            Ability solidRock = new Ability(
                "Solidrock", TriggerTiming.ON_DAMAGE_RECEIVE,
                (PokemonGame.Pokemon owner, Field field, BattleEvent battleEvent) => {
                    // le mosse superefficaci fanno meno danno
                    var move = battleEvent.action as Move;
                    if (move == null || battleEvent.target == null || battleEvent.damage == null)
                        return false;

                    float effectiveness = (float)move.EvaluateTypeEffectiveness(battleEvent.source.GetTypes(), battleEvent.target.GetTypes(), field);
                    if (effectiveness <= 1.0) return false;

                    battleEvent.damage = (int)(battleEvent.damage / 1.5); // diminuisce la potenza delle mosse super efficaci
                    return true;


                },
                "reduced the power of supereffective moves"
            );

            Ability sturdy = new Ability(
                "sturdy", TriggerTiming.ON_DAMAGE_RECEIVE,
                (PokemonGame.Pokemon owner, Field field, BattleEvent battleEvent) => {
                    int maxHealth = owner.GetMaxHealth();
                    if (battleEvent.damage < maxHealth || owner.GetHealth() != maxHealth) return false;

                    battleEvent.damage = 0;
                    owner.SetHealth(1); // lascia il pokemon con 1 hp;
                    return true;


                },
                "left him on 1 hp"
            );

            Ability drizzle = new Ability(
                "Drizzle", TriggerTiming.ON_SWITCH_IN,
                (PokemonGame.Pokemon owner, Field context, BattleEvent battleEvent) => {
                    context.SetWeather(rain);
                    return true;
                }, "rain begins to fall"
            );

            Ability sandStream = new Ability(
                "Sand Stream", TriggerTiming.ON_SWITCH_IN,
                (PokemonGame.Pokemon owner, Field context, BattleEvent battleEvent) => {
                    context.SetWeather(sandStorm);
                    return true;
                }, "sand sorm begins to stream"
            );

            // statuses
            StatModifiers paralysisModifiers = new StatModifiers();
            paralysisModifiers.speedMultiplier = 0.5F;

            PokemonGame.Status Paralysis = new PokemonGame.Status(
                1, "Paralysis", -1,
                (Field field, BattleEvent battleEvent) => {
                    bool blocked = UnityEngine.Random.value % 3 == 1;
                    if (blocked && battleEvent.canceled != null)
                    {
                        battleEvent.canceled = true;
                        Debug.Log("the user could not move becuase of paralysis");
                    }
                    return blocked;
                },
                (PokemonGame.Pokemon pokemon, Field field) => { return true; }, TriggerTiming.BEFORE_PLAYER_MOVE, true,
                paralysisModifiers
            );

            // moves
            Move flamethrower = new Move("Flamethrower", fire, MoveTipology.SPECIAL, 90, 100);
            Move hydroPump = new Move("Hydro Pump", water, MoveTipology.SPECIAL, 110, 80);
            Move vineWhip = new Move("Vine Whip", grass, MoveTipology.SPECIAL, 45, 100);
            Move poisonSting = new Move("Poison Sting", poison, MoveTipology.SPECIAL, 15, 100);
            Move shadowBall = new Move("Shadow Ball", ghost, MoveTipology.SPECIAL, 80, 100);
            Move tackle = new Move("Tackle", normal, MoveTipology.PHISCAL, 40, 100);
            Move thunderWave = new Move("Thunder Wave", electric, MoveTipology.SPECIAL, 0, 100,
                (PokemonGame.Pokemon owner, PokemonGame.Pokemon target, Field field) => { target.AddStatus(Paralysis); }
            );

            Move[] volcanionMoves = { flamethrower, hydroPump, vineWhip };
            Move[] bulbasaurMoves = { vineWhip, poisonSting, tackle, shadowBall };
            Move[] dreepyMoves = { shadowBall, tackle, flamethrower, hydroPump };

            // id, specie, tipi, mosse, livello, vita, abilità (assegnata sotto)
            var volcanion = new Pokemon(1, volcanionData, volcanionMoves, 5, 100, null);
            var bulbasaur = new Pokemon(2, bulbasaurData, bulbasaurMoves, 5, 100, null);
            var dreepy = new Pokemon(3, dreepyData, dreepyMoves, 5, 100, null);

            volcanion.SetAbility(intimidate);
            bulbasaur.SetAbility(sandStream);
            trainer1 = new PlayerTrainer("Ash", new[] { volcanion, dreepy });
            trainer2 = new AITrainer("Misty", new[] { bulbasaur });
            trainer1.SetOpponents(new[] { trainer2, null });
            trainer2.SetOpponents(new[] { trainer1, null });

            Potion smallPotion = new Potion(1, "Potion", "Restores 20 HP", 20);
            PokemonGame.Item pizzaLeftovers = new PokemonGame.Item(
                4, "pizza's Leftovers", "Restores some HP every turn",
                (PokemonGame.Pokemon target, Field field, bool isAssigned) => {
                    target.SetHealth((int)(target.GetHealth() + target.GetMaxHealth() / 32.0));
                    return true;
                },
                (PokemonGame.Pokemon owner, Field field, bool isAssigned) => { return isAssigned; }, true,
                TriggerTiming.AFTER_TURN, AfterUsePolicy.KEEP
            );
            Berry oranBerry = new HealingBerry(
                2, "Orange Berry", "Restores 30 HP", TriggerTiming.AFTER_OPPONENT_MOVE, 30, 50);
            Berry occaBerry = new DamageReductionBerry(
                3, "Occa Berry", "Lowers fire type moves effectiveness", TriggerTiming.ON_DAMAGE_RECEIVE,
                15, fire);
            trainer2.GetCurrentPokemon().SetAssignedItem(occaBerry);

            trainer1.AddItem(smallPotion, 5);
            trainer2.AddItem(smallPotion, 5);

            field.SetTrainers(trainer1, trainer2);
            field.StartBattle(); // triggera gli eventi di switch in
                                 //printPokemonInfo(trainer1.GetTeam().First());
                                 //printPokemonInfo(trainer2.GetTeam().First());
            this.RefreshField();
        }

        public void RefreshField()
        {
            playerUI.SetPokemon(trainer1.GetCurrentPokemon());
            enemyUI.SetPokemon(trainer2.GetCurrentPokemon());
        }

        public void OnAttackClicked()
        {
            actionPanel.gameObject.SetActive(false);
            movesPanel.Show(trainer1.GetCurrentPokemon().GetMoves(),
                index => OnActionSelected(trainer1.SelectMove(index), movesPanel.Hide));
        }

        public void OnSwitchClicked()
        {
            Pokemon[] team = trainer1.GetTeam();
            actionPanel.gameObject.SetActive(false);
            teamPanel.Show(team,
                index => OnActionSelected(trainer1.SelectSwitch(team[index].GetId()), teamPanel.Hide));

        }

        public void OnInventoryClicked()
        {
            List<ItemStruct> items = trainer1.GetItems();
            actionPanel.gameObject.SetActive(false);
            itemPanel.Show(items,
                index => OnActionSelected(trainer1.SelectItem(items[index].item.GetId()), itemPanel.Hide));

        }

        /*
            Chiude il pannello ed esegue il turno, solo se la scelta è valida.
        */
        private void OnActionSelected(bool isValid, Action hidePanel)
        {
            if (!isValid) return;

            hidePanel();
            actionPanel.gameObject.SetActive(true);

            PlayTurn();

        }

        public void PlayTurn()
        {
            this.RefreshField();
            field.Step(); // attaccano tutti e due

            PokemonGame.Pokemon mine = trainer1.GetCurrentPokemon();
            PokemonGame.Pokemon foe = trainer2.GetCurrentPokemon();
            Debug.Log($"{trainer1.GetName()}'s {mine.GetName()}: {mine.GetHealth()}");
            Debug.Log($"{trainer2.GetName()}'s {foe.GetName()}: {foe.GetHealth()}");

            if (mine.GetHealth() == 0)
            {
                if (!trainer1.HasLivingPokemon())
                {
                    Debug.Log($"{trainer2.GetName()} wins!");
                    return;
                }
                // provvisorio: entra il primo ancora vivo, più avanti lo sceglierà il giocatore
                PokemonGame.Pokemon next = trainer1.GetTeam().First(p => p.GetHealth() > 0);
                trainer1.SwitchPokemon(mine.GetId(), next.GetId());
            }

            if (foe.GetHealth() == 0)
            {
                if (!trainer2.HasLivingPokemon())
                {
                    Debug.Log($"{trainer1.GetName()} wins!");
                    return;
                }
                PokemonGame.Pokemon next = trainer2.GetTeam().First(p => p.GetHealth() > 0);
                trainer2.SwitchPokemon(foe.GetId(), next.GetId());
            }
        }
    }
}
