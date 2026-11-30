using UnityEngine;

public class Blackboard : MonoBehaviour
{
    private Player _player;

    private void Update()
    {
        if(_player == null)
        {
            _player = FindAnyObjectByType<Player>();
        }
        transform.LookAt(_player.transform);
    }
}
