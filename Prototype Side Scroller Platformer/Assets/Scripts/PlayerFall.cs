using UnityEngine;

public class PlayerFallDeath : MonoBehaviour
{
    [SerializeField] private float deathY = -20f;   // fall below this and you die

    private bool dead;

    private void Update()
    {
        if (dead) return;

        if (transform.position.y < deathY)
        {
            dead = true;

            if (DeathScreen.Instance != null) DeathScreen.Instance.Show();
        }
    }

    // Draws a red line in the Scene view so you can see where the death height is
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(transform.position.x - 50f, deathY, 0f),
                        new Vector3(transform.position.x + 50f, deathY, 0f));
    }
}