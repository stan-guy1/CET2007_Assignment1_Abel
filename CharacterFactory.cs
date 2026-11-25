using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    public static readonly string[] TypeNames = { "Trooper", "BountyHunter", "ForceWielder" };

    private static readonly string[][] EnemyNames =
    {
            new[] { "Iron Guard", "Black Sentinel", "Rogue Champion" },
            new[] { "Shadow Marksman", "Bandit Sniper", "Dune Stalker" },
            new[] { "Dark Adept", "Hex Mystic", "Ash Sorcerer" }
        };

    public static Character Create(string type, int id, string name, int health, int attack, int defence)
    {
        if (type == null)
            throw new ArgumentException("Character type is required.", nameof(type));

        switch (type.Trim().ToLowerInvariant())
        {
            case "trooper":
                return new Troops(id, name, health, attack, defence);
            case "bountyhunter":
                return new BountyHunter(id, name, health, attack, defence);
            case "forcewielder":
                return new ForceWielder(id, name, health, attack, defence);
            default:
                throw new ArgumentException("Unknown character type '" + type + "'.", nameof(type));
        }
    }
}
