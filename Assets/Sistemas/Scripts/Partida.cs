using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Partida : MonoBehaviour
{
    public Vida abeja;
    public Vida enemigo;
    public bool completarAlDerrotarEnemigo = true;

    public TMP_Text textoVida;
    public TMP_Text textoMensaje;

    private bool terminada;
    public bool MenuAbierto { get; set; }

    private void Start()
    {
        Time.timeScale = 1f;
        textoMensaje.text = "";
        var fuente = Resources.Load<TMP_FontAsset>("EntregaNoviembre/Ethnocentric SDF");
        if (fuente) textoMensaje.font = fuente;
    }

    private void Update()
    {
        textoVida.text = "VIDA: " + abeja.Actual;

        if (!terminada && !MenuAbierto)
        {
            if (abeja.Derrotado && !abeja.Muriendo)
                Finalizar("PERDISTE");
            else if (completarAlDerrotarEnemigo && enemigo != null && !abeja.Derrotado && enemigo.Derrotado && !enemigo.Muriendo)
                Finalizar("�NIVEL SUPERADO!");
        }

        Keyboard teclado = Keyboard.current;

        if (terminada && !MenuAbierto &&
            teclado != null &&
            teclado.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }
    }

    private void Finalizar(string mensaje)
    {
        terminada = true;

        textoMensaje.text =
            mensaje + "\nPresiona R para reiniciar";

        Time.timeScale = 0f;
    }
}

