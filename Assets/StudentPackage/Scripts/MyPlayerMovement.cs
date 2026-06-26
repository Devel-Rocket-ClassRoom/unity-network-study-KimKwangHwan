using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace NetworkStudy.Student
{
    public class MyPlayerMovement : NetworkBehaviour
    {
        [Tooltip("초당 이동 속도(월드 유닛).")]
        [SerializeField]
        private float m_MoveSpeed = 5f;
        [SerializeField]
        private float m_SprintSpeed = 8f;

        [Tooltip("초당 회전 속도(도).")]
        [SerializeField]
        private float m_RotateSpeed = 120f;

        [SerializeField]
        private float m_JumpDuration = 1f;
        [SerializeField]
        private float m_JumpSpeed = 10f;
        private float currentMoveSpeed;

        private float jumpTimer;
        private bool isJumping = false;
        [SerializeField]
        private GameObject ground;

        [SerializeField]
        private Rigidbody rb;
        public override void OnNetworkSpawn()
        {
            if (IsOwner)
            {
                Debug.Log($"[MyPlayerMovement] 내 플레이어 스폰 {OwnerClientId}");
            }
        }

        private void Update()
        {
            if (!IsOwner)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null )
            {
                return;
            }
            float move = 0f;
            float turn = 0f;

            if (keyboard.wKey.isPressed)
                move += 1f;
            if (keyboard.sKey.isPressed)
                move -= 1f;
            if (keyboard.dKey.isPressed)
                turn += 1f;
            if (keyboard.aKey.isPressed)
                turn -= 1f;
            if (keyboard.leftShiftKey.isPressed)
                currentMoveSpeed = m_SprintSpeed;
            else
                currentMoveSpeed = m_MoveSpeed;


            if (keyboard.spaceKey.wasPressedThisFrame)
                isJumping = true;

            transform.Rotate(0f, turn * m_RotateSpeed * Time.deltaTime, 0f);
            transform.Translate(0f, 0f, move * currentMoveSpeed * Time.deltaTime);
            if (isJumping)
            {
                if (jumpTimer < m_JumpDuration)
                {
                    transform.Translate(0f, m_JumpSpeed * Time.deltaTime, 0f);
                    jumpTimer += Time.deltaTime;
                }
                else
                {
                    isJumping = false;
                    jumpTimer = 0f;
                }
            }

            if (ground.transform.position.y <= 0f)
            {
                var position = ground.transform.position;
                ground.transform.position = new Vector3(position.x, 0f, position.z);
                rb.useGravity = false;
                var v = rb.linearVelocity;
                rb.linearVelocity = new Vector3(v.x, 0f, v.z);
            }
            else if (ground.transform.position.y > 0f)
            {
                rb.useGravity = true;
            }
        }
    }
}
