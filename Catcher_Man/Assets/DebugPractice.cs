
using UnityEngine;

public class DebugPractice : MonoBehaviour
{
    private int hp = 100;

    private void Start()
    {
        int damage = 20;
        TakeDamage(damage);
        Debug.Log($"残りHP: {hp}");
    }

    private void TakeDamage(int damage)
    {
        hp -= damage;
    }
}
