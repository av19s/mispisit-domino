using System.Collections.Generic;

namespace domino
{
    public class GamePull
    {
        // Список всех игр
        private readonly List<Game> _games = new List<Game>();

        // Метод для создания новой игры
        public Game create_game()
        {
            int game_id = _games.Count + 1;

            Game game = new Game(game_id);

            _games.Add(game);

            return game;
        }
    }
}