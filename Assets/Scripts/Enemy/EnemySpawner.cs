
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefabs de enemigos")]
    [SerializeField] private GameObject[] prefabsEnemigos;

    [Header("Probabilidad de aparición")]
    [SerializeField] private int[] probabilidades = { 30, 25, 45 };

    [Header("Puntos de spawn")]
    [SerializeField] private Transform[] puntosSpawn;

    [Header("Reaparición")]
    [SerializeField] private float tiempoReaparicion = 30f;

    private void Start()
    {
        GenerarEnemigosIniciales();
    }

    private void GenerarEnemigosIniciales()
    {
        if (prefabsEnemigos == null ||
            prefabsEnemigos.Length == 0 ||
            puntosSpawn == null ||
            puntosSpawn.Length == 0)
        {
            Debug.LogWarning("EnemySpawner: faltan prefabs o puntos de spawn.");
            return;
        }

        foreach (Transform punto in puntosSpawn)
        {
            if (punto != null)
                GenerarEnemigo(punto);
        }
    }

    private void GenerarEnemigo(Transform punto)
    {
        GameObject prefab = ElegirEnemigoAleatorio();

        if (prefab == null)
        {
            Debug.LogWarning("EnemySpawner: no se pudo elegir un enemigo.");
            return;
        }

        GameObject nuevoEnemigo = Instantiate(
            prefab,
            punto.position,
            Quaternion.identity
        );

        EnemyHealth saludEnemigo = nuevoEnemigo.GetComponent<EnemyHealth>();

        if (saludEnemigo == null)
        {
            Debug.LogError(
                "El prefab " + prefab.name +
                " no tiene EnemyHealth en su objeto principal."
            );

            Destroy(nuevoEnemigo);
            return;
        }

        // Cuando muera este enemigo, su punto iniciará la espera.
        saludEnemigo.AlMorir += () => IniciarReaparicion(punto);

        Debug.Log("Enemigo generado en " + punto.name);
    }

    private void IniciarReaparicion(Transform punto)
    {
        StartCoroutine(EsperarYRegenerar(punto));
    }

    private IEnumerator EsperarYRegenerar(Transform punto)
    {
        Debug.Log(
            "El punto " + punto.name +
            " volverá a generar un enemigo en " +
            tiempoReaparicion + " segundos."
        );

        yield return new WaitForSeconds(tiempoReaparicion);

        if (punto != null)
        {
            GenerarEnemigo(punto);
        }
    }

    private GameObject ElegirEnemigoAleatorio()
    {
        int pesoTotal = 0;

        for (int i = 0; i < prefabsEnemigos.Length; i++)
        {
            if (prefabsEnemigos[i] != null &&
                i < probabilidades.Length &&
                probabilidades[i] > 0)
            {
                pesoTotal += probabilidades[i];
            }
        }

        if (pesoTotal <= 0)
            return null;

        int numeroAleatorio = Random.Range(0, pesoTotal);

        for (int i = 0; i < prefabsEnemigos.Length; i++)
        {
            if (prefabsEnemigos[i] == null ||
                i >= probabilidades.Length ||
                probabilidades[i] <= 0)
                continue;

            numeroAleatorio -= probabilidades[i];

            if (numeroAleatorio < 0)
                return prefabsEnemigos[i];
        }

        return null;
    }
}
