using UnderWorld.Gameplay.Characters;
using UnderWorld.Gameplay.Characters.Player;
using UnityEngine;

namespace UnderWorld.Bootstrap
{
    /// <summary>
    /// Composition root of the prototype scene: creates the characters and connects the player to the camera.
    /// </summary>
    public sealed class PrototypeBootstrap : MonoBehaviour
    {
        [SerializeField] private PlayerCamera _playerCamera;
        [SerializeField] private CharacterDefinition _playerDefinition;
        [SerializeField] private Transform _playerSpawn;
        [SerializeField] private CharacterDefinition _dummyDefinition;
        [SerializeField] private Transform[] _dummySpawns;

        private readonly CharacterFactory _factory = new CharacterFactory();

        private void Start()
        {
            Character player = Spawn(_playerDefinition, _playerSpawn);
            player.GetComponent<PlayerBrain>().Initialize(_playerCamera);
            _playerCamera.Follow(player.transform);

            foreach (Transform spawn in _dummySpawns) Spawn(_dummyDefinition, spawn);
        }

        private Character Spawn(CharacterDefinition definition, Transform spawn) =>
            _factory.Create(definition, spawn.position, spawn.rotation);
    }
}
