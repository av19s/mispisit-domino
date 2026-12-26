namespace domino
{
    // Возможные состояния игрока
    public enum PlayerStatus
    {
        InGame,  // В игре
        Playing, // Осуществляет ход
        Skipped, // Пропустил ход
        Waiting  // Ожидает хода
    }
}