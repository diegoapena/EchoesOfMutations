using UnityEngine;

public class Collition : MonoBehaviour
{
    private bool crossingStarted;

    private void OnTriggerEnter(Collider other)
    {
        if (crossingStarted || !other.CompareTag("Car"))
            return;

        var manager = GameManager.Instance;
        if (manager == null || manager.car == null || manager.mutantCinematic == null ||
            other.attachedRigidbody == null || other.attachedRigidbody.gameObject != manager.car.gameObject)
            return;

        crossingStarted = true;
        var deer = manager.mutantCinematic;
        deer.gameObject.SetActive(true);
        manager.car.speed = 10f;

        // The trigger keeps the sequence running after the deer and car are disabled.
        StartCoroutine(deer.PlayCrossing(manager.car.gameObject));
    }
}
