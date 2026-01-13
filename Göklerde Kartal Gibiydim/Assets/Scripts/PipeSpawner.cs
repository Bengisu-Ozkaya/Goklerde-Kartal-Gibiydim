using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject pipePrefab; // Borularý tutacak prefab
    [SerializeField] private float pipeSpawnTime = 3f;
    [SerializeField] private float height = 0.5f;

    private void Start()
    {
        StartCoroutine(spawnPipe()); // Coroutine baþlatýlýyor
    }


    private IEnumerator spawnPipe()
    {
        while (true)
        {
            Instantiate(pipePrefab, new Vector3(13f,Random.Range(-height,height),0), Quaternion.identity); // pipler oluþturuluyor

            yield return new WaitForSeconds(pipeSpawnTime); // pipe oluþturmak için bekliyor sonra tekrar oluþturuyor
        }


        
    }

}
