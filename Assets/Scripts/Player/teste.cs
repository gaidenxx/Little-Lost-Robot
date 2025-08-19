using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class teste : MonoBehaviour {

    //AUDIO **********************************************
    public SFX sfx;
    //**********************************************
    /* ---------PUBLICAS------------ */
    // INTERFACE SCRIPT ASSOSSIATION.
    public functionScript _functionScript;
    public Canvas Interface;
	public Slider Fuel;
	public Text int_timer,txt_energy,txt_death,txt_noTime;
	public float int_timer_min, int_timer_sec;
	//------------------------------
	public float horizontalSpeed = 2.0F;
	public float verticalSpeed = 2.0F;
	public float puloSpeed = 25.0F;
	public float speed = 0.75F;
	public bool pular1 = false, pular2 = false, Dash=false;
	public Transform Person, Pivot,Robot;//pegar posiçao do objeto, usado na animaçao tambem
	float moveZ, angX, timer;
    public int puloCont = 0;

	public GameObject Menu_Morte,Robo_Corpo,Robo_Ref,polimento;
	/* --------PRIVATES-------------*/
	
	//ACELERAÇAO = A= Vel/Tempo	
	private Rigidbody rb;
	//constrain trigger


    void Start() {
      /*  //Criação do tempo das fases
        if (_functionScript.atualScene == 2) // Fase 1
        {  
		    int_timer_min = 2f; int_timer_sec = 00f; // TEMPO DE JOGO
        }
        if (_functionScript.atualScene == 3) // Fase 2
        {
            int_timer_min = 3f; int_timer_sec = 00f;
        }
	  */
        //*******************************************************
        txt_energy.enabled = false;
		txt_death.enabled = false;
		txt_noTime.enabled = false;

		txt_energy.gameObject.SetActive(false);
		txt_death.gameObject.SetActive(false);
		txt_noTime.gameObject.SetActive(false);

		//*******************************************************

		Menu_Morte.SetActive (false);
		rb = GetComponent<Rigidbody>();
		Person = GetComponent<Transform> ();
		Robot.transform.eulerAngles = new Vector3(0f,90f,359f);

	}
	
	// Update is called once per frame
	void Update () {
		//TEMPO DE JOGO-------------------------------------------------------------------------------------
		if (int_timer_sec <= 00f && int_timer_min >= 0f) {
			int_timer_min -= 1f; int_timer_sec = 59f;
		}
		if(int_timer_sec < 10f && int_timer_min >=0f)
			int_timer.text = "0" + (int)int_timer_min + ":" + "0" + (int)int_timer_sec;
		else if(int_timer_sec >= 10f && int_timer_min >=0f)
			int_timer.text = "0" + (int)int_timer_min + ":" + (int)int_timer_sec;

		int_timer_sec -= Time.deltaTime;// DIMINUIÇAO DO TEMPO.

			// TEMPO ESGOTADO-------------------------------------------------------------

			if (int_timer_min <= 0f && int_timer_sec <= 0f) {
				txt_noTime.enabled = true;
				txt_noTime.gameObject.SetActive(true);
				Menu_Morte.SetActive (true);
				Robo_Corpo.SetActive (false);
				Robo_Ref.SetActive (false);
				Interface.enabled = false;
			}//FIM TEMPO ESGOTADO-------------------------------------------------------------

		//SEM ENERGIA------------------------------------------------------------------------
		if (Fuel.value <= 0f) {
			txt_energy.enabled = true;
			txt_energy.gameObject.SetActive(true);
			Menu_Morte.SetActive (true);
			Robo_Corpo.SetActive (false);
			Robo_Ref.SetActive (false);
			Interface.enabled = false;
		}
		//FIM SEM ENERGIA--------------------------------------------------------------------

		//FIM TEMPO DE JOGO---------------------------------------------------------------------------------
		//Improvement PULO & Movement*******************
		float varVelo =8f,varVelo2 = 10f,varVelo3 = 20f; 
		if (puloCont == 0) {
			if (rb.velocity.z >= varVelo)
				rb.velocity = new Vector3 (rb.velocity.x, rb.velocity.y, varVelo);
			if (rb.velocity.z <= -varVelo)
				rb.velocity = new Vector3 (rb.velocity.x, rb.velocity.y, -varVelo);
			if (rb.velocity.x >= varVelo)
				rb.velocity = new Vector3 (varVelo, rb.velocity.y, rb.velocity.z);
			if (rb.velocity.x <= -varVelo)
				rb.velocity = new Vector3 (-varVelo, rb.velocity.y, rb.velocity.z);			
		} else if (puloCont == 1) {
			if (rb.velocity.z >= varVelo2)
				rb.velocity = new Vector3 (rb.velocity.x, rb.velocity.y, varVelo2);
			if (rb.velocity.z <= -varVelo2)
				rb.velocity = new Vector3 (rb.velocity.x, rb.velocity.y, -varVelo2);
			if (rb.velocity.x >= varVelo2)
				rb.velocity = new Vector3 (varVelo2, rb.velocity.y, rb.velocity.z);
			if (rb.velocity.x <= -varVelo2)
				rb.velocity = new Vector3 (-varVelo2, rb.velocity.y, rb.velocity.z);
			if (rb.velocity.y >= 20f)
				rb.velocity = new Vector3 (rb.velocity.x, 20f, rb.velocity.z);
		} else if (puloCont == 2) {
			if (rb.velocity.z >= varVelo3)
				rb.velocity = new Vector3 (rb.velocity.x, rb.velocity.y, varVelo3);
			if (rb.velocity.z <= -varVelo2)
				rb.velocity = new Vector3 (rb.velocity.x, rb.velocity.y, -varVelo2);
			if (rb.velocity.x >= varVelo2)
				rb.velocity = new Vector3 (varVelo3, rb.velocity.y, rb.velocity.z);
			if (rb.velocity.x <= -varVelo2)
				rb.velocity = new Vector3 (-varVelo2, rb.velocity.y, rb.velocity.z);
			if (rb.velocity.y >= 20f)
				rb.velocity = new Vector3 (rb.velocity.x, 20f, rb.velocity.z);
		}

		//**************************************
		//MOVEMENT------------------------------------------------------------------------------------------
		verticalSpeed = Input.GetAxis ("Vertical");

		if (verticalSpeed >= 0.1f && !Dash && !pular1) {
			rb.AddForce(Person.transform.forward * ( speed/Time.deltaTime),ForceMode.Acceleration);
			Fuel.value -= Time.deltaTime * 7F;

			if(Robot.transform.eulerAngles.z <= 360f && Robot.transform.eulerAngles.z >= 345f && !Dash && !pular1){
				Robot.transform.eulerAngles -= new Vector3(0f,0f,1f);
			}
		}
		else if (verticalSpeed <= -0.1f && !Dash && !pular1) {
			rb.AddForce (-Person.transform.forward * (speed / Time.deltaTime),ForceMode.Acceleration);
			Fuel.value -= Time.deltaTime * 7F;

			if(Robot.transform.eulerAngles.z <= 358f && Robot.transform.eulerAngles.z >= 320f && !Dash && !pular1){
				Robot.transform.eulerAngles += new Vector3(0f,0f,1f);
			}
		}

		//FIM MOVEMENT--------------------------------------------------------------------------------------

		//PULO----------------------------------------------------------------------------------------------
		if (Input.GetKeyDown (KeyCode.Space) && pular1 == false && puloCont == 0){
            polimento.transform.position = new Vector3(Robo_Ref.transform.position.x, (Robo_Ref.transform.position.y) - 0.5f, Robo_Ref.transform.position.z); // polimento do pulo e sua posição
            pular1 = true;
            puloCont = 1;
          
        }

		if (pular1 == true && puloCont == 1) {
			rb.AddForce (Person.transform.up * puloSpeed,ForceMode.Impulse);
			pular1 = false;
		} 
		//FIM PULO-------------------------------------------------------------------------------------------
			//GRAVITY--------------------------------
		rb.AddForce (Person.transform.up * -30f,ForceMode.Force);
			//END GRAVITY----------------------------
		//DASH------------------------------------------------------------------------------------------
		if (Input.GetKeyDown(KeyCode.LeftShift) && pular1 == false && puloCont == 1 || Input.GetKeyDown(KeyCode.RightShift) && pular1 == false && puloCont == 1)
        {
            polimento.transform.position = new Vector3(Robo_Ref.transform.position.x, (Robo_Ref.transform.position.y) - 0.5f, Robo_Ref.transform.position.z); // usado pelo efeito de jump e sua posição
            pular2 = true;
            puloCont = 2;
			Dash = true;
        }

        if(pular2 == true && puloCont == 2)
        {
			Fuel.value -= 11f;// CUSTO DASH NA ENERGIA--------------------------------------------------
            timer = 0.35f;
            rb.constraints = RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezePositionY;
			if (verticalSpeed >= 0.0f) {
				rb.AddForce (Person.transform.forward * 15f, ForceMode.Impulse);
			}
			if (verticalSpeed < 0.1f) {
				rb.AddForce (-Person.transform.forward * 15f, ForceMode.Impulse);
			}
            pular2 = false;
        }
        if (timer >= 0f)
            timer = timer - Time.deltaTime;
		if (timer <= 0.00000f) {
			rb.constraints = RigidbodyConstraints.None;
			Dash = false;
		}
		Person.transform.eulerAngles = Pivot.transform.eulerAngles;//Atribuição do anguglo do robo
		//FIM DASH------------------------------------------------------------------------------------------

		//CODICAO DE MORTE----------------------------------------------------------------------------------
		if (Person.position.y < -45.5f || Robot.position.y < -45.5f) {
			sfx.Death_Sound_Effect();
			txt_death.enabled = true;
			txt_death.gameObject.SetActive(true);
			Menu_Morte.SetActive(true);
			Robo_Corpo.SetActive(false);
			Robo_Ref.SetActive(false);
		}
		//FIM CODICAO DE MORTE------------------------------------------------------------------------------
	}//Fim Update
	
	void OnCollisionEnter (Collision col)
	{
        //if(col.gameObject.name == "Terreno")
	        //{
        //GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject> ();

		if (col.gameObject.tag == "Ground")
        {
            pular1 = false;
            puloCont = 0;
        }
        //}
    }//fim colision with.
	void OnTriggerEnter(Collider other){
		if (other.gameObject.tag == "Coletavel") {
			sfx.Energy();
			other.gameObject.SetActive (false);
			Fuel.value += 20f;
		}
        if (other.gameObject.tag == "colPlayer")
        {
            sfx.Energy();
            other.gameObject.SetActive(false);
            Fuel.value += 20f;
        }
    }

}
