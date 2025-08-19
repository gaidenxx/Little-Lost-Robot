using UnityEngine;
using System.Collections;

public class AnimationPlayer : MonoBehaviour {

    public Animator jumpPol;
    public GameObject arcJump;
    public int duration;
    private Renderer[] meshChildren;

    // Use this for initialization
    void Start()
    {
        meshChildren = gameObject.GetComponentsInChildren<Renderer>();
        Debug.Log(meshChildren.ToString());

        foreach (MeshRenderer mesh in meshChildren){
            if (mesh.gameObject != gameObject)
                mesh.enabled = false;
        }

        jumpPol = GetComponent<Animator>();
        /*
        GameObject puloPolimento = GameObject.FindGameObjectWithTag("PolJump");
        puloPolimento.GetComponent<Renderer>().enabled = false;
        */
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpPol.SetBool("JumpPol", true);
            foreach (MeshRenderer mesh in meshChildren)
            {
                if (mesh.gameObject != gameObject)
                    mesh.enabled = true;
            }
            StartCoroutine(waitAnimation());
        }
    }

    IEnumerator waitAnimation() {
        //This is a coroutine
        Debug.Log("Start Wait() function. The time is: " + Time.time);
        Debug.Log("Float duration = " + duration);
        yield return new WaitForSeconds(duration);   //Wait
        Debug.Log("End Wait() function and the time is: " + Time.time);
        resetState();
    }

    void resetState() {
        jumpPol.SetBool("JumpPol", false);
        foreach (MeshRenderer mesh in meshChildren)
        {
            if (mesh.gameObject != gameObject)
                mesh.enabled = false;
        }
    }
}
