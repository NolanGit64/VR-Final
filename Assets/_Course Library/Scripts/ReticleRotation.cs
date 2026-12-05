using UnityEngine;

public class ReticleRotation : MonoBehaviour
{

    public GameObject go;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        go.transform.Rotate(0f, 1f, 0f);
    }
}
