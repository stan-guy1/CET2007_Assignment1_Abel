using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Summary of one finished duel, stored in duels.json.</summary>
    [DataContract]
    public class DuelSaveData
    {
        [DataMember]
        public DateTime Date { get; set; }

        [DataMember]
        public string PlayerName { get; set; } = "";

        [DataMember]
        public string PlayerType { get; set; } = "";

        [DataMember]
        public string EnemyName { get; set; } = "";

        [DataMember]
        public string EnemyType { get; set; } = "";

        [DataMember]
        public string Outcome { get; set; } = "";

        [DataMember]
        public int Rounds { get; set; }

        [DataMember]
        public int PlayerHealthRemaining { get; set; }

        [DataMember]
        public int EnemyHealthRemaining { get; set; }

        public static DuelSaveData FromDuel(Duel duel)
        {
            if (duel == null)
                throw new ArgumentNullException(nameof(duel));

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
