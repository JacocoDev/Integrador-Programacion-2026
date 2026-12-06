
using System;
using System.IO.Ports;
using UnityEngine;
using UnityEngine.InputSystem;

public class ArduinoInputManager : MonoBehaviour
{
    [Header("Serial Connection")]
    [SerializeField] private string portName = "COM";
    [SerializeField] private int baudRate = 115200;

    [Header("Connection")]
    [SerializeField] private float reconnectInterval = 2f;

    private SerialPort serialPort;

    private ArduinoInputDevice arduinoDevice;

    private string receivedData = "";

    private float reconnectTimer;

    private bool isConnected;
    private bool hasLoggedConnectionError;

    private static bool layoutRegistered;

    public bool IsConnected
    {
        get
        {
            return isConnected;
        }
    }

    private void Awake()
    {
        RegisterDevice();
    }

    private void Update()
    {
        if (serialPort == null || !serialPort.IsOpen)
        {
            reconnectTimer -= Time.unscaledDeltaTime;

            if (reconnectTimer <= 0f)
            {
                TryConnect();
            }

            return;
        }

        ReadSerialData();
    }

    private void RegisterDevice()
    {
        if (!layoutRegistered)
        {
            InputSystem.RegisterLayout<ArduinoInputDevice>();
            layoutRegistered = true;
        }

        arduinoDevice = InputSystem.AddDevice<ArduinoInputDevice>();

        Debug.Log("Arduino: dispositivo registrado en New Input System.");
    }

    private void TryConnect()
    {
        reconnectTimer = reconnectInterval;

        try
        {
            serialPort = new SerialPort(portName, baudRate);

            serialPort.ReadTimeout = 1;
            serialPort.DtrEnable = true;

            serialPort.Open();
            serialPort.DiscardInBuffer();

            receivedData = "";

            isConnected = true;
            hasLoggedConnectionError = false;

            Debug.Log("Arduino conectado en " + portName);
        }
        catch (Exception exception)
        {
            if (!hasLoggedConnectionError)
            {
                Debug.LogWarning(
                    "Arduino: no se pudo conectar al puerto " +
                    portName + ". " + exception.Message
                );

                hasLoggedConnectionError = true;
            }

            CloseSerialPort();
        }
    }

    private void ReadSerialData()
    {
        try
        {
            string newData = serialPort.ReadExisting();

            if (newData.Length == 0)
            {
                return;
            }

            receivedData += newData;

            ProcessReceivedData();
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                "Arduino: se perdió la comunicación. " +
                exception.Message
            );

            isConnected = false;

            CloseSerialPort();

            UpdateDeviceState(0);
        }
    }

    private void ProcessReceivedData()
    {
        int newlineIndex = receivedData.IndexOf('\n');

        while (newlineIndex >= 0)
        {
            string line = receivedData.Substring(0, newlineIndex);

            receivedData = receivedData.Substring(newlineIndex + 1);

            ProcessLine(line);

            newlineIndex = receivedData.IndexOf('\n');
        }
    }

    private void ProcessLine(string line)
    {
        line = line.Trim();

        string[] values = line.Split(',');

        if (values.Length != 5)
        {
            return;
        }

        byte buttonBits = 0;

        for (int i = 0; i < 5; i++)
        {
            int buttonValue;

            if (!int.TryParse(values[i], out buttonValue))
            {
                return;
            }

            if (buttonValue == 1)
            {
                buttonBits |= (byte)(1 << i);
            }
            else if (buttonValue != 0)
            {
                return;
            }
        }

        UpdateDeviceState(buttonBits);
    }

    private void UpdateDeviceState(byte buttonBits)
    {
        ArduinoInputState state = new ArduinoInputState();

        state.buttons = buttonBits;

        InputSystem.QueueStateEvent(arduinoDevice, state);
    }

    private void CloseSerialPort()
    {
        if (serialPort != null)
        {
            try
            {
                if (serialPort.IsOpen)
                {
                    serialPort.Close();
                }

                serialPort.Dispose();
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    "Arduino: error al cerrar el puerto. " +
                    exception.Message
                );
            }

            serialPort = null;
        }
    }

    private void OnDisable()
    {
        isConnected = false;

        CloseSerialPort();

        if (arduinoDevice != null)
        {
            InputSystem.RemoveDevice(arduinoDevice);
            arduinoDevice = null;
        }
    }
}
