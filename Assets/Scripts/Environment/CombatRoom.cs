using Enemy;
using Score;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class CombatRoom : MonoBehaviour
{
    [SerializeField] private List<BaseRagdollBalance> _enemies;

    private Animator _anim;
    private BoxCollider2D _col;

    private void Start()
    {
        _anim = GetComponent<Animator>();
        _col = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (_enemies.Count > 0)
        {
            if (GetAliveCount() == 0)
            {
                _anim.SetBool("Open", true);
                _col.enabled = false;
            }
        }
    }

    private int GetAliveCount()
    {
        int count = 0;

        foreach (var enemy in _enemies)
        {
            if (enemy.alive)
            {
                count++;
            }
        }

        return count;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        _anim.SetBool("Open", false);
        _col.enabled = true;
    }
}
