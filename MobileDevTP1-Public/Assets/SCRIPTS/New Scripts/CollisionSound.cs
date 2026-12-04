using UnityEngine;

public class CollisionSound : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField][Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private string requiredTag = "";
    [SerializeField] private float cooldown = 0.2f;

    private float lastPlayTime = -10f;

    private void OnTriggerEnter(Collider other)
    {
        if (requiredTag != "" && !other.CompareTag(requiredTag)) return;
        Play();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (requiredTag != "" && !collision.collider.CompareTag(requiredTag)) return;
        Play();
    }

    private void Play()
    {
        if (clip == null) return;
        if (Time.time - lastPlayTime < cooldown) return;
        lastPlayTime = Time.time;

        GameObject temp = new GameObject("TempSound");
        AudioSource source = temp.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.Play();
        Destroy(temp, clip.length + 0.1f);
    }
}