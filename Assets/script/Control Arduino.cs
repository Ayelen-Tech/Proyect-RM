using System.IO.Ports;
using UnityEngine;
using TMPro;

public class ArduinoController : MonoBehaviour
{
    [Header("Serial Configuration")]
    public string portName = "COM3";
    public int baudRate = 9600;

    [Header("UI")]
    public TMP_Text statusText;
    public TMP_Text commandText;

    private SerialPort serialPort;
    private string lastCommand = "";

    private static readonly int READ_TIMEOUT_MS  = 50;
    private static readonly int WRITE_TIMEOUT_MS = 50;

    void Start()
    {
        try
        {
            serialPort = new SerialPort(portName, baudRate);
            serialPort.ReadTimeout  = READ_TIMEOUT_MS;
            serialPort.WriteTimeout = WRITE_TIMEOUT_MS;
            serialPort.Open();
            UpdateUI("Connected to " + portName, "---");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Serial port error: " + e.Message);
            UpdateUI("ERROR: " + e.Message, "---");
        }
    }

    void Update()
    {
        if (serialPort == null || !serialPort.IsOpen) return;

        HandleKeyboardInput();
        ReadIncomingData();
    }

    private void HandleKeyboardInput()
    {
        string command = "";

        if      (Input.GetKey(KeyCode.W)) command = "F";
        else if (Input.GetKey(KeyCode.S)) command = "B";
        else if (Input.GetKey(KeyCode.A)) command = "L";
        else if (Input.GetKey(KeyCode.D)) command = "R";

        if (command != "" && command != lastCommand)
        {
            SendCommand(command);
            lastCommand = command;
        }

        bool anyKeyReleased = Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S)
                           || Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D);
        if (anyKeyReleased)
        {
            SendCommand("S");
            lastCommand = "";
        }
    }

    private void ReadIncomingData()
    {
        try
        {
            if (serialPort.BytesToRead > 0)
            {
                string incomingLine = serialPort.ReadLine().Trim();
                UpdateUI(incomingLine, commandText != null ? commandText.text : "---");
            }
        }
        catch { }
    }

    // ── Button callbacks (UI) ─────────────────────────────────────────
    public void OnForwardButton()  { SendCommand("F"); }
    public void OnBackwardButton() { SendCommand("B"); }
    public void OnLeftButton()     { SendCommand("L"); }
    public void OnRightButton()    { SendCommand("R"); }
    public void OnStopButton()     { SendCommand("S"); }

    public void SetSpeedLevel(int level)
    {
        level = Mathf.Clamp(level, 0, 9);
        SendCommand("V" + level);
    }

    private void SendCommand(string command)
    {
        try
        {
            serialPort.Write(command);
            UpdateUI("Connected to " + portName, "Sending: " + command);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Send error: " + e.Message);
        }
    }

    private void UpdateUI(string status, string command)
    {
        if (statusText  != null) statusText.text  = status;
        if (commandText != null) commandText.text = command;
    }

    void OnApplicationQuit()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Write("S");
            serialPort.Close();
        }
    }
}
