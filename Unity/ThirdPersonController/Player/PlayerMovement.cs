using ArTiX.Utils;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        #region Variables

        [SerializeField] private PlayerDataSO datas;
        [SerializeField] private CapsuleCollider capsule;

        private const float SKIN_WIDTH = .015f;

        // REFERENCES
        private Rigidbody body;

        private StateMachine stateMachine;
        private IdleState idleState;
        private WalkState walkState;
        private JumpState jumpState;
        private RollState rollState;

        public Vector3 Velocity { get; private set; }
        public Vector3 Acceleration { get; set; }
        private Vector3 gravity;
        public float Gravity
        {
            get => gravity.y;
            set => gravity.y = value;
        }
        public Vector3 Position => body.position;

        private bool wantsToJump;
        private Coroutine jumpBufferCoroutine;
        public bool IsJumping { get; set; }

        #endregion

        private void Awake()
        {
            body = GetComponent<Rigidbody>();

            stateMachine = new StateMachine();
            idleState = new IdleState(datas, this);
            walkState = new WalkState(datas, this);
            jumpState = new JumpState(datas, this);
            rollState = new RollState(datas, this);

            stateMachine.SwitchState(idleState);

            datas.JumpInput.performed += OnJump;
        }

        private void Update()
        {
            const float MIN_MOVE_VELOCITY = 0.5f;

            if (IsOnGround())
            {
                if (Velocity.sqrMagnitude <= MIN_MOVE_VELOCITY && !datas.MoveInput.IsPressed())
                {
                    stateMachine.SwitchState(idleState);
                }
                else
                {
                    stateMachine.SwitchState(walkState);
                }
            }
        }

        private void FixedUpdate()
        {
            if (wantsToJump && IsOnGround())
            {
                wantsToJump = false;
                if (jumpBufferCoroutine != null)
                    StopCoroutine(jumpBufferCoroutine);

                stateMachine.SwitchState(jumpState);
            }

            stateMachine.Update();

            Velocity += Acceleration * Time.fixedDeltaTime;

            ClampVelocity();

            Velocity = CollideAndSlide(body.position, Velocity, false, Velocity);

            Vector3 displacment;
            if (!IsOnGround())
            {
                Vector3 trueGravity = gravity * Time.fixedDeltaTime;
                Velocity += CollideAndSlide(body.position + Velocity, trueGravity, true, trueGravity);

                displacment = Time.fixedDeltaTime * Velocity +
                    0.5f * Time.fixedDeltaTime * Time.fixedDeltaTime * gravity;
            }
            else
            {
                displacment = Velocity * Time.fixedDeltaTime;
            }

            body.MovePosition(body.position + displacment);
        }

        private void ClampVelocity()
        {
            if (IsOnGround() && !IsJumping)
            {
                Velocity = Vector3.ClampMagnitude(Velocity, datas.MaxWalkSpeed);
            }
            else
            {
                Vector3 horizontalVelocity = Velocity;
                horizontalVelocity.y = 0;
                horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, datas.MaxAirHorizontalSpeed);
                Velocity = horizontalVelocity + Vector3.up * Mathf.Max(Velocity.y, -datas.MaxFallSpeed);
            }
        }

        private void OnJump(InputAction.CallbackContext ctxt)
        {
            wantsToJump = true;
            if (!IsOnGround())
            {
                if (jumpBufferCoroutine != null)
                    StopCoroutine(jumpBufferCoroutine);

                jumpBufferCoroutine = StartCoroutine(JumpBuffer());
            }
        }

        private IEnumerator JumpBuffer()
        {
            yield return new WaitForSeconds(datas.JumpBufferDuration);

            wantsToJump = false;
            jumpBufferCoroutine = null;
        }

        public void KillMovement()
        {
            Acceleration = Velocity = gravity = Vector3.zero;
        }

        public void SetYVelocity(float yVelocity)
        {
            Velocity = new Vector3(Velocity.x, yVelocity, Velocity.z);
        }

        // https://www.youtube.com/watch?v=YR6Q7dUz2uk&t=557s
        private Vector3 CollideAndSlide(Vector3 position, Vector3 velocity, bool gravityPass, Vector3 initialVelocity, int depth = 0)
        {
            const int DEPTH_LIMIT = 5;
            if (depth > DEPTH_LIMIT) return Vector3.zero;

            float radius = capsule.radius - SKIN_WIDTH;
            Vector3 point1 = position + Vector3.up * radius;
            Vector3 point2 = position + GetCapsuleTop() + Vector3.down * radius;

            if (Physics.CapsuleCast(
                point1,
                point2,
                radius: radius,
                direction: velocity.normalized,
                hitInfo: out RaycastHit hit,
                maxDistance: velocity.magnitude * Time.fixedDeltaTime + SKIN_WIDTH,
                layerMask: datas.EnvironmentLayer)
            )
            {
                Vector3 selfToSurface = velocity.normalized * (hit.distance - SKIN_WIDTH);
                if (selfToSurface.magnitude <= SKIN_WIDTH)
                    selfToSurface = Vector3.zero;

                Vector3 leftoverVelocity = velocity - selfToSurface;
                if (Vector3.Angle(Vector3.up, hit.normal) <= datas.MaxSlopeAngle)
                {
                    if (gravityPass)
                        return selfToSurface;

                    leftoverVelocity = ProjectAndScale(leftoverVelocity, hit.normal);
                }
                else
                {
                    float scale = 1 - Vector3.Dot(
                        lhs: new Vector3(hit.normal.x, 0, hit.normal.z).normalized,
                        rhs: -new Vector3(initialVelocity.x, 0, initialVelocity.z).normalized
                    );

                    if (IsOnGround() && !gravityPass)
                    {
                        leftoverVelocity = ProjectAndScale(
                            new Vector3(leftoverVelocity.x, 0, leftoverVelocity.z),
                            new Vector3(hit.normal.x, 0, hit.normal.z)
                        ).normalized;

                        leftoverVelocity *= scale;
                    }

                    leftoverVelocity = ProjectAndScale(leftoverVelocity, hit.normal) * scale;
                }

                return selfToSurface + CollideAndSlide(
                    position: position + selfToSurface,
                    velocity: leftoverVelocity,
                    gravityPass,
                    initialVelocity,
                    depth + 1
                );
            }

            return velocity;
        }

        private Vector3 ProjectAndScale(Vector3 vector, Vector3 normal)
        {
            return Vector3.ProjectOnPlane(vector, normal).normalized * vector.magnitude;
        }

        private bool IsOnGround()
        {
            return Physics.SphereCast(
                origin: body.position + (SKIN_WIDTH + capsule.radius) * Vector3.up,
                radius: capsule.radius,
                direction: Vector3.down,
                out RaycastHit hit,
                maxDistance: 2 * SKIN_WIDTH,
                layerMask: datas.EnvironmentLayer);
        }

        private Vector3 GetCapsuleTop()
        {
            return Vector3.up * (capsule.height * capsule.transform.localScale.y);
        }

        private void OnDestroy()
        {
            datas.JumpInput.performed -= OnJump;
        }
    }
}
