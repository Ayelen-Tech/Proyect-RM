using System.IO.Ports;
using UnityEngine;
using TMPro;

public class Control_Arduino : MonoBehaviour
{
    [Header("Configuración")]
    public string puerto = "COM3";
    public int baudRate = 9600;

    [Header("UI")]
    public TMP_Text textoEstado;   
    public TMP_Text textoComando;  

    private SerialPort sp;
    private string ultimoComando = "";

    void Start()
    {
        try
        {
            sp = new SerialPort(puerto, baudRate);
            sp.ReadTimeout  = 50;
            sp.WriteTimeout = 50;
            sp.Open();
            ActualizarUI("Conectado a " + puerto, "---");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error puerto serial: " + e.Message);
            ActualizarUI("ERROR: " + e.Message, "---");
        }
    }

    void Update()
    {
        if (sp == null || !sp.IsOpen) return;


        string comando = "";
        if      (Input.GetKey(KeyCode.W)) comando = "F";
        else if (Input.GetKey(KeyCode.S)) comando = "B";
        else if (Input.GetKey(KeyCode.A)) comando = "L";
        else if (Input.GetKey(KeyCode.D)) comando = "R";

        if (comando != "" && comando != ultimoComando)
        {
            Enviar(comando);
            ultimoComando = comando;
        }

        if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S) ||
            Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D))
        {
            Enviar("S");
            ultimoComando = "";
        }


        try
        {
            if (sp.BytesToRead > 0)
            {
                string linea = sp.ReadLine().Trim();
                ActualizarUI(linea, textoComando != null ? textoComando.text : "---");
            }
        }
        catch { }
    }


    public void BotonAdelantar()  { Enviar("F"); }
    public void BotonRetroceder() { Enviar("B"); }
    public void BotonIzquierda()  { Enviar("L"); }
    public void BotonDerecha()    { Enviar("R"); }
    public void BotonDetener()    { Enviar("S"); }

    public void SetVelocidad(int nivel)
    {
        nivel = Mathf.Clamp(nivel, 0, 9);
        Enviar("V" + nivel);
    }


    void Enviar(string cmd)
    {
        try
        {
            sp.Write(cmd);
            ActualizarUI("Conectado a " + puerto, "Enviando: " + cmd);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error al enviar: " + e.Message);
        }
    }

    void ActualizarUI(string estado, string comando)
    {
        if (textoEstado  != null) textoEstado.text  = estado;
        if (textoComando != null) textoComando.text = comando;
    }

    void OnApplicationQuit()
    {
        if (sp != null && sp.IsOpen)
        {
            sp.Write("S");
            sp.Close();
        }
    }
}