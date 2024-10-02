using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeginChase : MonoBehaviour
{
    [SerializeField] private GameObject _giantist;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        _giantist.SetActive(true);
        Camera.main.GetComponent<PlayerCamera>().FollowGiantist();
    }
}
