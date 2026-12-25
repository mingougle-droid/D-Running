using UnityEngine;
using UnityEngine.SceneManagement;

public class ShootingGameManager : MonoBehaviour
{


    [Header("”{—¦")]
    [SerializeField] private float multiplier = 1f;

    public float Multiplier => multiplier;
    private void Start()
    {
        // ‘O‰ñ‚ÌƒVƒ…[ƒeƒBƒ“ƒO‚Å•Û‘¶‚µ‚½”{—¦‚ğ“Ç‚İ‚Ş
        multiplier = RunData.Multiplier;

        Debug.Log("ŠJn”{—¦: ~" + multiplier.ToString("F1"));
    }


    public void AddMultiplier(float amount)
    {
        multiplier += amount;

        // ‘‰ÁŒã‚Ì”{—¦‚ğAŸ‚ÌƒV[ƒ“‚Öˆø‚«Œp‚®‚½‚ß•Û‘¶‚·‚é
        RunData.Multiplier = multiplier;

        Debug.Log("Œ»İ”{—¦: ~" + multiplier);
    }



}