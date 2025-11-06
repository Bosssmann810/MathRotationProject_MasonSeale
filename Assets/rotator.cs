using UnityEngine;

public class rotator : MonoBehaviour
{
    public GameObject target;
    private Vector3 targetpos;
    private Vector3 current;
    private Vector3 uptargetpos;
    public GameObject uptarget; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        current = transform.position;
        
    }

    // Update is called once per frame
    void Update()
    {
        targetpos = target.transform.position;
        Vector3 targetdir = targetpos - current;
        Quaternion targetdirasq = Quaternion.LookRotation(targetdir);
        uptargetpos = uptarget.transform.position;
        Vector3 uptargetdir = uptargetpos - current;
        Quaternion currentasq = transform.rotation;
        Quaternion placeholder = Quaternion.Slerp(currentasq, targetdirasq, Time.deltaTime * 5f);
        transform.rotation = placeholder;
    }
}
