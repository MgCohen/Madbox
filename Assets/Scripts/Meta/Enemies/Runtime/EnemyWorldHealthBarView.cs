using Madbox.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace Madbox.Enemies
{
    /// <summary>
    /// World-space health bar driven by <see cref="Damageable"/> on the same enemy hierarchy.
    /// Builds UI at runtime if references are unset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyWorldHealthBarView : MonoBehaviour
    {
        private const float BarWorldWidth = 1.0f;

        private const float BarWorldHeight = 0.12f;

        private const float VerticalOffset = 1.35f;

        [SerializeField]
        private Damageable damageable;

        [SerializeField]
        private RectTransform fillRect;

        [SerializeField]
        private Canvas worldCanvas;

        private float fullFillWidth;

        private void Awake()
        {
            if (damageable == null)
            {
                damageable = GetComponentInChildren<Damageable>(true);
            }

            if (worldCanvas == null || fillRect == null)
            {
                BuildRuntimeBar();
            }

            if (fillRect != null)
            {
                fullFillWidth = fillRect.sizeDelta.x;
            }
        }

        private void OnEnable()
        {
            if (damageable != null)
            {
                damageable.Damaged += OnHealthChanged;
                damageable.Died += OnHealthChanged;
            }

            RefreshBar();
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
            if (worldCanvas != null && worldCanvas.renderMode == RenderMode.WorldSpace)
            {
                Transform cam = Camera.main != null ? Camera.main.transform : null;
                if (cam != null)
                {
                    Vector3 toCam = cam.position - worldCanvas.transform.position;
                    toCam.y = 0f;
                    if (toCam.sqrMagnitude > 0.0001f)
                    {
                        worldCanvas.transform.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
                    }
                }
            }
        }

        private void OnHealthChanged(object _, System.EventArgs __)
        {
            RefreshBar();
        }

        private void RefreshBar()
        {
            if (damageable == null || fillRect == null)
            {
                return;
            }

            float max = damageable.MaxHp;
            float t = max > 0f ? Mathf.Clamp01(damageable.CurrentHp / max) : 0f;
            Vector2 size = fillRect.sizeDelta;
            size.x = fullFillWidth * t;
            fillRect.sizeDelta = size;

            if (worldCanvas != null)
            {
                worldCanvas.enabled = damageable.IsAlive && max > 0f;
            }
        }

        private void BuildRuntimeBar()
        {
            var canvasGo = new GameObject("EnemyHealthBarCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvasGo.transform.localPosition = new Vector3(0f, VerticalOffset, 0f);
            canvasGo.transform.localRotation = Quaternion.identity;
            canvasGo.transform.localScale = Vector3.one * 0.01f;

            worldCanvas = canvasGo.AddComponent<Canvas>();
            worldCanvas.renderMode = RenderMode.WorldSpace;
            RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(BarWorldWidth * 100f, BarWorldHeight * 100f);

            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            var bgGo = new GameObject("Background");
            bgGo.transform.SetParent(canvasGo.transform, false);
            RectTransform bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            Image bgImage = bgGo.AddComponent<Image>();
            bgImage.sprite = CreateUiSprite();
            bgImage.color = new Color(0.15f, 0.15f, 0.15f, 0.85f);

            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(canvasGo.transform, false);
            fillRect = fillGo.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(0f, 1f);
            fillRect.pivot = new Vector2(0f, 0.5f);
            fillRect.sizeDelta = new Vector2(BarWorldWidth * 100f - 8f, BarWorldHeight * 100f - 8f);
            fillRect.anchoredPosition = new Vector2(4f, 0f);
            Image fillImage = fillGo.AddComponent<Image>();
            fillImage.sprite = CreateUiSprite();
            fillImage.color = new Color(0.25f, 0.85f, 0.35f, 0.95f);

            fullFillWidth = fillRect.sizeDelta.x;
        }

        private static Sprite CreateUiSprite()
        {
            Texture2D tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
