using System.Collections;
using UnityEngine;

public class ShipFlightRoutine : MonoBehaviour
{
    [Header("Параметри польоту")]
    [SerializeField] private float takeOffHeight = 4.0f;
    [SerializeField] private float flightRadius = 12.0f;
    [SerializeField] private float flightDuration = 8.0f;

    [Header("Звук зльоту та польоту")]
    [SerializeField] private AudioSource flightAudioSource;
    [SerializeField] private AudioClip takeOffClip;
    [SerializeField] private AudioClip flightLoopClip;

    private Vector3 homePosition;
    private Quaternion homeRotation;
    private bool isFlying = false;

    void Awake()
    {
        homePosition = transform.position;
        homeRotation = transform.rotation;

        if (flightAudioSource == null)
        {
            flightAudioSource = GetComponent<AudioSource>();
        }
    }

    [ContextMenu("Test Flight")]
    public void LaunchShipFlight()
    {
        if (!isFlying)
        {
            StartCoroutine(FlightRoutine());
        }
    }

    private IEnumerator FlightRoutine()
    {
        isFlying = true;

        // Одноразовий звук зльоту
        if (flightAudioSource != null && takeOffClip != null)
        {
            flightAudioSource.loop = false;
            flightAudioSource.PlayOneShot(takeOffClip);
        }

        float elapsed = 0f;
        Vector3 launchPeak = homePosition + Vector3.up * takeOffHeight;

        // Плавний набір висоти
        while (elapsed < 1.0f)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(homePosition, launchPeak, elapsed / 1.0f);
            yield return null;
        }

        // Зациклений звук польоту на час траєкторії
        if (flightAudioSource != null && flightLoopClip != null)
        {
            flightAudioSource.clip = flightLoopClip;
            flightAudioSource.loop = true;
            flightAudioSource.Play();
        }

        // Орбітальний політ
        elapsed = 0f;
        while (elapsed < flightDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / flightDuration;
            float angle = progress * Mathf.PI * 2f;

            float xOffset = Mathf.Sin(angle) * flightRadius;
            float zOffset = (1f - Mathf.Cos(angle)) * (flightRadius * 0.7f);
            float yVariation = Mathf.Sin(angle * 2f) * 1.5f;

            Vector3 nextPos = launchPeak + (transform.right * xOffset) + (transform.forward * zOffset) + (Vector3.up * yVariation);

            Vector3 flightDirection = (nextPos - transform.position).normalized;
            if (flightDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flightDirection), Time.deltaTime * 5f);
            }

            transform.position = nextPos;
            yield return null;
        }

        // Зупинка зацикленого звуку польоту перед посадкою
        if (flightAudioSource != null && flightAudioSource.loop)
        {
            flightAudioSource.Stop();
            flightAudioSource.loop = false;
        }

        // Повернення на базу та посадка
        elapsed = 0f;
        while (elapsed < 1.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 1.5f;
            transform.position = Vector3.Lerp(transform.position, homePosition, t);
            transform.rotation = Quaternion.Slerp(transform.rotation, homeRotation, t);
            yield return null;
        }

        transform.position = homePosition;
        transform.rotation = homeRotation;
        isFlying = false;
    }
}