using UnityEngine;
using System.Collections;

public class Player_Under_plat_Script : MonoBehaviour {
	public Estados estado;
	public Transform Player,Pivot;
	public PlatScript Plataforma;
	public float speed;
	bool cont1;

	public enum Estados
	{
		horizontalPlatZ,
		horizontalPlatX,
		verticalPlat
	}

	void Update(){
		//Inicio horizontal plat eixo Z.
		if (estado == Estados.horizontalPlatZ) {
			if (cont1 == true) {
				if (Plataforma.cont == true) {
					Player.transform.position += new Vector3 (0f, 0f, (1f * Time.deltaTime * speed));
					Pivot.transform.position += new Vector3 (0f, 0f, (1f * Time.deltaTime * speed));
				} else {
					Player.transform.position -= new Vector3 (0f, 0f, (1f * Time.deltaTime * speed));
					Pivot.transform.position -= new Vector3 (0f, 0f, (1f * Time.deltaTime * speed));
				}
			}
		}//Fim horizontal plat eixo Z.
		//Inicio horizontal plat eixo X.
		if (estado == Estados.horizontalPlatX) {
			if (cont1 == true) {
				if (Plataforma.cont == true) {
					Player.transform.position += new Vector3 ((1f * Time.deltaTime * speed), 0f, 0f);
					Pivot.transform.position += new Vector3 ((1f * Time.deltaTime * speed), 0f, 0f);
				} else {
					Player.transform.position -= new Vector3 ((1f * Time.deltaTime * speed), 0f, 0f);
					Pivot.transform.position -= new Vector3 ((1f * Time.deltaTime * speed), 0f, 0f);
				}
			}
		}//Fim horizontal plat eixo X.
	}

	void OnCollisionEnter(Collision collision) {
		if (collision.gameObject.name == "player") {
			cont1 = true;
		}
	}

	void OnCollisionExit(Collision collision) {
		if (collision.gameObject.name == "player") {
			cont1 = false;
		}
	}
}