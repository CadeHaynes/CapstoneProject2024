using System.Collections;
using System.Collections.Generic;
//using System.Numerics;
using UnityEngine;

namespace Cade.Testing
{
    public class CamMoveFOR_TESTING : MonoBehaviour
    {
        /*[SerializeField] Transform player;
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
        }*/

        [SerializeField] GameObject player;

        void Update()
        {
            Vector3 pos = new Vector3(player.transform.position.x, player.transform.position.y, transform.position.z);
            transform.position = pos;
        }
    }
}
