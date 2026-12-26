namespace PokemonGame {
    public class Stats
    {
        private readonly int health;
        private readonly int attack;
        private readonly int specialAttack;
        private readonly int defense;
        private readonly int specialDefense;
        private readonly int speed;

        public Stats(int health, int attack, int specialAttack,
                     int defense, int specialDefense, int speed)
        {
            this.health = health;
            this.attack = attack;
            this.specialAttack = specialAttack;
            this.defense = defense;
            this.specialDefense = specialDefense;
            this.speed = speed;
        }

        public int GetHealth() { return this.health; }
        public int GetAttack() { return this.attack; }
        public int GetSpecialAttack() { return this.specialAttack; }
        public int GetDefense() { return this.defense; }
        public int GetSpecialDefense() { return this.specialDefense; }
        public int GetSpeed() { return this.speed; }
    }
}

