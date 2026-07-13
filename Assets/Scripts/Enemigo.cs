using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Vida))]
[RequireComponent(typeof(NavMeshAgent))]
public class Enemigo : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 3.5f;

    [Header("Ataque")]
    public int dano = 1;
    public float distanciaAtaque = 1.8f;
    public float cadenciaAtaque = 1f;

    private Transform jugador;
    private Vida jugadorVida;
    private NavMeshAgent agente;
    private float proximoAtaque = 0f;

    void Start()
    {
        // Busca al jugador (el objeto que tiene el script PrimeraPersona).
        PrimeraPersona pj = FindAnyObjectByType<PrimeraPersona>();
        if (pj != null)
        {
            jugador = pj.transform;
            jugadorVida = pj.GetComponent<Vida>();
        }

        agente = GetComponent<NavMeshAgent>();
        agente.speed = velocidad;
        // Para que se detenga a la distancia de ataque.
        agente.stoppingDistance = distanciaAtaque;
    }

    void Update()
    {
        if (jugador == null || agente == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia > distanciaAtaque)
        {
            // Perseguir rodeando paredes y obstaculos.
            if (agente.isOnNavMesh)
                agente.SetDestination(jugador.position);
        }
        else
        {
            // Detenerse y atacar con cadencia.
            if (agente.isOnNavMesh)
                agente.SetDestination(transform.position);

            MirarAlJugador();

            if (Time.time >= proximoAtaque && jugadorVida != null)
            {
                proximoAtaque = Time.time + cadenciaAtaque;
                jugadorVida.RecibirDano(dano);
            }
        }
    }

    void MirarAlJugador()
    {
        Vector3 dir = jugador.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
    }
}
