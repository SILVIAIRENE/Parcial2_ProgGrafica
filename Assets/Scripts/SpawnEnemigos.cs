using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemigos : MonoBehaviour
{
    [Header("Enemigos")]
    // Prefab unico (compatibilidad). Puedes dejarlo vacio y usar la lista de abajo.
    public GameObject enemigoPrefab;
    // Varios tipos de enemigo.
    public GameObject[] enemigosPrefabs;

    [Header("Modo de aparicion")]
    // true  -> en cada tanda aparecen TODOS los tipos a la vez (Enemigo + EnemigoRapido).
    // false -> en cada tanda aparece un solo tipo elegido al azar.
    public bool generarTodosJuntos = true;

    [Header("Puntos de aparicion")]
    // Si lo dejas vacio, aparecen en la posicion de este objeto.
    public Transform[] puntosSpawn;

    [Header("Tiempos y cantidad")]
    // Cuantas TANDAS se generan (en modo "todos juntos" cada tanda crea un enemigo de cada tipo).
    public int totalTandas = 5;
    public float intervalo = 3f;
    public float retrasoInicial = 1f;

    private List<GameObject> prefabsDisponibles = new List<GameObject>();

    void Start()
    {
        // Reune todos los prefabs validos (el unico + la lista).
        if (enemigoPrefab != null)
            prefabsDisponibles.Add(enemigoPrefab);

        if (enemigosPrefabs != null)
        {
            foreach (GameObject p in enemigosPrefabs)
                if (p != null) prefabsDisponibles.Add(p);
        }

        // Calcula cuantos enemigos habra en total para el contador y la victoria.
        int porTanda = generarTodosJuntos ? Mathf.Max(1, prefabsDisponibles.Count) : 1;
        int totalEnemigos = totalTandas * porTanda;

        if (GameManager.Instance != null)
            GameManager.Instance.ConfigurarTotal(totalEnemigos);

        StartCoroutine(BucleSpawn());
    }

    IEnumerator BucleSpawn()
    {
        yield return new WaitForSeconds(retrasoInicial);

        for (int tanda = 0; tanda < totalTandas; tanda++)
        {
            GenerarTanda();
            yield return new WaitForSeconds(intervalo);
        }
    }

    void GenerarTanda()
    {
        if (prefabsDisponibles.Count == 0) return;

        if (generarTodosJuntos)
        {
            // Crea un enemigo de CADA tipo, cada uno en un punto de spawn.
            foreach (GameObject prefab in prefabsDisponibles)
                CrearEnemigo(prefab);
        }
        else
        {
            // Crea un solo tipo al azar.
            GameObject prefab = prefabsDisponibles[Random.Range(0, prefabsDisponibles.Count)];
            CrearEnemigo(prefab);
        }
    }

    void CrearEnemigo(GameObject prefab)
    {
        if (prefab == null) return;

        Vector3 pos = transform.position;
        Quaternion rot = Quaternion.identity;

        if (puntosSpawn != null && puntosSpawn.Length > 0)
        {
            Transform punto = puntosSpawn[Random.Range(0, puntosSpawn.Length)];
            pos = punto.position;
            rot = punto.rotation;
        }

        Instantiate(prefab, pos, rot);
    }
}
