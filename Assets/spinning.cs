using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class spinning : MonoBehaviour
{
    public GameObject target;
    private Vector3 targetpos;
    private Vector3 current;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetpos = target.transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        current = transform.position;
        Vector3 targetdir = targetpos - current;
        Quaternion targetdirasq = Quaternion.LookRotation(targetdir);
        Quaternion currentasq = transform.rotation;
        Quaternion facing = Quaternion.Slerp(currentasq, targetdirasq, Time.deltaTime * 0.1f);
        transform.rotation = facing;
        transform.Translate(Vector3.forward * Time.deltaTime);
        
    }
}
