using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private GameObject localPlayer;
    [SerializeField] private GameObject remotePlayer;

    [Header("Player Properties")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Configs")]
    private readonly int floatSizeInBytes = 4;
    private readonly int byteToBits = 8;
    private int FloatSizeInBits => floatSizeInBytes * byteToBits;   // 32 bits

    public float QuantizePrecision = 100f;  //Critical for quantization - determines accuracy and smoothness
    private Vector3 lastSentPosition;
    private bool hasSentOnce;

    [Header("Interpolation")]
    [SerializeField] private float interpolationSpeed = 12f;
    private Vector3 remoteTargetPosition;
    private bool remoteInitialized;

    [Header("Mode Selection")]
    [SerializeField] private bool useInputSync; // Option 2

    private void Start()
    {
        int number = 12345;
        int count = 0;

        while (number != 0)
        {
            number = number / 10;
            count++;
        }
        Debug.Log("Number of digits in 12345: " + count);
    }


    private void Update()
    {
        if (useInputSync)
        {
            HandleInputSyncMovement();
        }
        else
        {
            HandleLocalPlayerMovement();
            MoveRemotePlayer();
        }
    }

    //-------------------------------------------------------------------
    // Option 1 - Input Based Movement
    //-------------------------------------------------------------------

    private void HandleInputSyncMovement()
    {
        float rawX = Input.GetAxisRaw("Horizontal");
        float rawZ = Input.GetAxisRaw("Vertical");

        QuantizedInputData packet = new()
        {
            x = (sbyte)Mathf.Clamp(rawX, -1, 1),
            z = (sbyte)Mathf.Clamp(rawZ, -1, 1)
        };

        ApplyInput(packet);  // packet size - 16 bits - Typically Verified by server
    }

    private void ApplyInput(QuantizedInputData packet)
    {
        Vector3 movement = new(packet.x, 0f, packet.z);

        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        Vector3 delta = movement * moveSpeed * Time.deltaTime;

        localPlayer.transform.Translate(delta);
        remotePlayer.transform.Translate(delta);
    }

    //-------------------------------------------------------------------
    // Option 2 - Delta Position Based Movement
    //-------------------------------------------------------------------

    private void HandleLocalPlayerMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 movement = new(moveX, 0f, moveZ);

        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        localPlayer.transform.Translate(movement * moveSpeed * Time.deltaTime);

        Vector3 currentPos = localPlayer.transform.position;

        if (!hasSentOnce)
        {
            lastSentPosition = currentPos;
            hasSentOnce = true;
            return;
        }

        Debug.Log($"Sending : ({currentPos.x:F1}, {currentPos.y:F1}, {currentPos.z:F1}) | Bits : " + FloatSizeInBits * 3);

        Vector3 delta = currentPos - lastSentPosition;

        QuantizedDeltaData packet = new()
        {
            dx = QuantizeFloat(delta.x),
            dy = QuantizeFloat(delta.y),
            dz = QuantizeFloat(delta.z)
        };

        ApplyDelta(packet);     // packet size - 48 bits

        lastSentPosition = currentPos;
    }

    private void ApplyDelta(QuantizedDeltaData packet)
    {
        Vector3 delta = new(
            DequantizeFloat(packet.dx),
            DequantizeFloat(packet.dy),
            DequantizeFloat(packet.dz)
        );

        Debug.Log($"Received : ({delta.x:F2}, {delta.y:F2}, {delta.z:F2})");

        if (!remoteInitialized)
        {
            remoteTargetPosition = remotePlayer.transform.position;
            remoteInitialized = true;
        }

        remoteTargetPosition += delta;
    }

    private void MoveRemotePlayer()
    {
        if (!remoteInitialized)
            return;

        remotePlayer.transform.position = Vector3.Lerp(
            remotePlayer.transform.position,
            remoteTargetPosition,
            interpolationSpeed * Time.deltaTime
        );
    }

    private short QuantizeFloat(float value)
    {
        return (short)(value * QuantizePrecision);
    }

    private float DequantizeFloat(short value)
    {
        return value / QuantizePrecision;
    }
}

struct QuantizedInputData
{
    public sbyte x; // - 8 bits
    public sbyte z; // - 8 bits
}

struct QuantizedDeltaData
{
    public short dx; // - 16 bits
    public short dy; // - 16 bits
    public short dz; // - 16 bits
}