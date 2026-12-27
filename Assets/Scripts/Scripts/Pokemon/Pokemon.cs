using System.Collections.Generic;
using UnityEngine;

namespace PokemonGame
{



    public enum BattleStat
    {
        Attack,
        SpecialAttack,
        Defense,
        SpecialDefense,
        Speed
    };

    public struct StatStages
    {
        public int attack;
        public int specialAttack;
        public int defense;
        public int specialDefense;
        public int speed;
    };

    public class ActiveStatus
    {
        public int durationLeft;
        public Status status;

        public ActiveStatus(int durationLeft, Status status)
        {
            this.durationLeft = durationLeft;
            this.status = status;
        }
        public bool ShouldBeRemoved() { return durationLeft == 0; }
    };
    public class Pokemon : Specie
    {
        private readonly int id;
        private string nickname = "";
        private Move[] moves; // 4 max
        private int level;
        private int xp; // l'xp per il prossimo livello viene calcolata come livello attuale x 1000
        private int health;
        private int maxHealth;
        private ItemInterface assignedItem = null;
        private Trainer trainer;
        private Ability ability;
        private StatStages statsChanges = new StatStages();
        private readonly StatStages IV;
        private StatStages EV = new StatStages();
        private readonly List<ActiveStatus> statuses = new List<ActiveStatus>();

        public const float critRate = (float)(1.0 / 16.0);

        public Pokemon(int id, string name, PokemonType[] types, Move[] moveSet, int level, int health, int specieId, Stats baseStats, Ability ability, int xp = 0, ItemInterface assignedItem = null, Trainer trainer = null) : base(name, specieId, baseStats, types)
        {

            this.id = id;
            this.moves = moveSet;
            this.level = level;
            this.health = health;
            this.maxHealth = health;
            this.ability = ability;
            this.xp = xp;
            this.assignedItem = assignedItem;
            this.trainer = trainer;

            int min = 0;
            int max = 31;
            IV = new StatStages
            {
                attack = UnityEngine.Random.Range(min, ++max),
                specialAttack = UnityEngine.Random.Range(min, ++max),
                defense = UnityEngine.Random.Range(min, ++max),
                specialDefense = UnityEngine.Random.Range(min, ++max),
                speed = UnityEngine.Random.Range(min, ++max)
            };
        }

        public int GetId() { return this.id; }
        //public string GetName() { return this.name; }
        public Move[] GetMoves() { return this.moves; }
        public int GetLevel() { return this.level; }
        public int GetHealth() { return this.health; }
        public int GetMaxHealth() { return this.maxHealth; }
        public int GetAttack()
        {
            int attack = this.baseStats.GetAttack() + this.IV.attack + this.EV.attack;
            return (int)(attack * this.GetStatusMultiplier(BattleStat.Attack));
        }
        public int GetSpecialAttack()
        {
            int specialAttack = this.baseStats.GetSpecialAttack() + this.IV.specialAttack + this.EV.specialAttack;
            return (int)(specialAttack * this.GetStatusMultiplier(BattleStat.SpecialAttack));
        }
        public int GetDefense()
        {
            int defense = this.baseStats.GetDefense() + this.IV.defense + this.EV.defense;
            return (int)(defense * this.GetStatusMultiplier(BattleStat.Defense));
        }
        public int GetSpecialDefense()
        {
            int specialDefense = this.baseStats.GetSpecialDefense() + this.IV.specialDefense + this.EV.specialDefense;
            return (int)(specialDefense * this.GetStatusMultiplier(BattleStat.SpecialDefense));
        }

        public int GetSpeed()
        {
            int speed = this.baseStats.GetSpeed() + this.IV.speed + this.EV.speed;
            return (int)(speed * this.GetStatusMultiplier(BattleStat.Speed));
        }

