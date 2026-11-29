using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Summary of one finished duel, stored in duels.json.</summary>
    public class DuelSaveData
    {
        public DateTime Date { get; set; }
        public string PlayerName { get; set; } = "";
        public string PlayerType { get; set; } = "";
        public string EnemyName { get; set; } = "";
        public string EnemyType { get; set; } = "";
        public string Outcome { get; set; } = "";
        public int Rounds { get; set; }
        public int PlayerHealthRemaining { get; set; }
        public int EnemyHealthRemaining { get; set; }

        public static DuelSaveData FromDuel(Duel duel)
        {
            return new DuelSaveData
            {
                Date = DateTime.Now,
                PlayerName = duel.Player.Name,
                PlayerType = duel.Player.CharacterType,
                EnemyName = duel.Enemy.Name,
                EnemyType = duel.Enemy.CharacterType,
                Outcome = duel.Outcome.ToString(),
                Rounds = duel.Round,
                PlayerHealthRemaining = duel.Player.Health,
                EnemyHealthRemaining = duel.Enemy.Health
            };
        }
    }
}
