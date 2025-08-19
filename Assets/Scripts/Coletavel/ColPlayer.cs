using UnityEngine;
using System.Collections;

public class ColPlayer : MonoBehaviour
{
    public SFX sfx;
    public GameObject paredeBloq;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, Time.deltaTime * 40, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            sfx.Energy();
            gameObject.SetActive(false);
            paredeBloq.SetActive(false);
        }
    }
}