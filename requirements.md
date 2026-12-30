## Requirements

- You need to create a game that consists of asking the player what's the result of a math question (i.e., `9 x 9 = ?`), collecting the input and adding a point in case of a correct answer.
- A game needs to have at least 5 questions.
- The divisions should result in **INTEGERS ONLY** and dividends should go from 0 to 100.
  - _Example:_ Your app shouldn't present the division `7/2` to the user, since it doesn't result in an integer.
- Users should be presented with a menu to choose an EnumOperation.
- You should record previous games in a `List` and there should be an option in the menu for the user to visualize a history of previous games.
- You don't need to record results in a database. Once the program is closed, the results will be deleted.

## Challenges

- Try to implement levels of difficulty.
- Add a timer to track how long the user takes to finish the game.
- Create a **'Random Game'** option where the players will be presented with questions from random EnumOperations.
- To follow the **DRY Principle**, try using just one method for all games. Additionally, double-check your project and try to find opportunities to achieve the same functionality with less code, avoiding repetition when possible.
