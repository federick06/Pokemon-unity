using System;
using System.Linq;
using PokemonGame;
using UnityEngine;
using UnityEngine.UI;

public class DrawMoves : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //SerializeField indica ceh devo trascinare qualcosa direttamente dall'editor
    [SerializeField] private Transform movesPanel;
    Field field = new Field();
    PlayerTrainer trainer1;
    AITrainer trainer2;


    void Start()
    {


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
                foreach (Pokemon activePokemon in field.GetCurrentPokemons())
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
            (Pokemon owner, Field context, BattleEvent battleEvent) => {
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
            (Pokemon owner, Field field, BattleEvent battleEvent) => {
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
        (Pokemon owner, Field field, BattleEvent battleEvent) => {
            int maxHealth = owner.GetMaxHealth();
            if (battleEvent.damage < maxHealth || owner.GetHealth() != maxHealth) return false;

            battleEvent.damage = 0;
            owner.SetHealth(1); // lascia il pokemon con 1 hp;
            return true;


        },
        "left him on 1 hp");

        Ability drizzle = new Ability(
            "Drizzle", TriggerTiming.ON_SWITCH_IN,
            (Pokemon owner, Field context, BattleEvent battleEvent) => {
                context.SetWeather(rain);
                return true;
            }, "rain begins to fall"
        );

        Ability sandStream = new Ability(
            "Sand Stream", TriggerTiming.ON_SWITCH_IN,
            (Pokemon owner, Field context, BattleEvent battleEvent) => {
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
            (Pokemon pokemon, Field field) => { return true; }, TriggerTiming.BEFORE_PLAYER_MOVE, true,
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
                     (Pokemon owner, Pokemon target, Field field) => { target.AddStatus(Paralysis); }
                     );

        Move[] volcanionMoves = { flamethrower, hydroPump, vineWhip, thunderWave };
        Move[] bulbasaurMoves = { vineWhip, poisonSting, tackle, shadowBall };
        Move[] dreepyMoves = { shadowBall, tackle, flamethrower, hydroPump };

        Pokemon volcanion = new Pokemon(1, "Volcanion", new[] { fire, water }, volcanionMoves, 5, 100, 721,
                      new Stats(100, 70, 30, 30, 30, 70), null);
        Pokemon bulbasaur = new Pokemon(2, "Bulbasaur", new[] { grass, poison }, bulbasaurMoves, 5, 100, 1,
                      new Stats(100, 60, 60, 40, 40, 60), null);
        Pokemon dreepy = new Pokemon(3, "Dreepy", new[] { dragon, ghost }, dreepyMoves, 5, 100, 885,
                   new Stats(100, 60, 60, 40, 40, 60), null);

        volcanion.SetAbility(intimidate);
        bulbasaur.SetAbility(sandStream);
        PlayerTrainer trainer1 = new PlayerTrainer("Ash", new[] { volcanion, dreepy });
        AITrainer trainer2 = new AITrainer("Misty", new[] { bulbasaur });
        trainer1.SetOpponents(new[] { trainer2, null });
        trainer2.SetOpponents(new[] { trainer1, null });

        Potion smallPotion = new Potion(1, "Potion", "Restores 20 HP", 20);
        PokemonGame.Item pizzaLeftovers = new PokemonGame.Item(
            4, "pizza's Leftovers", "Restores some HP every turn",
            (Pokemon target, Field field, bool isAssigned) => {
                target.SetHealth((int)(target.GetHealth() + target.GetMaxHealth() / 32.0));
                return true;
            },
            (Pokemon owner, Field field, bool isAssigned) => { return isAssigned; }, true,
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

    // Update is called once per frame
    void Update()
    {
        field.Step();
        Debug.Log("Current Health: ");
        Debug.Log($"{trainer1.GetName()}'s {trainer1.GetCurrentPokemon().GetName()}: {trainer1.GetCurrentPokemon().GetHealth()}");
        Debug.Log($"{trainer2.GetName()}'s {trainer2.GetCurrentPokemon().GetName()}: {trainer2.GetCurrentPokemon().GetHealth()}");

        Debug.Log("statuses");
        Debug.Log($"{trainer1.GetName()}'s {trainer1.GetCurrentPokemon().GetName()}: ");
        foreach (ActiveStatus activeStatus in trainer1.GetCurrentPokemon().GetStatuses())
        {
            var status = activeStatus.status;
            Debug.Log($"{status.GetName()} durationLeft: {activeStatus.durationLeft}");
        }
        foreach (ActiveStatus activeStatus in trainer2.GetCurrentPokemon().GetStatuses())
        {
            var status = activeStatus.status;
            Debug.Log($"{status.GetName()} durationLeft: {activeStatus.durationLeft}");
        }

        if (trainer1.GetCurrentPokemon().GetHealth() == 0)
        {
            if (trainer1.HasLivingPokemon())
            {
                trainer1.PrintTeam();
                int newPokemonId = -1;
                do
                {

                    //std::cout << "select new pokemon's id: ";
                    //std::cin >> newPokemonId;
                    try
                    {
                        trainer1.SwitchPokemon(trainer1.GetCurrentPokemon().GetId(), newPokemonId);
                    }
                    catch (ArgumentException)
                    {
                        continue;
                    }
                    break;
                } while (true);
            }
            else
            {
                Debug.Log($"{trainer2.GetName()} wins!");
                return;
            }
        }
        if (trainer2.GetCurrentPokemon().GetHealth() == 0)
        {
            if (trainer2.HasLivingPokemon())
            {
                trainer2.PrintTeam();
                int newPokemonId = -1;
                do
                {
                    //std::cout << "select new pokemon's id: ";
                    //std::cin >> newPokemonId;
                    try
                    {
                        trainer2.SwitchPokemon(trainer2.GetCurrentPokemon().GetId(), newPokemonId);
                    }
                    catch (ArgumentException e)
                    {
                        Debug.Log($"error {e.Message}");
                        continue;
                    }
                    break;
                } while (true);
            }
            else
            {
                Debug.Log($"{trainer1.GetName()} wins!");
                return;
            }
        }


        return;
    }

    void DrawMovesButton()
    {
        foreach (Transform child in movesPanel)
        {
            if (child.CompareTag("MoveSelector"))
            {
                Button button = child.GetComponent<Button>();
                // ...
            }
        }
    }
}

