using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Vida : MonoBehaviour
{
    
    public int vidaMax = 3;
    public bool esJugador = false;
    private int vidaActual;

    private DanoFeedback feedback;
    private PrimeraPersona jugadorMov;

    void Start()
    {
        vidaActual = vidaMax;
        if (esJugador)
        {
            feedback = GetComponent<DanoFeedback>();
            jugadorMov = GetComponent<PrimeraPersona>();
        }
    }

    public void RecibirDano(int cantidad)
    {
        vidaActual -= cantidad;

        // Parpadeo rojo en pantalla cuando el jugador recibe dano.
        if (esJugador && feedback != null) feedback.Parpadear();

        // Ralentiza al jugador un momento cuando recibe dano.
        if (esJugador && jugadorMov != null) jugadorMov.RalentizarPorDano();

        if (vidaActual <= 0) Morir();
    }

    void Morir()
    {
        if (esJugador)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.JugadorMuerto(); // muestra Game Over
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); // reinicia
        }
        else
        {
            if (GameManager.Instance != null)
                GameManager.Instance.EnemigoEliminado(); // actualiza contador / victoria
            Destroy(gameObject);
        }
    }

    public int VidaActual()
    {
        return vidaActual;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
