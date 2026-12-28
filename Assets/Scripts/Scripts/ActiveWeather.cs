namespace PokemonGame
{
    /*
        Il meteo in corso in una battaglia: quale asset è e quanti turni gli restano.
        È una classe normale, come ActiveStatus: vive solo in memoria e l'asset resta intatto.
    */
    public class ActiveWeather
    {
        private readonly Weather weather;
        private int turnsLeft;

        public ActiveWeather(Weather weather)
        {
            this.weather = weather;
            this.turnsLeft = weather.GetTurnsDuration();
        }

        public Weather GetWeather() { return this.weather; }
        public int GetTurnsLeft() { return this.turnsLeft; }

        public void Step() { this.turnsLeft--; }
        public bool IsOver() { return this.turnsLeft <= 0; }
    }
}
