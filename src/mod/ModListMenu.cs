using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ModList
{
    /// <summary>
    /// Makes the main menu's version number ("v81", bottom-left) a button that opens a "Mod List" panel:
    ///
    ///   Mod List
    ///   ModName, 1.2.3, (Vanilla Compatible)
    ///   OtherMod, 0.4.0
    ///
    /// The game's Credits dialog has no class of its own: it's a plain UI object (CreditsPanel) that
    /// the Credits button shows and its Back button hides. So the Mod List panel is our own copy of that
    /// object, with its own title and text; the game's objects aren't changed.
    /// </summary>
    internal static class ModListMenu
    {
        private const string PanelName = "ModList_ModsPanel";
        private const string CreditsPanelName = "CreditsPanel";
        private const string CreditsTextName = "CreditsText";

        private static MenuManager menu;
        private static GameObject panel;        // our copy
        private static TMP_Text body;           // its CreditsText
        private static RectTransform content;   // its scroll view's content
        private static bool hidMenuButtons;
        private static bool loggedText;

        public static void Attach(MenuManager mm)
        {
            if (mm == null || mm.isInitScene || mm.versionNumberText == null) return;
            menu = mm;
            panel = null;
            hidMenuButtons = false;

            GameObject credits = FindCreditsPanel(mm);
            if (credits == null)
            {
                Plugin.Log.LogWarning("Could not find the main menu's Credits panel; the mod list isn't available.");
                return;
            }
            panel = BuildPanel(credits);
            MakeVersionClickable(mm.versionNumberText);
            Plugin.Log.LogInfo("Click the main menu's version number to see the mod list.");
        }

        private static GameObject BuildPanel(GameObject credits)
        {
            GameObject copy = Object.Instantiate(credits, credits.transform.parent);
            copy.name = PanelName;
            copy.SetActive(false);

            TMP_Text[] texts = copy.GetComponentsInChildren<TMP_Text>(true);
            body = texts.FirstOrDefault(t => t.name == CreditsTextName)
                ?? texts.OrderByDescending(t => (t.text ?? "").Length).FirstOrDefault();
            TMP_Text title = texts.FirstOrDefault(t => t != body && t.text != null && t.text.Trim().Equals("Credits", StringComparison.OrdinalIgnoreCase));
            if (title != null) title.text = "Mod List";
            if (body != null) body.text = "";

            ScrollRect scroll = body != null ? body.GetComponentInParent<ScrollRect>(true) : null;
            content = scroll != null ? scroll.content : null;

            // Its buttons (Back) keep their own actions, which Instantiate pointed at the copy, and also close it.
            foreach (Button button in copy.GetComponentsInChildren<Button>(true))
                button.onClick.AddListener(Hide);

            return copy;
        }

        private static void Show()
        {
            if (panel == null) return;

            if (body != null)
            {
                body.text = string.Join("\n", InstalledMods.Lines());
                // The game keeps the credits text component switched off until the Credits button turns it on,
                // so the copy's is off too: turn it on.
                if (!body.enabled) Plugin.Log.LogInfo("Credits text component was disabled; enabling it in the Mods panel.");
                body.enabled = true;
                for (Transform t = body.transform; t != null && t != panel.transform; t = t.parent)
                    if (!t.gameObject.activeSelf) t.gameObject.SetActive(true);
            }

            // Like the Credits dialog: the main buttons are hidden while it's open.
            if (menu.menuButtons != null && menu.menuButtons.activeSelf)
            {
                menu.menuButtons.SetActive(false);
                hidMenuButtons = true;
            }
            panel.transform.SetAsLastSibling();
            panel.SetActive(true);
            try { menu.PlayConfirmSFX(); } catch { }

            FitContent();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            if (!loggedText) { loggedText = true; LogText(); }
        }

        private static void Hide()
        {
            if (panel != null) panel.SetActive(false);
            if (hidMenuButtons && menu != null && menu.menuButtons != null) menu.menuButtons.SetActive(true);
            hidMenuButtons = false;
        }

        /// <summary>The scroll content is sized for the long credits; size it to the list so it only scrolls when needed.</summary>
        private static void FitContent()
        {
            if (content == null || body == null) return;
            Canvas.ForceUpdateCanvases();
            body.ForceMeshUpdate(true);
            float listHeight = body.GetPreferredValues(body.text, body.rectTransform.rect.width, 0f).y;
            float bodyTop = -body.rectTransform.anchoredPosition.y;
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(0f, bodyTop + listHeight + 8f));
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, 0f);
            ScrollRect scroll = content.GetComponentInParent<ScrollRect>(true);
            if (scroll != null) scroll.verticalNormalizedPosition = 1f;
        }

        /// <summary>The Credits panel: named CreditsPanel, usually beside the main buttons (MenuContainer).</summary>
        private static GameObject FindCreditsPanel(MenuManager mm)
        {
            Transform container = mm.menuButtons != null ? mm.menuButtons.transform.parent : null;
            if (container != null)
                foreach (Transform child in container)
                    if (child.name == CreditsPanelName) return child.gameObject;

            Canvas canvas = mm.versionNumberText.canvas != null ? mm.versionNumberText.canvas.rootCanvas : null;
            Transform root = canvas != null ? canvas.transform : mm.transform;
            return root.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t => t.name == CreditsPanelName)?.gameObject;
        }

        private static void MakeVersionClickable(TextMeshProUGUI version)
        {
            GameObject go = version.gameObject;
            version.raycastTarget = true;
            Button button = go.GetComponent<Button>() ?? go.AddComponent<Button>();
            button.targetGraphic = version;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.6f);
            colors.pressedColor = new Color(1f, 1f, 1f, 0.4f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(() =>
            {
                try { Show(); }
                catch (Exception e) { Plugin.Log.LogError($"Opening the mod list failed: {e}"); }
            });
        }

        /// <summary>Logs the list text's state once, to help if it doesn't show.</summary>
        private static void LogText()
        {
            try
            {
                if (body == null) return;
                Canvas.ForceUpdateCanvases();
                Plugin.Log.LogInfo($"Mod list text: active={body.isActiveAndEnabled} chars={body.textInfo?.characterCount} " +
                                   $"enabled={body.enabled} color={body.color} alpha={body.canvasRenderer.GetAlpha()} cull={body.canvasRenderer.cull} " +
                                   $"material={body.materialForRendering?.name} font={body.font?.name} size={body.fontSize} " +
                                   $"rect={body.rectTransform.rect} content={(content != null ? content.rect.ToString() : "none")}");
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Text log failed: {e.Message}"); }
        }
    }
}
