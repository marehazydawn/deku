using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movecamera : MonoBehaviour
{
    public GameObject player;
    public GameObject cam;
    private Vector3 camPos;
    private Transform playerTrans;

    // Start is called before the first frame update
    void Start()
    {
        camPos = cam.transform.position;
        playerTrans = player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        cam.transform.position = camPos + playerTrans.position;
    }
}
