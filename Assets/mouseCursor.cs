using UnityEngine;
using System.Collections;

public class mouseCursor : MonoBehaviour {

	void Update (){ 
		Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;
		if(Input.GetKeyDown (KeyCode.Escape) || Input.GetKeyDown (KeyCode.Mouse0) || Cursor.lockState == CursorLockMode.None){
			Cursor.lockState = CursorLockMode.Locked;
		}

	} 

}
