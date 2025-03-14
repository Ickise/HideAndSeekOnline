using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public abstract class PlayerNetwork : NetworkBehaviour, IAbility
{
    public float moveSpeed = 3f;
    public string className;
    public int maxHealth;
    public int currentHealth;
    [SerializeField] Transform spawnObjectPrefab;
    [SerializeField] private InputReader inputReader;

    Vector3 direction;

    // NetworkVariable<int> randomNumber = new(1, NetworkVariableReadPermission.Everyone,NetworkVariableWritePermission.Owner);

    NetworkVariable<PlayerData> playerData = new(
        new PlayerData
        {
            life = 100,
            stunt = false,
            message = "Praise the sun!"
        }
        , NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner 
    );

    private void OnEnable()
    {
        inputReader.Move += Move;
        inputReader.Ability += UseAbility;
    }

    private void OnDisable()
    {
        inputReader.Move -= Move;
        inputReader.Ability -= UseAbility;
    }

    protected virtual void Move(Vector3 movement)
    {
        direction = movement;
    }

    protected abstract void UseAbility();

    protected virtual void ChangeSkin()
    {
        Debug.Log("ChangeSkin");
    }
    
    public override void OnNetworkSpawn()
    {
        playerData.OnValueChanged += (PlayerData previousValue, PlayerData newValue) =>
        {
            Debug.Log(OwnerClientId + " Life : " + playerData.Value.life + " Stunt : " + playerData.Value.stunt
                      + " message : " + playerData.Value.message);
        };
    }

    void Update()
    {
        if (!IsOwner)
        {
            return;
        }

        if (direction == Vector3.zero)
        {
            return;
        }

        transform.position += direction * moveSpeed * Time.deltaTime;

        // playerData.Value = new PlayerData()
        // {
        // 	life  = Random.Range(0, 100),
        // 	stunt = playerData.Value.stunt,
        // 	message = "Praise the sun!!!!!!!!"
        // };


        // TestRpc(new RpcParams());

        // OpenDoorRpc();
        //PushLeverRpc("Praise the sun!");

        // TestSpecifiedInParamsRpc(RpcTarget.Single(1, RpcTargetUse.Temp));

        //     Transform spawnedObjectTransform =
        //       Instantiate(spawnObjectPrefab, Random.insideUnitSphere * 5, quaternion.identity);
        //      spawnedObjectTransform.GetComponent<NetworkObject>().Spawn(true);
    }

    // Toujours mettre ServerRpc ou ClientRpc et mettre un attribut [Rpc()]

    [Rpc(SendTo.Server)]
    void TestRpc(RpcParams rpcParams)
    {
        Debug.Log("TestRPC " + OwnerClientId + "   rpcParams: " + rpcParams.Receive.SenderClientId);
    }


    [Rpc(SendTo.Server)]
    void PushLeverRpc(string message)
    {
        Debug.Log("PushLever " + OwnerClientId + "  " + message);
        OpenDoorRpc();
    }

    [Rpc(SendTo.Everyone)]
    void OpenDoorRpc()
    {
        Debug.Log("OpenDoor " + OwnerClientId);
    }


    [Rpc(SendTo.SpecifiedInParams)]
    void TestSpecifiedInParamsRpc(RpcParams rpcParams)
    {
        Debug.Log("TestSpecifiedInParamsRpc");
    }

    public void SpecialAbility()
    {
        
    }
}

public struct PlayerData : INetworkSerializable
{
    public int life;
    public bool stunt;
    public FixedString128Bytes message;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref life);
        serializer.SerializeValue(ref stunt);
        serializer.SerializeValue(ref message);
    }
}