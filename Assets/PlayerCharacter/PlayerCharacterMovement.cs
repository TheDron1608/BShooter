using Game.Pooling;
using Game.Worlds;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.PlayerCharacter
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerCharacterMovement : MonoBehaviour, IWorldPoolObj
    {
        public enum MovementTypes
        {
            IDLE,
            MOVE,
            RUN,
            JUMP
        }

        public float WalkSpeed = 5.5f;
        public float RunningSpeed = 9.0f;
        [Range(0f, 1f)] public float MoveSmoothing = 0.1f;
        public float JumpForce = 8.0f;
        public float CoyoteJumpTime = 0.2f;
        public int MaxJumps = 1;

        public float LookSensitivity = 0.2f;
        public float LookAngleLimit = 90.0f;

        private Camera _mainCamera;
        private CharacterController _characterController;

        [SerializeField] private InputActionReference _moveInput;
        [SerializeField] private InputActionReference _runInput;
        [SerializeField] private InputActionReference _jumpInput;

        private Vector3 _moveVelocity = Vector3.zero;
        private Vector3 _moveDirection = Vector3.zero;
        private float _lookAngle = 0f;
        private float _timeSinceGrounded = 9999f;
        private int _jumpsLeft = 0;

        public MovementTypes CurrentMovementType { get; private set;}

        private void Awake()
        {
            _mainCamera = GetComponentInChildren<Camera>();
            _characterController = GetComponent<CharacterController>();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            _jumpInput.action.started += OnJump;
        }

        private void Update()
        {
            Vector2 moveVector = _moveInput.action.ReadValue<Vector2>();
            Vector2? mouseDelta = Mouse.current?.delta.ReadValue();

            if (_characterController.isGrounded)
            {
                _timeSinceGrounded = 0f;
                _jumpsLeft = MaxJumps;
            }
            else
            {
                _timeSinceGrounded += Time.deltaTime;
            }

            HandleMovement(moveVector);
            HandleLooking(mouseDelta);
        }

        private void HandleMovement(Vector2 moveVector)
        {
            if (!_characterController.enabled) return;

            Vector3 forward = transform.TransformDirection(Vector3.forward);
            Vector3 right = transform.TransformDirection(Vector3.right);

            float oldY = _moveDirection.y;
            float targetSpeed = _runInput.action.IsPressed() ? RunningSpeed : WalkSpeed;
            Vector2 newSpeed = new Vector2(moveVector.y * targetSpeed, moveVector.x * targetSpeed);

            _moveDirection = Vector3.SmoothDamp(_moveDirection, (forward * newSpeed.x) + (right * newSpeed.y), ref _moveVelocity, MoveSmoothing);
            _moveDirection.y = oldY;

            if (_characterController.isGrounded)
            {
                _moveDirection.y = math.max(0f, _moveDirection.y);
            }
            else
            {
                _moveDirection.y += Physics.gravity.y * Time.deltaTime;
            }


            _characterController.Move(_moveDirection * Time.deltaTime);

            if (!_characterController.isGrounded)
            {
                CurrentMovementType = MovementTypes.JUMP;
            }
            else if (moveVector.sqrMagnitude < 0.05f)
            {
                CurrentMovementType = MovementTypes.IDLE;
            }
            else if (_runInput.action.IsPressed())
            {
                CurrentMovementType = MovementTypes.RUN;
            }
            else
            {
                CurrentMovementType = MovementTypes.MOVE;
            }
        }

        private void HandleLooking(Vector2? mouseDelta)
        {
            if (mouseDelta.HasValue)
            {
                _lookAngle += -mouseDelta.Value.y * LookSensitivity;
                _lookAngle = Mathf.Clamp(_lookAngle, -LookAngleLimit, LookAngleLimit);

                _mainCamera.transform.localRotation = Quaternion.Euler(_lookAngle, 0, 0);
                transform.rotation *= Quaternion.Euler(0, mouseDelta.Value.x * LookSensitivity, 0);
            }
        }

        private void OnJump(InputAction.CallbackContext c)
        {
            if (_timeSinceGrounded <= CoyoteJumpTime && _jumpsLeft > 0)
            {
                _moveDirection.y = JumpForce;
                _jumpsLeft--;
            }
        }

        public void OnPoolObjectInitialized(World world)
        {
            _characterController.enabled = true;
        }

        public void OnPoolObjectStashed()
        {
            _characterController.enabled = false;
        }

        private void OnDestroy()
        {
            _jumpInput.action.started -= OnJump;
        }
    }
}
