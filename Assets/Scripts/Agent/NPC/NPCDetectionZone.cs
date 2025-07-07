using UnityEngine;

namespace App.Runtime.Agent
{
    public class NPCDetectionZone : MonoBehaviour
    {
        private NPCController _controller;
        void Awake()
        {
            _controller = GetComponentInParent<NPCController>();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                _controller.Detected = true;
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                _controller.Detected = false;
            }
        }
    }
}