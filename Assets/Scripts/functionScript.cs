using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class functionScript : MonoBehaviour {

    public int atualScene, instructScene, creditScene;


	void Start(){
		//Cursor.visible = false;
		Cursor.lockState = CursorLockMode.None;
	}

    void Update() {
       
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (atualScene == 2)
            {
                SceneManager.LoadScene(3);
            }
            else if (atualScene == 3)
            {
                SceneManager.LoadScene(4);
            }
            else if (atualScene == 4)
            {
                SceneManager.LoadScene(2);
            }
        }
}

	public void start_Menu () {
		SceneManager.LoadScene (0);
	}

	public void instruction () {
        SceneManager.UnloadScene(0);
        SceneManager.LoadScene (instructScene);  
	}

	public void restart () {
		SceneManager.LoadScene (atualScene);
	}

	public void Credits(){
		SceneManager.LoadScene (creditScene);
	}

	public void exit ()
	{
		Application.Quit();
	}
}
