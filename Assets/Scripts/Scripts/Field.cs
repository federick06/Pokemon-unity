using System;
using System.Collections.Generic;

namespace PokemonGame
{
    public enum TriggerTiming : int
    {
        BEFORE_PLAYER_MOVE,
        AFTER_PLAYER_MOVE,
        BEFORE_OPPONENT_MOVE,
        AFTER_OPPONENT_MOVE,
        ON_POKEMON_FAINT,
        ON_OPPONENT_FAINT,
        ON_DAMAGE_RECEIVE,
        ON_SWITCH_IN,
        AFTER_TURN
    }

    public class ActionUser
    {
        public BattleAction action;
        public Pokemon userPokemon;
        public Pokemon targetPokemon;
        public Trainer trainer;

        public ActionUser(BattleAction action, Pokemon userPokemon, Pokemon targetPokemon, Trainer trainer)
        {
            this.action = action;
            this.userPokemon = userPokemon;
            this.targetPokemon = targetPokemon;
            this.trainer = trainer;
        }
    }

    public class BattleEvent
    {
        public TriggerTiming timing;
        public Pokemon source;
        public Pokemon target;
        public bool? canceled = null; //rifermento
        public BattleAction action = null;
        public int? damage = null; //riferimento

        public BattleEvent(TriggerTiming timing, Pokemon source, Pokemon target, bool? canceled = null, BattleAction action = null, int? damage = null)
        {
            this.timing = timing;
            this.source = source;
            this.target = target;
            this.canceled = canceled;
            this.action = action;
            this.damage = damage;
        }
    };
    public class Field
    {
        private int turn = 0;
        private Trainer trainer1;
        private Trainer trainer2;
        private ActiveWeather activeWeather = null; // null = nessun meteo in corso
        private ActionUser currentAction;

        /*
        Determina quale delle due azioni eseguire per prima in base a categoria, priorità e
        velocità.
        */
        private ActionUser GetFirstAction(ActionUser action1, ActionUser action2)
        {
            if (action1.action.GetOrderGroup() != action2.action.GetOrderGroup())
            {
                return action1.action.GetOrderGroup() > action2.action.GetOrderGroup() ? action1 : action2;
            }

            if (action1.action.GetPriority() > action2.action.GetPriority())
            {
                return action1;
            }
            else if (action1.action.GetPriority() < action2.action.GetPriority())
            {
                return action2;
            }
            else
            {
                int pokemon1Speed = action1.userPokemon.GetSpeed();
                int pokemon2Speed = action2.userPokemon.GetSpeed();
                if (pokemon1Speed > pokemon2Speed)
                {
                    return action1;
                }
                else if (pokemon1Speed < pokemon2Speed)
                {
                    return action2;
                }
                else
                {
                    return (UnityEngine.Random.value % 2 == 0) ? action1 : action2;
                }
            }
        }

        public Field()
        {
            this.turn = 0;
            this.trainer1 = null;
            this.trainer2 = null;
            currentAction = null;
        }

        public void SetTrainers(Trainer t1, Trainer t2)
        {
            trainer1 = t1;
            trainer2 = t2;
        }

        /*
            Avanza il contatore del turno.
        */
        public void NextTurn() { turn++; }

        public int GetTurn() { return turn; }

        public ActionUser GetCurrentAction() { return currentAction; }
        public Trainer GetTrainer1() { return trainer1; }
        public Trainer GetTrainer2() { return trainer2; }

        public List<Pokemon> GetCurrentPokemons()
        {
            return new List<Pokemon> { trainer1.GetCurrentPokemon(), trainer2.GetCurrentPokemon() };
        }

        public void SetCurrentAction(ActionUser newAction)
        {
            this.currentAction = newAction;
        }

        public void SetWeather(Weather newWeather)
        {
            // Un ActiveWeather nuovo riparte sempre dalla durata piena.
            // Passare null toglie il meteo.
            this.activeWeather = newWeather == null ? null : new ActiveWeather(newWeather);
        }

