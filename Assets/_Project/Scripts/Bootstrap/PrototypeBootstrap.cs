using System.Collections;
using UnderWorld.Gameplay.Characters;
using UnderWorld.Gameplay.Characters.Player;
using UnderWorld.Gameplay.Interaction;
using UnityEngine;

namespace UnderWorld.Bootstrap
{
    /// <summary>
    /// Composition root of the prototype scene: creates the characters and connects the player to the camera.
    /// </summary>
    public sealed class PrototypeBootstrap : MonoBehaviour
    {
        [SerializeField] private PlayerCamera _playerCamera;
        [SerializeField] private InteractionPrompt _interactionPrompt;
        [SerializeField] private CharacterDefinition _playerDefinition;
        [SerializeField] private Transform _playerSpawn;
        [SerializeField] private CharacterDefinition _dummyDefinition;
        [SerializeField] private Transform[] _dummySpawns;
        [SerializeField, Min(0f), Tooltip("Seconds.")] private float _dummyRespawnDelay = 3f;

        private readonly CharacterFactory _factory = new CharacterFactory();

        private void Start()
        {
            Character player = Spawn(_playerDefinition, _playerSpawn);
            player.GetComponent<PlayerBrain>().Initialize(_playerCamera);
            _playerCamera.Follow(player.transform);
            _interactionPrompt.Initialize(player.GetComponent<InteractionFocus>());

            foreach (Transform spawn in _dummySpawns) SpawnDummy(spawn);
        }

        private void SpawnDummy(Transform spawn)
        {
            Character dummy = Spawn(_dummyDefinition, spawn);
            dummy.Died += _ => StartCoroutine(RespawnDummy(dummy, spawn));
        }

        private IEnumerator RespawnDummy(Character dead, Transform spawn)
        {
            yield return new WaitForSeconds(_dummyRespawnDelay);
            Destroy(dead.gameObject);
            SpawnDummy(spawn);
        }

        private Character Spawn(CharacterDefinition definition, Transform spawn) =>
            _factory.Create(definition, spawn.position, spawn.rotation);
    }
}
