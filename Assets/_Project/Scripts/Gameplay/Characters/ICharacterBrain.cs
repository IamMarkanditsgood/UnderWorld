namespace UnderWorld.Gameplay.Characters
{
    /// <summary>
    /// Decides what a character does. The player and every kind of AI are separate brains.
    /// </summary>
    public interface ICharacterBrain
    {
        void Think(Character character, float deltaTime);
    }
}