        public StatStages GetIV() { return this.IV; }
        public StatStages GetEV() { return this.EV; }
        public ItemInterface GetAssignedItem() { return this.assignedItem; }
        public Trainer GetTrainer() { return this.trainer; }
        public Ability GetAbility() { return this.ability; }
        public StatStages GetStatsStages() { return this.statsChanges; }
        private float getStatMultiplier(int statValue)
        {
            if (statValue > 0)
                return Mathf.Pow(1.5F, statValue);
            if (statValue < 0)
                return Mathf.Pow(0.5F, -statValue);
            return 1.0F;
        }
        public float GetStatStagesMultiplier(BattleStat stat)
        {
            int stage;
            switch (stat)
            {
                case BattleStat.Attack:
                    stage = statsChanges.attack;
                    break;
                case BattleStat.SpecialAttack:
                    stage = statsChanges.specialAttack;
                    break;
                case BattleStat.Defense:
                    stage = statsChanges.defense;
                    break;
                case BattleStat.SpecialDefense:
                    stage = statsChanges.specialDefense;
                    break;
                case BattleStat.Speed:
                    stage = statsChanges.speed;
                    break;
                default:
                    return 1.0F;
            }

            return getStatMultiplier(stage);
        }
        public float GetStatusMultiplier(BattleStat stat)
        {

            float multiplier = 1.0F;
            statuses.ForEach((ActiveStatus activeStatus) => {

                StatModifiers modifiers = activeStatus.status.GetStatModifiers();
                switch (stat)
                {
                    case BattleStat.Attack:
                        multiplier *= modifiers.attackMultiplier;
                        break;
                    case BattleStat.SpecialAttack:
                        multiplier *= modifiers.specialAttackMultiplier;
                        break;
                    case BattleStat.Defense:
                        multiplier *= modifiers.defenseMultiplier;
                        break;
                    case BattleStat.SpecialDefense:
                        multiplier *= modifiers.specialDefenseMultiplier;
                        break;
                    case BattleStat.Speed:
                        multiplier *= modifiers.speedMultiplier;
                        break;
                }

            });
            return multiplier;
        }
        public List<ActiveStatus> GetStatuses() { return this.statuses; }

        public void SetHealth(int newHealth)
        {
            this.health = Mathf.Clamp(newHealth, 0, maxHealth);
        }
        public void SetLevel(int newLevel)
        {
            this.level = newLevel;
        }
        public void SetName(string newName)
        {
            this.nickname = newName;
        }
        public void SetMove(Move newMove, int index)
        {
            this.moves[index] = newMove;
        }
        public void SetAssignedItem(ItemInterface newItem)
        {
            this.assignedItem = newItem;
        }
        public void SetTrainer(Trainer newTrainer)
        {
            this.trainer = newTrainer;
        }
        public void SetAbility(Ability newAbility)
        {
            this.ability = newAbility;
        }

        // stats changes
        public void ChangeStatStage(BattleStat stat, int delta)
        {
            ref int stage = ref statsChanges.attack;
            switch (stat)
            {
                case BattleStat.Attack:
                    stage = ref statsChanges.attack;
                    break;
                case BattleStat.SpecialAttack:
                    stage = ref statsChanges.specialAttack;
                    break;
                case BattleStat.Defense:
                    stage = ref statsChanges.defense;
                    break;
                case BattleStat.SpecialDefense:
                    stage = ref statsChanges.specialDefense;
                    break;
                case BattleStat.Speed:
                    stage = ref statsChanges.speed;
                    break;
            }

            // il massimo di buff/debuff per ogni statistica è 6/-6
            stage = (int)(Mathf.Clamp((long)(stage) + delta, -6L, 6L));
        }
        public void ResetStatStage() { statsChanges = new StatStages(); }

        public void AddStatus(Status status)
        {
            statuses.Add(new ActiveStatus(status.GetDuration(), status));
        }
        public bool RemoveStatus(int statusId)
        {
            return statuses.RemoveAll(s => s.status.GetId() == statusId) > 0;
        }
        public void ResetStatuses() { statuses.Clear(); }

        public void Step(Field context)
        {
            // Riduce la durata degli status finiti e rimuove quelli scaduti.
            statuses.ForEach((ActiveStatus activeStatus) => {

                if (activeStatus.durationLeft > 0) --activeStatus.durationLeft; // Una durata negativa indica uno status permanente.
                if (activeStatus.ShouldBeRemoved())
                {
                    //activeStatus.status.onRemove();
                    statuses.Remove(activeStatus);
                }
            });
        }

