using UnityEngine;
using System.Collections;

public class RotateObs : MonoBehaviour {

    public float velocidadeRotX;
    public float velocidadeRotY;
    public float velocidadeRotZ;
	
	// Update is called once per frame
	void Update () {
        transform.Rotate(velocidadeRotX * Time.deltaTime, velocidadeRotY * Time.deltaTime, velocidadeRotZ * Time.deltaTime, Space.World);
    }
}
