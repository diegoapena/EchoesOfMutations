using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TestCinematicMutant : MonoBehaviour
{
    private const float CrossingDuration = 1f;

    public float MutantSpeed;
    public GameObject OptionsUI;
    public CinemachineCamera CarCamera;
    public CinemachineCamera CarCrashCamera;
    public CinemachineCamera DummyAnimationCamera;
    public Animator AnimacionDummy;
    [SerializeField] private GameObject crashFire;

    private void Start()
    {
        OptionsUI.SetActive(false);
        CarCamera.Priority = 1;
        AnimacionDummy.Play("IdleDummy");
    }

    public void ActivarPanel()
    {
        OptionsUI.SetActive(true);
    }

    public IEnumerator PlayCrossing(GameObject car)
    {
        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + Vector3.left * MutantSpeed * CrossingDuration;
        float elapsed = 0f;
        while (elapsed < CrossingDuration)
        {
            yield return null;
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(startPosition, endPosition, elapsed / CrossingDuration);
        }

        ActivarPanel();
        yield return new WaitForSeconds(1f);

        CarCrashCamera.Priority = 1;
        DummyAnimationCamera.Priority = 0;
        CarCamera.Priority = 0;
        if (crashFire != null)
            crashFire.SetActive(true);

        // Give Cinemachine a frame to switch and keep the pickup available through any blend.
        yield return null;
        while (CinemachineCore.IsLive(CarCamera))
            yield return null;

        car.SetActive(false);
        gameObject.SetActive(false);

        yield return new WaitForSeconds(3f);
        OptionsUI.SetActive(false);

        yield return new WaitForSeconds(6f);
        DummyAnimationCamera.Priority = 1;
        CarCamera.Priority = 0;
        CarCrashCamera.Priority = 0;
        AnimacionDummy.Play("DummyAnimation");

        yield return null;
        while (CinemachineCore.IsLive(CarCrashCamera))
            yield return null;

        if (crashFire != null)
            crashFire.SetActive(false);

        yield return new WaitForSeconds(5f);
        OptionsUI.SetActive(true);
        SceneManager.LoadScene("EchoesOfMutationsGameplay");
    }
}