        public void OnSwitch()
        {
            statuses.ForEach((ActiveStatus activeStatus) => {

                if (!activeStatus.status.GetIsPersistent()) statuses.Remove(activeStatus);
            });
        }

        /*
            Applica il danno e gli eventuali effetti degli oggetti attivati quando il Pokémon lo
           riceve.
        */
        public bool Damage(int damage, Field field)
        {
            ActionUser currentAction = field.GetCurrentAction();
            Pokemon source = currentAction == null ? null : currentAction.userPokemon;
            BattleAction action = currentAction == null ? null : currentAction.action;

            var damageEvent = new BattleEvent(TriggerTiming.ON_DAMAGE_RECEIVE, source, this, null, action, damage);
            field.DispatchEvent(damageEvent);
            int finalDamage = damageEvent.damage ?? 0; // il danno dopo abilità, status e oggetti

            bool wasAlive = this.health > 0;
            int newHealth = this.health - finalDamage;
            SetHealth(newHealth);
            if (this.health == 0 && wasAlive)
            {
                field.DispatchEvent(new BattleEvent(TriggerTiming.ON_POKEMON_FAINT, source, this, null, action));
                if (source != null && source != this)
                {
                    field.DispatchEvent(new BattleEvent(TriggerTiming.ON_OPPONENT_FAINT, source, this, null, action));
                }

                string prefix = trainer is PlayerTrainer ? "" : "The foe's ";
                Debug.Log($"{prefix}{name} fainted");
                return true;
            }
            return false;
        }

        /*
            Tenta di usare una mossa contro il bersaglio e restituisce se questo è stato sconfitto.
        */
        public bool Attack(Pokemon target, Move move, Field context)
        {
            int accuracyRoll = UnityEngine.Random.Range(0, 100);
            if (accuracyRoll >= move.GetAccuracy())
            {
                Debug.Log($"{name}'s {move.GetName()} missed!");
                return false;
            }
            Debug.Log($"{name} used {move.GetName()}!");

            double effectiveness = move.EvaluateTypeEffectiveness(this.types, target.GetTypes(), context);
            if (effectiveness == 0 || move.GetPower() > 0)
            {
                move.ActivationNotification(target, effectiveness);
            }
            if (effectiveness == 0) return false;   // immune

            if (move.GetPower() > 0)
            {
                bool isCritical = UnityEngine.Random.value < critRate;
                double damageMultiplier = isCritical ? 1.5 : 1.0;
                int damage = Mathf.RoundToInt((float)(move.CalculateDamage(this, target, context) * damageMultiplier));
                if (damage > 0) target.Damage(damage, context);
            }
            return true;   // la mossa ha colpito
        }

        /*
            Seleziona la mossa con la maggiore efficacia di tipo contro il bersaglio.
        */
        public Move GetHighestMoveEffectiveness(Pokemon target, Field context)
        {
            double[] effectivenesses = new double[moves.Length];
            int highestEffectivenessIndex = 0;

            for (int index = 0; index < moves.Length; ++index)
            {
                double effectiveness = moves[index].EvaluateTypeEffectiveness(types, target.GetTypes(), context);
                effectivenesses[index] = effectiveness;
                if (effectiveness > effectivenesses[highestEffectivenessIndex])
                {
                    highestEffectivenessIndex = index;
                }
            }

            return moves[highestEffectivenessIndex];
        }

        /*
            Seleziona la mossa con la potenza più alta.
        */
        public Move GetHighestPowerMove()
        {
            int highestIndex = 0;

            for (int index = 1; index < moves.Length; ++index)
            {
                if (moves[index].GetPower() > moves[highestIndex].GetPower())
                {
                    highestIndex = index;
                }
            }
            return moves[highestIndex];
        }

        /*
            Stampa le mosse disponibili con i relativi dettagli.
        */
        void PrintMoves()
        {
            Debug.Log($"Moves for {name}");
            for (int i = 0; i < moves.Length; ++i)
            {
                Move move = moves[i];
                Debug.Log($"index: {i + 1} {move.GetName()} (Type: {move.GetType().GetName()},  Power: {move.GetPower()}, Accuracy: {move.GetAccuracy()}%)");
            }
        }

    }
}