        public void DispatchEvent(BattleEvent battleEvent)
        {
            Pokemon owner;
            Pokemon other;

            switch (battleEvent.timing)
            {
                case TriggerTiming.BEFORE_PLAYER_MOVE:
                case TriggerTiming.AFTER_PLAYER_MOVE:
                case TriggerTiming.ON_OPPONENT_FAINT:
                case TriggerTiming.ON_SWITCH_IN:
                case TriggerTiming.AFTER_TURN:
                    owner = battleEvent.source;
                    other = battleEvent.target;
                    break;

                case TriggerTiming.BEFORE_OPPONENT_MOVE:
                case TriggerTiming.AFTER_OPPONENT_MOVE:
                case TriggerTiming.ON_POKEMON_FAINT:
                case TriggerTiming.ON_DAMAGE_RECEIVE:
                    owner = battleEvent.target;
                    other = battleEvent.source;
                    break;

                default:
                    throw new ArgumentException("Unknown battle event timing");
            }

            if (owner == null)
            {
                throw new ArgumentException("Battle event has no owner");
            }
            if (other == null)
            {
                other = owner;
            }

            // Dispatches one event to its receiving Pokemon and that Pokemon's assigned effects.
            // AFTER_TURN calls this once for each active Pokemon; weather is dispatched separately.
            void DispatchForOwner(Pokemon eventOwner, Pokemon eventOther, BattleEvent routedEvent)
            {
                if (eventOwner == null)
                {
                    throw new ArgumentException("Battle event has no owner");
                }

                // Events without a counterpart treat the owner as both participants.
                if (eventOther == null)
                {
                    eventOther = eventOwner;
                }

                void DispatchAbility()
                {
                    //esegue l'abilità solo se ce l'ha
                    eventOwner.GetAbility()?.OnEvent(eventOwner, routedEvent, this);
                }

                void DispatchItem()
                {
                    //esegue l'item solo se ce l'ha
                    eventOwner.GetAssignedItem()?.OnEvent(eventOwner, eventOther, routedEvent, this);
                }

                void DispatchStatus()
                {
                    //esegue l'item solo se ce l'ha
                    foreach (var activeStatus in eventOwner.GetStatuses())
                    {
                        activeStatus.status?.OnEvent(this, routedEvent);

                    }
                }

                // Damage abilities run before items; other event items run before abilities.
                if (routedEvent.timing == TriggerTiming.ON_DAMAGE_RECEIVE)
                {
                    DispatchAbility();
                    DispatchStatus();
                    DispatchItem();
                }
                else
                {
                    DispatchItem();
                    DispatchStatus();
                    DispatchAbility();
                }

            }

            DispatchForOwner(owner, other, battleEvent);
            // AFTER_TURN applies to both active Pokemon; reverse the participants for the second.
            // Weather is dispatched once below rather than once per Pokemon.
            if (battleEvent.timing == TriggerTiming.AFTER_TURN && battleEvent.target != null)
            {
                // serve un evento nuovo: BattleEvent è una classe, assegnarlo non lo copia
                var otherPokemonEvent = new BattleEvent(battleEvent.timing, battleEvent.target, battleEvent.source,
                    battleEvent.canceled, battleEvent.action, battleEvent.damage);
                DispatchForOwner(otherPokemonEvent.source, otherPokemonEvent.target, otherPokemonEvent);
            }

            activeWeather?.GetWeather().OnEvent(this, battleEvent);

        }

        public void StartBattle()
        {
            var pokemon1 = trainer1.GetCurrentPokemon();
            var pokemon2 = trainer2.GetCurrentPokemon();

            DispatchEvent(new BattleEvent(TriggerTiming.ON_SWITCH_IN, pokemon1, pokemon2));
            DispatchEvent(new BattleEvent(TriggerTiming.ON_SWITCH_IN, pokemon2, pokemon1));
        }

        /*
            Raccoglie le azioni degli allenatori, ne determina l'ordine e le esegue.
        */
        public void Step()
        {
            Pokemon pokemon1 = trainer1.GetCurrentPokemon();
            Pokemon pokemon2 = trainer2.GetCurrentPokemon();

            BattleAction chosenAction1 = trainer1.ChooseAction(pokemon1, pokemon2, this);
            BattleAction chosenAction2 = trainer2.ChooseAction(pokemon2, pokemon1, this);

            ActionUser action1 = new ActionUser(chosenAction1, pokemon1, pokemon2, trainer1);
            ActionUser action2 = new ActionUser(chosenAction2, pokemon2, pokemon1, trainer2);

            ActionUser firstAction = GetFirstAction(action1, action2);
            ActionUser secondAction = firstAction == action1 ? action2 : action1;

            pokemon1.Step(this);
            pokemon2.Step(this);

            firstAction.action.Execute(firstAction, this);
            secondAction.userPokemon = secondAction.trainer.GetCurrentPokemon();
            secondAction.targetPokemon = firstAction.trainer.GetCurrentPokemon();
            if (secondAction.userPokemon.GetHealth() > 0)
            {
                secondAction.action.Execute(secondAction, this);
            }

            SetCurrentAction(null);
            DispatchEvent(new BattleEvent(TriggerTiming.AFTER_TURN, trainer1.GetCurrentPokemon(), trainer2.GetCurrentPokemon()));

            // Dopo gli effetti di fine turno, così il meteo agisce anche nel suo ultimo turno
            StepWeather();
        }

        /*
            Consuma un turno del meteo e lo toglie quando è finito.
        */
        private void StepWeather()
        {
            if (activeWeather == null) return;

            activeWeather.Step();
            if (activeWeather.IsOver())
            {
                UnityEngine.Debug.Log($"{activeWeather.GetWeather().GetName()} ended");
                activeWeather = null;
            }
        }


    }
}
