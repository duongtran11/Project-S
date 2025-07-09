using App.Runtime.Agent;
using App.Runtime.UI;
using UnityEngine;

namespace App.Runtime.Manager
{
    public class GameManager : MonoBehaviour
    {
        public PlayerController Player;
        public NPCController Enemy;
        public HealthBar PlayerHealthBar;
        public HealthBar EnemyHealthBar;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            PlayerHealthBar.Initialize(Player);
            EnemyHealthBar.Initialize(Enemy);
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
