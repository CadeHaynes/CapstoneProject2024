using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeginChase : MonoBehaviour
{
    [SerializeField] private GameObject _giantist;
    [SerializeField] private Transform _newTarget;
    [SerializeField] private float _newCamSize;
    [SerializeField] private float _transitionSpeed;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        _giantist.SetActive(true);
        PlayerCamera cam = Camera.main.GetComponent<PlayerCamera>();
        cam.ChangeTarget(_newTarget, _newCamSize, _transitionSpeed, 0);
        cam.DisableSlowMo();
    }
}
