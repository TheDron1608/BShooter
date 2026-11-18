using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Game.PlayerCharacter.Visual
{
    public class WalkEffectTransform : MonoBehaviour
    {
        [Serializable]
        public struct WalkEffectParams
        {
            public float Intencity;
            public float Frequency;
        }

        [field: SerializeField] public Dictionary<PlayerCharacterMovement.MovementTypes, WalkEffectParams> CharacterMovementVisualEffectParams { get; private set; } = new();
        [field: SerializeField] public Vector3 EffectDirection { get; private set; }
        [field: SerializeField] public float ChangeMovementAnimSpeed = 5f;

        [SerializeField] private PlayerCharacterMovement _characterMovement;

        private float _effectTime = 0f;
        private WalkEffectParams _currentParams;

        private void Awake()
        {
            if (_characterMovement == null) throw new UnityException("_characterMovement component can not be null");
        }

        private void Update()
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                EffectDirection * (math.sin(_effectTime * _currentParams.Frequency * math.PI) + 1f) * 0.5f * _currentParams.Intencity,
                Time.deltaTime * ChangeMovementAnimSpeed);

            _effectTime = (_effectTime + Time.deltaTime);
            _currentParams = CharacterMovementVisualEffectParams[_characterMovement.CurrentMovementType];
        }
    }
}
