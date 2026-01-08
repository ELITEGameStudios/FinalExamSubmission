using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 5;
    public Transform spawn;
    public GameObject prefab;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 input = new Vector3(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical"),
            0
        );

        transform.position += input.normalized * speed * Time.fixedDeltaTime; 
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            GameObject newObj = Instantiate(prefab, spawn);
            newObj.transform.SetParent(null);
        }
    }
}
