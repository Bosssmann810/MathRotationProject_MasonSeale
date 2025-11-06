using UnityEngine;

public class backadndforth : MonoBehaviour
{

    private float frequency = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        float amplitude = 50f;
        float rotation = Mathf.Sin(Time.time * frequency + 1) * amplitude;
        Debug.Log(rotation);
        transform.eulerAngles = new Vector3 (0, rotation, 0);
    }
}
