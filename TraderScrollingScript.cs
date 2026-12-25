using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace TraderScrolling
{
    // Was a MonoBehaviour (logic in Awake). Under IL2CPP a custom MonoBehaviour must be registered
    // with ClassInjector, so this is now a plain static class called from the patch postfix.
    public static class TraderScrollingScript
    {
        private static ScrollRect _referenceScrollRect;

        public static void Apply()
        {
            var traderCards = GameObject.Find("TraderCards");
            if (traderCards == null)
            {
                return;
            }

            // Already applied to this UI instance
            if (traderCards.GetComponent<ScrollRect>() != null)
            {
                return;
            }

            var countCards = traderCards.transform.childCount;
            if (countCards <= 9)
            {
                // If you have default amount of traders or less dont do anything.
                return;
            }

            var menuUI = Comfort.Common.Singleton<MenuUI>.Instance.gameObject;
            RectTransform container = null;
            foreach (var rect in menuUI.GetComponentsInChildren<RectTransform>(true))
            {
                if (rect.name == "Container")
                {
                    container = rect;
                    break;
                }
            }

            if (container == null)
            {
                TraderScrolling.LogSource.LogWarning("Trader scrolling: 'Container' not found, skipping.");
                return;
            }

            var scrollrect = traderCards.AddComponent<ScrollRect>();
            var traderCardsRect = traderCards.GetComponent<RectTransform>();
            var containerRect = container.GetComponent<RectTransform>();

            var count = countCards - 9;

            // extra traders
            var newAnchorMin = 0.595f + (-0.065f * count);

            traderCardsRect.anchorMin = new Vector2(newAnchorMin, 1f);
            traderCardsRect.anchorMax = new Vector2(1f, 1f);
            containerRect.anchorMax = new Vector2(1f, 1f);
            containerRect.anchorMin = new Vector2(0.01f, 0f);
            scrollrect.content = traderCardsRect;
            scrollrect.vertical = false;
            scrollrect.movementType = ScrollRect.MovementType.Elastic;
            scrollrect.viewport = containerRect;
            scrollrect.scrollSensitivity = TraderScrolling.ScrollWheelSpeed.Value;
            _referenceScrollRect = scrollrect;
        }

        public static void AdjustScrollSpeed()
        {
            if (_referenceScrollRect == null)
                return;

            _referenceScrollRect.scrollSensitivity = TraderScrolling.ScrollWheelSpeed.Value;
        }
    }
}
