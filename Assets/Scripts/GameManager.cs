using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Objetivo")]
    public int totalEnemigos = 0;

    private int eliminados = 0;
    private enum Estado { Jugando, Victoria, GameOver }
    private Estado estado = Estado.Jugando;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Lo llama el spawner al iniciar para saber cuantos enemigos hay en total.
    public void ConfigurarTotal(int total)
    {
        totalEnemigos = total;
        eliminados = 0;
        estado = Estado.Jugando;
    }

    // Si generas enemigos por otro medio, suma al total con esto.
    public void SumarAlTotal(int cantidad)
    {
        totalEnemigos += cantidad;
    }

    public void EnemigoEliminado()
    {
        if (estado != Estado.Jugando) return;

        eliminados++;
        if (totalEnemigos > 0 && eliminados >= totalEnemigos)
            Victoria();
    }

    public void JugadorMuerto()
    {
        if (estado != Estado.Jugando) return;

        estado = Estado.GameOver;
        PausarYMostrarCursor();
    }

    void Victoria()
    {
        estado = Estado.Victoria;
        PausarYMostrarCursor();
    }

    void PausarYMostrarCursor()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    int EnemigosRestantes()
    {
        return Mathf.Max(0, totalEnemigos - eliminados);
    }

    void OnGUI()
    {
        if (estado == Estado.Jugando)
        {
            GUIStyle contador = new GUIStyle(GUI.skin.label);
            contador.fontSize = 24;
            contador.normal.textColor = Color.white;
            GUI.Label(new Rect(20, 20, 400, 40),
                $"Enemigos restantes: {EnemigosRestantes()}", contador);
            return;
        }

        // Fondo semitransparente sobre toda la pantalla.
        Color prev = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.75f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = prev;

        GUIStyle titulo = new GUIStyle(GUI.skin.label);
        titulo.fontSize = 60;
        titulo.alignment = TextAnchor.MiddleCenter;
        titulo.fontStyle = FontStyle.Bold;

        GUIStyle boton = new GUIStyle(GUI.skin.button);
        boton.fontSize = 28;

        float anchoBoton = 260f;
        float altoBoton = 70f;
        float cx = Screen.width / 2f;
        float cy = Screen.height / 2f;

        if (estado == Estado.Victoria)
        {
            titulo.normal.textColor = new Color(0.4f, 1f, 0.5f);
            GUI.Label(new Rect(0, cy - 150, Screen.width, 100), "¡VICTORIA!", titulo);
        }
        else
        {
            titulo.normal.textColor = new Color(1f, 0.35f, 0.35f);
            GUI.Label(new Rect(0, cy - 150, Screen.width, 100), "GAME OVER", titulo);
        }

        if (GUI.Button(new Rect(cx - anchoBoton / 2f, cy, anchoBoton, altoBoton), "Reintentar", boton))
        {
            Reintentar();
        }
    }
}
