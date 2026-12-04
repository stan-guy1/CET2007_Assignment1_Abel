# CET2007_Assignment1_Abel
# Console Duel System

A C# console game where you pick a character and fight a computer enemy, turn by turn.

## What it does
- Keeps a roster of characters (ID, name, type, health, attack, defence)
- Lists, views, searches and sorts characters
- Lets you create new characters
- During a duel you can attack, defend, use a special ability, view info or quit
- Saves characters and duel results in JSON format
- Records every duel action in a text log

## How to run
1. Open `CET2007_Assignment1_Abel.sln` in Visual Studio (.NET Framework 4.7.2)
2. Press **F5** to start
3. Type a number to pick a menu item

The first time you run it, a default roster of 6 characters is created.
Files are saved in a `Data` folder next to the program:
- `characters.json`
- `duels.json`
- `duel_log.txt`

## How a duel works
- **Attack:** damage = attack - enemy defence (minimum 1)
- **Defend:** halves the next hit you take
- **Special:** has a 3 turn cooldown
- The enemy attacks after every action you take
- The fight ends when someone reaches 0 health or you quit

## Character types
- **Troops:** Shield Bash, extra damage
- **BountyHunter:** Power Shot, double attack power
- **ForceWielder:** Force Heal, restores 30 health

## Design choices
- Abstract `Character` class:** each type has its own special ability
- Factory pattern: one class creates all the characters (menu, JSON, enemies)
- Observer pattern: the duel announces events and the logger listens
- Singleton pattern: there is only one shared logger
- No Console code in `Duel`: this makes it easy to test
- Hand-coded search and sort: binary and linear search, bubble and insertion sort
- Custom exceptions: one for cooldown and one for full health
- Input checking: the program keeps asking until the input is valid
- Damaged character file: the default roster is used instead
- Damaged duel file: a copy is saved as `duels.json.corrupt`
- Logging problems: a duel never crashes because of them
- Duels use a copy of your character, so your saved roster is never changed