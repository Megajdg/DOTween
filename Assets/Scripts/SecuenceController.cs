using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecuenceController : MonoBehaviour
{
    [SerializeField] CubeController cubeController;
    [SerializeField] CubeController2 cubeController2;
    public void StartSequence()
    {
        cubeController.StartMovement();
        cubeController2.StartMovement();
    }

    public void ResetSequence()
    {
        cubeController.ResetMovement();
        cubeController2.ResetMovement();
    }
}
