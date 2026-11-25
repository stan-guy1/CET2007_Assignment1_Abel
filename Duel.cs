using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    public enum DuelAction
    {
        Attack,
        Defend,
        SpecialAbility
    }

    public enum DuelOutcome
    {
        InProgress,
        PlayerWon,
        EnemyWon,
        PlayerQuit
    }

    /// <summary>
    /// One turn-based fight between the player's character and a computer-controlled enemy.
    /// After every successful player action the enemy automatically makes a normal attack.
    /// Duel is the Observer pattern's "subject": observers (e.g. DuelLogObserver) are told about
    /// every event. It contains no Console code, so it can be unit tested.
    /// </summary>
    public class Duel
    {
        private readonly List<Iobserver> _observers = new List<Iobserver>();

        public Duel(Character player, Character enemy)
        {
            if (player == null) throw new ArgumentNullException(nameof(player));
            if (enemy == null) throw new ArgumentNullException(nameof(enemy));

            Player = player;
            Enemy = enemy;
            Outcome = DuelOutcome.InProgress;
        }

        public Character Player { get; }
        public Character Enemy { get; }
        public int Round { get; private set; }
        public DuelOutcome Outcome { get; private set; }
        public bool IsOver
        {
            get { return Outcome != DuelOutcome.InProgress; }
        }
    }
}