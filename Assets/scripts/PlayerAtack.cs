using UnityEngine;
using System.Collections;

public class PlayerAtack : MonoBehaviour
{
    [SerializeField] private GameObject slashEffect;

    private void Start()
    {
        slashEffect.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        slashEffect.SetActive(true);

        yield return new WaitForSeconds(0.15f);

        slashEffect.SetActive(false);
    }
}
