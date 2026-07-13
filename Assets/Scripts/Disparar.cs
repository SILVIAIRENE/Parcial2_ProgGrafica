using UnityEngine;
using System.Collections;

public class Disparar : MonoBehaviour
{
    public Camera camara;
    public int dano = 2;
    public float alcance = 100f;
    public float cadencia = 0.5f;
    public AudioClip sonidoDisparo;
    public GameObject muzzle;
    public float duracionDestello = 0.08f;

    [Header("Munición")]
    public int balasPorCargador = 10;
    public float tiempoRecarga = 1.5f;

    private AudioSource fuente;
    private float proximo = 0f;
    private int balasActuales;
    private bool recargando = false;
    private Coroutine destelloCoroutine;

    void Start()
    {
        fuente = GetComponent<AudioSource>();
        if (muzzle != null) muzzle.SetActive(false);
        balasActuales = balasPorCargador;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && !recargando && balasActuales < balasPorCargador)
        {
            StartCoroutine(Recargar());
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= proximo && !recargando && balasActuales > 0)
        {
            proximo = Time.time + cadencia;
            Disparo();
        }
    }

    void Disparo()
    {
        balasActuales--;

        if (sonidoDisparo != null) fuente.PlayOneShot(sonidoDisparo);
        MostrarDestello();

        Ray ray = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, alcance))
        {
            Vida v = hit.collider.GetComponentInParent<Vida>();
            if (v != null) v.RecibirDano(dano);
        }
    }

    void MostrarDestello()
    {
        if (muzzle == null) return;

        if (destelloCoroutine != null)
            StopCoroutine(destelloCoroutine);

        destelloCoroutine = StartCoroutine(Destello());
    }

    IEnumerator Destello()
    {
        muzzle.SetActive(true);
        yield return new WaitForSeconds(duracionDestello);
        muzzle.SetActive(false);
        destelloCoroutine = null;
    }

    IEnumerator Recargar()
    {
        recargando = true;
        yield return new WaitForSeconds(tiempoRecarga);
        balasActuales = balasPorCargador;
        recargando = false;
    }

    void OnGUI()
    {
        GUIStyle estilo = new GUIStyle(GUI.skin.label);
        estilo.fontSize = 24;
        estilo.normal.textColor = Color.white;

        string texto = recargando
            ? "Recargando..."
            : $"Munición: {balasActuales} / {balasPorCargador}";

        GUI.Label(new Rect(20, Screen.height - 50, 300, 40), texto, estilo);
    }
}