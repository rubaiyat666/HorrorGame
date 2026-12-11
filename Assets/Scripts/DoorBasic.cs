using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorBasic : MonoBehaviour
{
    public Animator doorAnim;
    public bool inReach;
    public GameObject openText;
    public AudioSource doorSound;




    void Start()
    {
        inReach=false;
    }

    
    void OntriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Reach")
        {
            inReach = true;
            openText.SetAtive = true;
            
        }


    }

    void OntriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Reach")
        {
            inReach = false;
            openText.SetAtive = false;
            
        }


    }


    void Update()
    {
        if (inReach && input.GetButtonDown("Interact"))
        {
            DoorOpens();
        }

        else 
        {
            DoorCloses();
        }
    }




}
