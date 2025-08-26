using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    void Start()
    {
        StartAnimation();
    }

    private void StartAnimation()
    {
        transform.DOMoveY(transform.position.y + 1,.5f).SetLoops(-1,LoopType.Yoyo).SetEase(Ease.InOutQuad);
        transform.DORotate(new Vector3(Vector3.up.x, Vector3.up.y + 90, Vector3.up.z), .5f).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear);
    }
}
