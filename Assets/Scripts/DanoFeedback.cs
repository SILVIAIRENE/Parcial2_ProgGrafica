using UnityEngine;

public class DanoFeedback : MonoBehaviour
{
    [Header("Parpadeo de dano")]
    public Color colorDano = new Color(1f, 0f, 0f, 0.5f);
    public float duracion = 0.4f;

    private float tiempoRestante = 0f;
    private static Texture2D texturaBlanca;

    // Llamalo cuando el jugador reciba dano.
    public void Parpadear()
    {
        tiempoRestante = duracion;
    }

    void Update()
    {
        if (tiempoRestante > 0f)
            tiempoRestante -= Time.deltaTime;
    }

    void OnGUI()
    {
        if (tiempoRestante <= 0f || duracion <= 0f) return;

        if (texturaBlanca == null)
        {
            texturaBlanca = new Texture2D(1, 1);
            texturaBlanca.SetPixel(0, 0, Color.white);
            texturaBlanca.Apply();
        }

        // El rojo empieza fuerte y se desvanece.
        float alpha = (tiempoRestante / duracion) * colorDano.a;

        Color prev = GUI.color;
        GUI.color = new Color(colorDano.r, colorDano.g, colorDano.b, alpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), texturaBlanca);
        GUI.color = prev;
    }
}
