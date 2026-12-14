using UnityEngine;

/// A rock or crate. A hard hit costs score, shakes the camera and plays a bump sound.
public class Obstacle : MonoBehaviour
{
    [SerializeField] private float hardHitSpeed = 2.5f;
    [SerializeField] private float timeBetweenHits = 1f;

    private float nextHitTime;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;
        if (Time.time < nextHitTime || collision.relativeVelocity.magnitude < hardHitSpeed) return;
        if (GameManager.Instance.State != GameManager.GameState.Playing) return;

        nextHitTime = Time.time + timeBetweenHits;
        GameManager.Instance.HitObstacle();
        AudioManager.Play(AudioManager.Sound.Bump);
    }
}
