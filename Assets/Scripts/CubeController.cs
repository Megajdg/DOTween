using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CubeController : MonoBehaviour
{
    [SerializeField] Transform cube;
    [SerializeField] Material cubeMAT;
    [SerializeField] Material cubeMATChange;
    [SerializeField] Material cubeMATChange2;
    [SerializeField] Transform endingPos;
    [SerializeField] TMP_Text pablo;

    Vector3 cubeStartPos;

    Sequence sequence;

    private void Start()
    {
        cubeStartPos = cube.transform.position;
    }

    public void StartMovement()
    {
        sequence = DOTween.Sequence().Append(cube.DOJump(endingPos.position, 3.0f, 1, 1)).Append(cubeMAT.DOColor(cubeMATChange.color, 0.5f)).Append(cubeMAT.DOColor(cubeMATChange2.color, 0.5f));
        StartCoroutine(ActivarDespuesDe1s());

        if (sequence != null && !sequence.IsActive())
        {
            sequence.Play();
        }
    }
    IEnumerator ActivarDespuesDe1s()
    {
        yield return new WaitForSeconds(1f);
        pablo.gameObject.SetActive(true);
    }
    public void ResetMovement()
    {
        if (sequence != null && sequence.IsActive())
        {
            sequence.Kill();
        }

        if (pablo.IsActive())
        {
            pablo.gameObject.SetActive(false);
        }
        else
        {
            StopAllCoroutines();
        }
        cube.transform.position = cubeStartPos;
    }

}
