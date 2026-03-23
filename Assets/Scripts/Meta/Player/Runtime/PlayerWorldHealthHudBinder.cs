using Madbox.Entities;
using TMPro;
using UnityEngine;

namespace Madbox.Players
{
    /// <summary>
    /// World-space HUD bound to the player root: shows <see cref="Damageable"/> current / max HP.
    /// Assign <see cref="hudRoot"/> to a child Canvas under the player; creates one at runtime if null.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerWorldHealthHudBinder : MonoBehaviour
    {
        private const float VerticalOffset = 2.1f;

        [SerializeField]
        private Damageable damageable;

        [SerializeField]
        private Transform hudRoot;

        [SerializeField]
        private TMP_Text healthLabel;

        private void Awake()
        {
            if (damageable == null)
            {
                damageable = GetComponent<Damageable>();
                if (damageable == null)
                {
                    damageable = GetComponentInChildren<Damageable>(true);
                }
            }

            if (healthLabel == null)
            {
                BuildRuntimeHud();
            }
        }

        private void OnEnable()
        {
            if (damageable != null)
            {
                damageable.Damaged += OnHealthChanged;
                damageable.Died += OnHealthChanged;
            }

            RefreshText();
        }

        private void OnDisable()
        {
            if (damageable != null)
            {
                damageable.Damaged -= OnHealthChanged;
                damageable.Died -= OnHealthChanged;
            }
        }

        private void LateUpdate()
        {
            if (hudRoot != null && Camera.main != null)
            {
                Vector3 toCam = Camera.main.transform.position - hudRoot.position;
                toCam.y = 0f;
                if (toCam.sqrMagnitude > 0.0001f)
                {
                    hudRoot.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
                }
            }
        }

        private void OnHealthChanged(object _, System.EventArgs __)
        {
            RefreshText();
        }

        private void RefreshText()
        {
            if (healthLabel == null || damageable == null)
            {
                return;
            }

            int cur = Mathf.CeilToInt(damageable.CurrentHp);
            int max = Mathf.CeilToInt(damageable.MaxHp);
            healthLabel.text = $"{cur} / {max}";
        }

        private void BuildRuntimeHud()
        {
            var canvasGo = new GameObject("PlayerHealthHud");
            canvasGo.transform.SetParent(transform, false);
            canvasGo.transform.localPosition = new Vector3(0f, VerticalOffset, 0f);
            canvasGo.transform.localRotation = Quaternion.identity;
            canvasGo.transform.localScale = Vector3.one * 0.02f;
            hudRoot = canvasGo.transform;

            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(200f, 60f);
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            var textGo = new GameObject("HealthText");
            textGo.transform.SetParent(canvasGo.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            healthLabel = textGo.AddComponent<TextMeshProUGUI>();
            healthLabel.alignment = TextAlignmentOptions.Center;
            healthLabel.fontSize = 36f;
            healthLabel.color = Color.white;
            healthLabel.text = "0 / 0";
        }
    }
}
