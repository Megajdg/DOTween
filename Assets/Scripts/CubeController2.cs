using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeController2 : MonoBehaviour
{
    [SerializeField] Transform cubeII;
    [SerializeField] Transform cubeIII;
    [SerializeField] Transform cubeII_first;
    [SerializeField] Transform cubeII_second;
    [SerializeField] Transform cubeII_third;
    [SerializeField] Transform cube_crash;
    [SerializeField] Transform cubeIII_first;
    [SerializeField] Transform cubeIII_second;
    [SerializeField] Transform cubeIII_third;
    [SerializeField] Transform cubeIII_fourth;
    [SerializeField] Transform cubeIII_fifth;

    Vector3 cubeIIstartPos;
    Vector3 cubeIIIstartPos;

    Sequence sequence;

    private void Start()
    {
        cubeIIstartPos = cubeII.transform.position;
        cubeIIIstartPos = cubeIII.transform.position;
    }

    public void StartMovement()
    {
        sequence = DOTween.Sequence()
        .Append(cubeII.DOJump(cubeII_first.position, 3.0f, 1, 2))
        .Join(cubeIII.DOMove(cubeIII_first.position, 2))
        .Append(cubeII.DOMove(cubeII_second.position, 2))
        .Join(cubeIII.DOJump(cubeIII_second.position, 3.0f, 2, 2))
        .Append(cubeII.DOJump(cubeII_third.position, 3.0f, 1, 3))
        .Join(cubeIII.DOMove(cubeIII_third.position, 3))
        .Append(cubeIII.DOJump(cubeIII_fourth.position, 3.0f, 1, 1))
        .Append(cubeIII.DOJump(cubeIII_fifth.position, 3.0f, 1, 1))
        .Append(cubeII.DOJump(cube_crash.position, 3.0f, 1, 1))
        .Join(cubeIII.DOJump(cube_crash.position, 3.0f, 1, 1))
        .Append(cubeII.DOLocalRotate(new Vector3 (0, 1080, 0), 5, RotateMode.LocalAxisAdd))
        .Join(cubeIII.DOLocalRotate(new Vector3(0, -1080, 0), 5, RotateMode.LocalAxisAdd));

        if (sequence != null && !sequence.IsActive())
        {
            sequence.Play();
        }
    }

    public void ResetMovement()
    {
        if (sequence != null && sequence.IsActive())
        {
            sequence.Kill();
        }

        cubeII.transform.position = cubeIIstartPos;
        cubeIII.transform.position = cubeIIIstartPos;
    }
}
