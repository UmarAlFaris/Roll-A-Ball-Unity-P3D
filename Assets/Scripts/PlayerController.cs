using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public UnityEngine.UI.Button mainMenuButton;

    private Rigidbody body;
    private Vector2 moveInput;
    private int collected;
    private bool finished;
    private float speedMultiplier = 1f;
    private Coroutine speedBoostRoutine;

    private const int RequiredPickups = 12;

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        collected = 0;
        finished = false;
        winTextObject.SetActive(false);
        mainMenuButton.gameObject.SetActive(false);
        RefreshScore();
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 force = new Vector3(moveInput.x, 0f, moveInput.y);
        body.AddForce(force * speed * speedMultiplier);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished || !other.CompareTag("PickUp"))
            return;

        other.gameObject.SetActive(false);
        collected++;
        RefreshScore();

        if (collected >= RequiredPickups)
        {
            finished = true;
            ShowMessage("You Win!");
            mainMenuButton.gameObject.SetActive(true);

            // Enemy tag belongs to the body; remove its agent parent too.
            GameObject enemyBody = GameObject.FindGameObjectWithTag("Enemy");
            if (enemyBody != null)
            {
                Transform root = enemyBody.transform.parent;
                Destroy(root != null ? root.gameObject : enemyBody);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (finished || !collision.gameObject.CompareTag("Enemy"))
            return;

        finished = true;
        ShowMessage("You Lose!");
        Destroy(gameObject);
    }

    private void RefreshScore()
    {
        countText.text = $"Count: {collected}";
    }

    private void ShowMessage(string message)
    {
        winTextObject.GetComponent<TextMeshProUGUI>().text = message;
        winTextObject.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ActivateSpeedBoost(float multiplier, float duration)
    {
        if (speedBoostRoutine != null)
            return;

        speedBoostRoutine = StartCoroutine(SpeedBoost(multiplier, duration));
    }

    private IEnumerator SpeedBoost(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        speedMultiplier = 1f;
        speedBoostRoutine = null;
    }
}
