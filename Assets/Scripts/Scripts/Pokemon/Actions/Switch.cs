using UnityEngine;

namespace PokemonGame
{
    public class Switch : BattleAction
    {
        private readonly int newSwitchId;

        /*
            Crea un'azione di cambio verso il Pokémon identificato da newSwitchId.
        */
        public Switch(int newSwitchId)
        {
            this.newSwitchId = newSwitchId;
        }

        public override int GetOrderGroup() { return 2; }

        /*
            Esegue il cambio e comunica l'esito.
        */
        public override void Execute(Trainer trainer, Pokemon userPokemon, Pokemon targetPokemon, Field field)
        {
            trainer.SwitchPokemon(userPokemon.GetId(), newSwitchId);
            Pokemon newPokemon = trainer.GetCurrentPokemon();

            Debug.Log($"{trainer.GetName()} switched out {userPokemon.GetName()} and switched in {newPokemon.GetName()}");
            field.DispatchEvent(new BattleEvent(TriggerTiming.ON_SWITCH_IN, newPokemon, userPokemon, null, this));
        }
    }
}
