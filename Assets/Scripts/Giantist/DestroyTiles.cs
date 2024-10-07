using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DestroyTiles : MonoBehaviour
{
    /*
     * This class handles the destruction of tiles
     */
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private GameObject _destroyParticle;
    private Tilemap _tilemap;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (UnityExtensions.IsInLayerMask(_targetLayer, collision.gameObject.layer))
        {
            _tilemap = collision.gameObject.GetComponent<Tilemap>();

            foreach (ContactPoint2D hit in collision.contacts)
            {
                Vector2 pos = hit.point - hit.normal * 0.01f;

                _tilemap.SetTile(_tilemap.WorldToCell(pos), null);
                Instantiate(_destroyParticle, pos, Quaternion.identity);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (UnityExtensions.IsInLayerMask(_targetLayer, collision.gameObject.layer))
        {
            _tilemap = collision.gameObject.GetComponent<Tilemap>();

            foreach (ContactPoint2D hit in collision.contacts)
            {
                float posx = hit.point.x - hit.normal.x * 0.01f;
                float posy = hit.point.y - 0.1f;

                Vector2 pos = new Vector2(posx, posy);
                _tilemap.SetTile(_tilemap.WorldToCell(pos), null);
            }
        }
    }
}
