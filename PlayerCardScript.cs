using UnityEngine;
using UnityEngine.UI;

namespace TraderScrolling
{
    // Was a MonoBehaviour (logic in Awake). Now a static class called from the patch postfix (see TraderScrollingScript).
    public static class PlayerCardScript
    {
        private static int _appliedToInstanceId;

        public static void Apply()
        {
            var rightPerson = GameObject.Find("Right Person");
            if (rightPerson == null)
            {
                return;
            }

            // Run once per UI instance
            var id = rightPerson.GetInstanceID();
            if (id == _appliedToInstanceId)
            {
                return;
            }

            RectTransform money = null;
            RectTransform tileRect = null;
            foreach (var rect in rightPerson.GetComponentsInChildren<RectTransform>(true))
            {
                if (money == null && rect.name == "Money") money = rect;
                if (tileRect == null && rect.name == "Background Tile") tileRect = rect;
            }

            HorizontalLayoutGroup moneyLayout = null;
            foreach (var layout in rightPerson.GetComponentsInChildren<HorizontalLayoutGroup>(true))
            {
                if (layout.name == "Money") { moneyLayout = layout; break; }
            }

            Image tileImage = null;
            Image background = null;
            foreach (var image in rightPerson.GetComponentsInChildren<Image>(true))
            {
                if (tileImage == null && image.name == "Background Tile") tileImage = image;
                if (background == null && image.name == "Background") background = image;
            }

            var tileTransform = rightPerson.transform.Find("Background Tile");

            if (money == null || moneyLayout == null || tileImage == null || tileTransform == null || tileRect == null || background == null)
            {
                TraderScrolling.LogSource.LogWarning("Player card: expected UI elements not found, skipping.");
                return;
            }

            // Adjusts Money position
            money.anchoredPosition = new Vector2(money.anchoredPosition.x + 60f, money.anchoredPosition.y);

            // Change spacing
            moneyLayout.spacing = 10;

            // Make tile simple
            tileImage.type = Image.Type.Simple;
            tileTransform.gameObject.SetActive(true);
            tileRect.sizeDelta = new Vector2(500f, 0);

            // Change Colour alpha to max for background
            background.color = new Color(0, 0, 0, 1);

            _appliedToInstanceId = id;
        }
    }
}
