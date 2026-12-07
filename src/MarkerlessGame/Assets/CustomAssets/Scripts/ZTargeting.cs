using UnityEngine;

public class ZTargeting : MonoBehaviour
{
    public GameObject tagetObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(tagetObject.transform);
    }
}
