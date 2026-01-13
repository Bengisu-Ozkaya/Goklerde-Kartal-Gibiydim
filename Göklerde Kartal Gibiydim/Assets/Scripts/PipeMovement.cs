using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    [SerializeField] private float pipeSpeed = 2f;

    private void Start()
    {
        Destroy(gameObject,10f); // 10 saniye sonra boru nesnesini yok et
    }

    private void Update()
    {
        transform.position += new Vector3( -pipeSpeed * Time.deltaTime, 0, 0);
        /*transform.position = inspector daki position yeri*/
    }
}
