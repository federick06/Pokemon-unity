namespace PokemonGame
{
    /*
        Allenatore controllato dal computer.
    */
    public class AITrainer : Trainer
    {
        public AITrainer(string name, Pokemon[] team) : base(name, team)
        {
        }

        /*
            Sceglie un oggetto curativo quando serve, altrimenti la mossa più efficace.
        */
        public override BattleAction ChooseAction(Pokemon activePokemon, Pokemon opponentPokemon, Field context)
        {
            if (activePokemon.GetHealth() <= activePokemon.GetBaseStats().GetHealth() / 2)
            {
                foreach (ItemStruct entry in items.Values)
                {
                    if (entry.counter > 0 && entry.item is HealingItem &&
                        entry.item.ValidateExcecuteConditions(activePokemon, context))
                    {
                        return entry.item;
                    }
                }
            }

            return activePokemon.GetHighestMoveEffectiveness(opponentPokemon, context);
        }
    }
}
