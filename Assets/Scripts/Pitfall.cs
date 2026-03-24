using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pitfall : MonoBehaviour
{
    public Transform playerspawn; // Referência ao jogador
    public Transform player; // Referência ao jogador
    public float ropeLength = 2.0f; // Comprimento da corda
    public float swingSpeed = 5.0f; // Velocidade de oscilação

    public PitfallDetection detector;
    public LineRenderer _lineRenderer;
    public DistanceJoint2D _distanceJoint;
    public Vector2 lastHookPos;

    // Start is called before the first frame update
    void Start()
    {
        _distanceJoint.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        

        if (PlayerMovement.instance.isInteracting)
        {
            if (detector.Hook != null)
            {
                lastHookPos = detector.Hook.transform.position;
                //return;
            }
            //_lineRenderer.SetPosition(0, lastHookPos);
            //_lineRenderer.SetPosition(1, player.position);
            _distanceJoint.connectedAnchor = lastHookPos;
            _distanceJoint.enabled = true;
            _lineRenderer.enabled = true;
        }
        else
        {
            _distanceJoint.enabled = false;
            _lineRenderer.enabled = false;
        }
        if (_distanceJoint.enabled)
        {
            _lineRenderer.SetPosition(0, lastHookPos);
            _lineRenderer.SetPosition(1, player.position);
        }
    }

    public void ResetPlayer()
    {
        player.transform.position = playerspawn.position;
    }
}
