using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStats : NetworkBehaviour
{
    public int m_ScorePerPress = 1;
    public int m_StartHealth = 100;
    private int m_Score = 0;
    //private readonly NetworkVariable<int> m_Score = new NetworkVariable<int>(
    //    0,
    //    NetworkVariableReadPermission.Everyone,
    //    NetworkVariableWritePermission.Owner
    //);
    private readonly NetworkVariable<int> m_Hp = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private readonly NetworkVariable<FixedString32Bytes> m_DisplayName = new NetworkVariable<FixedString32Bytes>(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    public override void OnNetworkSpawn()
    {
        //m_Score.OnValueChanged += HandleScoreChanged;
        m_Hp.OnValueChanged += HandleHealthChanged;
        m_DisplayName.OnValueChanged += HandleNameChanged;

        //ApplyScore(m_Score.Value);
        ApplyHealth(m_Hp.Value);
        ApplyName(m_DisplayName.Value);
        
        if (IsServer)
        {
            m_Hp.Value = m_StartHealth;
        }

        if (IsOwner && m_DisplayName.Value.Length == 0)
        {
            m_DisplayName.Value = new FixedString32Bytes($"Player {OwnerClientId}");
        }
        if (!IsServer)
        {
            RequestScoreRpc();
        }
    }
    public override void OnNetworkDespawn()
    {
        //m_Score.OnValueChanged -= HandleScoreChanged;
        m_Hp.OnValueChanged -= HandleHealthChanged;
        m_DisplayName.OnValueChanged -= HandleNameChanged;
    }

    private void Update()
    {
        if (!IsOwner)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.gKey.wasPressedThisFrame)
        {
            //m_Score.Value += m_ScorePerPress;
            RequestScoreRpc();
        }
        if (keyboard.hKey.wasPressedThisFrame)
        {
            m_Hp.Value -= 5;
        }
    }

    private void HandleScoreChanged(int prev, int current)
    {
        ApplyScore(current);
        Debug.Log($"[PlayerStats] {OwnerClientId} : 점수 변경 {prev} -> {current}");
    }

    private void HandleHealthChanged(int prev, int current)
    {
        ApplyHealth(current);
        Debug.Log($"[PlayerStats] {OwnerClientId} : 체력 변경 {prev} -> {current}");
    }

    private void HandleNameChanged(FixedString32Bytes prev, FixedString32Bytes current)
    {
        ApplyName(current);
        Debug.Log($"[PlayerStats] {OwnerClientId} : 이름 변경 {prev} -> {current}");
    }

    private void ApplyScore(int value)
    {

    }

    private void ApplyHealth(int value)
    {

    }

    private void ApplyName(FixedString32Bytes name)
    {

    }

    [Rpc(SendTo.Server)]
    private void RequestScoreRpc(RpcParams rpcParams = default)
    {
        m_Score += m_ScorePerPress;
        ulong senderCliendId = rpcParams.Receive.SenderClientId;

        Debug.Log($"[Server] clientId = {senderCliendId}, 스코어 증가, 현재 스코어 : {m_Score}");
        AnnounceScoreRpc(senderCliendId, m_Score);
        ScoreRpc(m_Score, RpcTarget.Single(senderCliendId, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void AnnounceScoreRpc(ulong actorClientId, int score)
    {
        bool isMine = actorClientId == NetworkManager.LocalClientId;
        Debug.Log($"[Client/Host] clientId = {actorClientId}, 스코어 증가 {score}, 본인? {isMine}");
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void ScoreRpc(int score, RpcParams rpcParams)
    {
        Debug.Log($"[Client] 서버 응답 수신: 처리 완료, 현재 스코어 : {score}");
    }
}
