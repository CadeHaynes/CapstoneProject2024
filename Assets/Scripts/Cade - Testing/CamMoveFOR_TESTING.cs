using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Testing
{
    public class CamMoveFOR_TESTING : MonoBehaviour
    {
        [SerializeField] Transform player;
        [SerializeField] float speed;

        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            var hori = Input.GetAxisRaw("Horizontal");

            var vert = Input.GetAxisRaw("Vertical");

            player.position = new Vector3(player.position.x + (speed * hori), player.position.y + (speed * vert), player.position.z);
        }
    }
}
