using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateImage : MonoBehaviour
{
    [SerializeField] private float rotateSpeed;

    private void OnEnable()
    {
        StartCoroutine(AnimateShineImage());
    }

    private IEnumerator AnimateShineImage()
    {
        float direction = Random.value > 0.5 ? 1 : -1;
        while (true)
        {
            transform.Rotate(Vector3.forward, direction * rotateSpeed * Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
    }
}
