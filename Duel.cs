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
    
    // ---------- Observer pattern ----------

        public void Attach(Iobserver observer)
        {
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            _observers.Add(observer);
        }

        public void Detach(Iobserver observer)
        {
            _observers.Remove(observer);
        }

        private void Notify(string message)
        {
            foreach (Iobserver observer in _observers)
                observer.Update(message);
        }

        // ---------- Duel flow ----------

        public void Start()
        {
            Notify("Duel started: " + Player.Name + " (" + Player.CharacterType + ") vs " +
                   Enemy.Name + " (" + Enemy.CharacterType + ")");
        }

        /// <summary>
        /// Performs the player's action, then the enemy's counter-attack. Returns the messages to show.
        /// May throw SpecialAbilityOnCooldownException or FullHealthException; in that case nothing
        /// happens and the round does not advance, so the player can choose again.
        /// </summary>
        public List<string> PerformPlayerAction(DuelAction action)
        {
            if (IsOver)
                throw new InvalidOperationException("The duel is already over.");

            string playerMessage;
            switch (action)
            {
                case DuelAction.Attack:
                    int damage = Player.AttackTarget(Enemy);
                    playerMessage = Player.Name + " attacks " + Enemy.Name + " for " + damage + " damage.";
                    break;
                case DuelAction.Defend:
                    Player.Defend();
                    playerMessage = Player.Name + " braces for the next attack.";
                    break;
                case DuelAction.SpecialAbility:
                    playerMessage = Player.UseSpecialAbility(Enemy); // may throw - round not counted
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action));
            }

            Round++;
            List<string> messages = new List<string>();
            Notify("--- Round " + Round + " ---");
            Report(messages, playerMessage);

            if (!Enemy.IsAlive)
            {
                Finish(DuelOutcome.PlayerWon, messages);
                return messages;
            }

            int enemyDamage = Enemy.AttackTarget(Player);
            Report(messages, Enemy.Name + " attacks " + Player.Name + " for " + enemyDamage + " damage.");

            if (!Player.IsAlive)
            {
                Finish(DuelOutcome.EnemyWon, messages);
                return messages;
            }

            Player.TickCooldown();
            Enemy.TickCooldown();
            return messages;
        }

        public void Quit()
        {
            if (IsOver) return;
            Finish(DuelOutcome.PlayerQuit, new List<string>());
        }

        private void Finish(DuelOutcome outcome, List<string> messages)
        {
            Outcome = outcome;

            string text;
            switch (outcome)
            {
                case DuelOutcome.PlayerWon:
                    text = Player.Name + " defeated " + Enemy.Name + "! Victory!";
                    break;
                case DuelOutcome.EnemyWon:
                    text = Player.Name + " was defeated by " + Enemy.Name + ".";
                    break;
                default:
                    text = Player.Name + " fled the duel.";
                    break;
            }

            Report(messages, text);
        }

        private void Report(List<string> messages, string text)
        {
            messages.Add(text);
            Notify(text);
        }
    }
}
