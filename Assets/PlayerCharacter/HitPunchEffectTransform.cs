using UnityEngine;

namespace Game.PlayerCharacter.Visual
{
    public class HitPunchEffectTransform : MonoBehaviour
    {
        [field: SerializeField] public float RecoverSpeed = 5f;

        private Quaternion _defaultLocalRotation;

        private void Awake()
        {
            _defaultLocalRotation = transform.localRotation;
        }

        private void Update()
        {
            transform.localRotation = Quaternion.Lerp(transform.localRotation, _defaultLocalRotation, Time.deltaTime * RecoverSpeed);
        }

        public void HitPunch(Vector3 force)
        {
            transform.localRotation *= Quaternion.Euler(force);
        }
    }
}
