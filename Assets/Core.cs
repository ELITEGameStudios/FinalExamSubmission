using UnityEngine;
using UnityEngine.SceneManagement;

public class Core : MonoBehaviour
{
    [SerializeField] Material mat;

    [SerializeField] Color startColor, endColor;
    [SerializeField] float hitsTaken, maxHits;

    // Update is called once per frame
    void Update()
    {
        Collider[] collided = Physics.OverlapSphere(transform.position, 2);
        for (int i = collided.Length-1; i >= 0; i--)
        {
            if(collided[i].gameObject.tag == "Projectile")
            {
                HitEvent();
                Destroy(collided[i].gameObject);
            }
        }        
    }

    void HitEvent()
    {

        if(hitsTaken >= maxHits)
        {
            mat.SetFloat("_FlashRate", 1);
            mat.SetColor("_MainCol", startColor);
            SceneManager.LoadScene(0);
        }

        hitsTaken++;
        float flash = mat.GetFloat("_FlashRate");
        flash = 2 * hitsTaken;
        mat.SetFloat("_FlashRate", flash);
        mat.SetColor("_MainCol", Color.Lerp(startColor, endColor, hitsTaken/maxHits));
    }

}
