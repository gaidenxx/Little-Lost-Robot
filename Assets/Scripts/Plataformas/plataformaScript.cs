using UnityEngine;
using System.Collections;

public class plataformaScript : MonoBehaviour {
	public Transform Plat;
	public float speed;
	public bool cond = true;

	void Update(){
		if (cond == true)
			Plat.transform.position += new Vector3 (0f,0f, (1f * Time.deltaTime * speed));
		else
			Plat.transform.position -= new Vector3 (0f,0f,(1f * Time.deltaTime * speed));
	}
	void OnTriggerEnter(Collider other) {
 
            cond = !cond;
	}
}
