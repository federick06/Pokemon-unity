using System;
using System.Linq;
using UnityEngine;

namespace PokemonGame.UI
{
    public class Manager : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        //SerializeField indica ceh devo trascinare qualcosa direttamente dall'editor
        [SerializeField] private Transform movesPanel;
        [SerializeField] private Transform actionPanel;
        [SerializeField] private DrawMoves drawMoves;
        [SerializeField] private DrawTeam drawTeam;
        [SerializeField] private DrawMoves drawItems;

        Field field = new Field();
        PlayerTrainer trainer1;
        AITrainer trainer2;


        void Start()
        {
            movesPanel.gameObject.SetActive(false);

            PokemonType fire = new PokemonType("Fire", 1);
            PokemonType water = new PokemonType("Water", 2);
            PokemonType poison = new PokemonType("Poison", 3);
            PokemonType grass = new PokemonType("Grass", 4);
            PokemonType dragon = new PokemonType("Dragon", 5);
            PokemonType ghost = new PokemonType("Ghost", 6);
            PokemonType normal = new PokemonType("Normal", 7);
            PokemonType fighting = new PokemonType("Fighting", 8);
            PokemonType ground = new PokemonType("Ground", 9);
            PokemonType rock = new PokemonType("Rock", 10);
            PokemonType electric = new PokemonType("Electric", 11);

            fire.SetWeaknesses(new int[] { 2, 9, 10 });
            water.SetWeaknesses(new int[] { 4, 11 });
            grass.SetWeaknesses(new int[] { 1, 3 });
            poison.SetWeaknesses(new int[] { 9 });
            ground.SetWeaknesses(new int[] { 2, 4 });
            rock.SetWeaknesses(new int[] { 2, 4, 8, 9 });
            dragon.SetWeaknesses(new int[] { 5 });
            ghost.SetWeaknesses(new int[] { 6 });
            normal.SetWeaknesses(new int[] { 8 });
            electric.SetWeaknesses(new int[] { 9 });

            fire.SetStrengths(new int[] { 1, 4 });
            water.SetStrengths(new int[] { 1, 2 });
            grass.SetStrengths(new int[] { 2, 9 });
            poison.SetStrengths(new int[] { 3, 4, 8 });
            fighting.SetStrengths(new int[] { 10 });
            ground.SetStrengths(new int[] { 3, 10 });
            rock.SetStrengths(new int[] { 1, 3, 7 });
            dragon.SetStrengths(new int[] { 1, 2, 4 });
            ghost.SetStrengths(new int[] { 3 });
            normal.SetStrengths(new int[] { });
            electric.SetStrengths(new int[] { 2 });

            ghost.SetImmunities(new int[] { 7, 8 });
            normal.SetImmunities(new int[] { 6 });

            Weather rain = new Weather(
                "Rain", 5,
                (Field field, BattleEvent battleEvent) => {
                    var move = battleEvent.action as Move;
                    if (move == null || battleEvent.source == null || battleEvent.target == null ||
                        battleEvent.damage == null)
                        return false;

                    if (move.GetType().GetCode() == water.GetCode())
                        battleEvent.damage = (int)(battleEvent.damage * 1.5); // potenzia le mosse ti tipo acqua
                    if (move.GetType().GetCode() == fire.GetCode())
                        battleEvent.damage = (int)(battleEvent.damage / 1.5); // depotenzia le mosse di tipo fuoco
                    return true;
                }, TriggerTiming.BEFORE_PLAYER_MOVE, ""
            );

            Weather sandStorm = new Weather(
                "Sandstorm", 5,
                (Field field, BattleEvent battleEvent) => {
                    foreach (PokemonGame.Pokemon activePokemon in field.GetCurrentPokemons())
                    {
                        if (activePokemon.GetHealth() <= 0)
                            continue;

                        int[] immuneCodes = { ground.GetCode(), rock.GetCode() };
                        bool isImmune = activePokemon.GetTypes().Any((PokemonType type) => immuneCodes.Contains(type.GetCode()));

                        if (isImmune)
                            continue;

                        int damage = Mathf.Max(1, activePokemon.GetMaxHealth() / 16);
                        activePokemon.Damage(damage, field);
                    }
                    return true;
                },
                TriggerTiming.AFTER_TURN, "the sand storm damages the pokemons"
            );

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

            PokemonGame.Pokemon volcanion = new PokemonGame.Pokemon(1, "Volcanion", new[] { fire, water }, volcanionMoves, 5, 100, 721,
                          new Stats(100, 70, 30, 30, 30, 70), null);
            PokemonGame.Pokemon bulbasaur = new PokemonGame.Pokemon(2, "Bulbasaur", new[] { grass, poison }, bulbasaurMoves, 5, 100, 1,
                          new Stats(100, 60, 60, 40, 40, 60), null);
            PokemonGame.Pokemon dreepy = new PokemonGame.Pokemon(3, "Dreepy", new[] { dragon, ghost }, dreepyMoves, 5, 100, 885,
                       new Stats(100, 60, 60, 40, 40, 60), null);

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
        }



        public void OnAttackClicked()
        {
            drawMoves.DrawMovesButton(trainer1, PlayTurn);
        }

        public void OnSwitchClicked()
        {
            drawTeam.DrawTeamButton(trainer1, PlayTurn);
        }

        public void PlayTurn()
        {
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
