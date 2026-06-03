using UnityEngine;

namespace MarsSurvive
{
    public class BaseInitializer : MonoBehaviour
    {
        void Start()
        {
            if (GameManager.Instance == null)
            {
                var gmObj = new GameObject("GameManager");
                gmObj.AddComponent<GameManager>();
            }

            if (UI.UIManager.Instance == null)
            {
                var uiObj = new GameObject("UIManager");
                uiObj.AddComponent<UI.UIManager>();
            }
        }
    }
}
