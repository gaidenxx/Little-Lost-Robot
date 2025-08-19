using UnityEngine;
using System.Collections;

public class platScript_Dan : MonoBehaviour {

	public Estados estado;
	public Transform Luz;
	public float var1,var2,Speed;
	public bool cont = false;

	public enum Estados
	{
		horizontalPlatZ,
		horizontalPlatX,
		verticalPlat
	}


	// Update is called once per frame
	void Update () {
		//Inicio horizontal plat eixo Z.
		if (estado == Estados.horizontalPlatZ) {

			if (Luz.transform.position.z <= var1 && cont == false)
				cont = true;
			if (Luz.transform.position.z >= var2 && cont == true)
				cont = false;

			if (cont == true)
				Luz.transform.position += new Vector3 (0f, 0f, (1f * Time.deltaTime * Speed));
			else
				Luz.transform.position -= new Vector3 (0f, 0f, (1f * Time.deltaTime * Speed));
		}//Fim horizontal plat eixo X.

		if (estado == Estados.horizontalPlatX) {

			if (Luz.transform.position.x <= var1 && cont == false)
				cont = true;
			if (Luz.transform.position.x >= var2 && cont == true)
				cont = false;

			if (cont == true)
				Luz.transform.position += new Vector3 ((1f * Time.deltaTime * Speed), 0f, 0f);
			else
				Luz.transform.position -= new Vector3 ((1f * Time.deltaTime * Speed), 0f, 0f);
		}//Fim horizontal plat eixo X.

		if (estado == Estados.verticalPlat) {
			if (Luz.transform.position.y <= var1 && cont == false)
				cont = true;
			if (Luz.transform.position.y >= var2 && cont == true)
				cont = false;

			if (cont == true)
				Luz.transform.position += new Vector3 (0f, (Time.deltaTime * Speed), 0f);
			else
				Luz.transform.position -= new Vector3 (0f, (Time.deltaTime * Speed), 0f);
		}//Fim //Fim Vertical plat.
	}

}
