using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class LevelMapProgressController : MonoBehaviour
{
    private static readonly Color LockedTint = new Color(0.48f, 0.41f, 0.41f, 1f);
    private static readonly Color UnearnedStarTint = new Color(0.36f, 0.29f, 0.40f, 0.66f);
    private const string Level1CompletedKey = "Level1.Completed";
    private const string ProfessorReachedLevel2Key = "LevelMap.ProfessorAtLevel2";

    private Sprite _starSprite;
    private Sprite _professorSprite;

    public static bool IsLevel1Complete()
    {
        return PlayerPrefs.GetInt(Level1CompletedKey,
            PlayerPrefs.HasKey("Level1.BestScore") ? 1 : 0) == 1;
    }

    public static bool IsLevel2Unlocked()
    {
        return IsLevel1Complete() && PlayerPrefs.GetInt("Level1.BestStars", 0) > 0;
    }

    public void Initialize(Sprite starSprite, Sprite professorSprite)
    {
        _starSprite = starSprite;
        _professorSprite = professorSprite;

        Transform level1 = FindNode("Level1Button");
        Transform level2 = FindNode("Level2Button");
        Transform level3 = FindNode("level3");
        Transform level4 = FindNode("level4");

        bool level2Unlocked = IsLevel2Unlocked();
        SetLevel2Access(level2, level2Unlocked);
        AddCurvedStars(level1, PlayerPrefs.GetInt("Level1.BestStars", 0));
        AddCurvedStars(level2, PlayerPrefs.GetInt("Level2.BestStars", 0));
        AddCurvedStars(level3, PlayerPrefs.GetInt("Level3.BestStars", 0));
        AddCurvedStars(level4, PlayerPrefs.GetInt("Level4.BestStars", 0));

        if (_professorSprite != null && level1 != null && level2 != null)
        {
            RectTransform mapContent = level1.parent as RectTransform;
            if (mapContent != null)
                StartCoroutine(PlaceAndMoveProfessor(mapContent, level1 as RectTransform,
                    level2 as RectTransform, level2Unlocked));
        }
    }

    private static Transform FindNode(string objectName)
    {
        GameObject node = GameObject.Find(objectName);
        return node != null ? node.transform : null;
    }

    private static void SetLevel2Access(Transform node, bool unlocked)
    {
        if (node == null)
            return;

        Button button = node.GetComponent<Button>();
        Image image = node.GetComponent<Image>();
        if (button != null)
        {
            button.transition = Selectable.Transition.None;
            button.interactable = unlocked;
        }
        if (image != null)
            image.color = unlocked ? Color.white : LockedTint;
    }

    private void AddCurvedStars(Transform node, int earnedCount)
    {
        if (node == null || _starSprite == null)
            return;

        earnedCount = Mathf.Clamp(earnedCount, 0, 3);
        Transform row = node.Find("ProgressStars");
        if (row == null)
        {
            GameObject rowObject = new GameObject("ProgressStars", typeof(RectTransform));
            rowObject.layer = node.gameObject.layer;
            rowObject.transform.SetParent(node, false);
            row = rowObject.transform;
        }

        RectTransform nodeRect = node as RectTransform;
        float radius = nodeRect != null ? nodeRect.rect.width * 0.55f : 95f;
        float starSize = nodeRect != null ? Mathf.Clamp(nodeRect.rect.width * 0.34f, 50f, 64f) : 58f;
        Vector2[] positions = { new Vector2(-68f, 84.5f), new Vector2(2.5f, 110f), new Vector2(71.5f, 81.9f) };
        float[] rotations = { 40.665f, 0f, -40.711f };

        for (int i = 0; i < 3; i++)
        {
            Transform starTransform = row.Find("Star" + (i + 1));
            if (starTransform == null)
            {
                GameObject starObject = new GameObject("Star" + (i + 1), typeof(RectTransform),
                    typeof(CanvasRenderer), typeof(Image));
                starObject.layer = node.gameObject.layer;
                starObject.transform.SetParent(row, false);
                starTransform = starObject.transform;
            }

            RectTransform starRect = starTransform as RectTransform;
            starRect.anchorMin = starRect.anchorMax = new Vector2(0.5f, 0.5f);
            starRect.pivot = new Vector2(0.5f, 0.5f);
            starRect.sizeDelta = new Vector2(starSize, starSize);
            starRect.anchoredPosition = positions[i];
            starRect.localRotation = Quaternion.Euler(0f, 0f, rotations[i]);

            Image starImage = starTransform.GetComponent<Image>();
            starImage.sprite = _starSprite;
            starImage.preserveAspect = true;
            starImage.raycastTarget = false;
            starImage.color = i < earnedCount ? Color.white : UnearnedStarTint;
        }
        row.SetAsLastSibling();
    }

    private IEnumerator PlaceAndMoveProfessor(RectTransform mapContent, RectTransform level1,
        RectTransform level2, bool level2Unlocked)
    {
        Transform existing = mapContent.Find("LevelMapProfessor");
        if (existing == null)
            yield break;

        RectTransform professorRect = existing as RectTransform;
        Image professorImage = existing.GetComponent<Image>();
        if (professorRect == null || professorImage == null)
            yield break;

        if (professorImage.sprite == null)
            professorImage.sprite = _professorSprite;
        professorImage.preserveAspect = true;
        professorImage.raycastTarget = false;

        Vector2 level1Position = professorRect.anchoredPosition;
        Vector2 level2Position = level2.anchoredPosition + new Vector2(145f, -40f);
        bool alreadyMoved = PlayerPrefs.GetInt(ProfessorReachedLevel2Key, 0) == 1;

        if (level2Unlocked && alreadyMoved)
        {
            professorRect.anchoredPosition = level2Position;
            yield break;
        }
        if (!level2Unlocked)
            yield break;

        const float duration = 1.25f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = t * t * (3f - 2f * t);
            Vector2 position = Vector2.Lerp(level1Position, level2Position, eased);
            position.y += Mathf.Sin(t * Mathf.PI) * 18f;
            professorRect.anchoredPosition = position;
            yield return null;
        }

        professorRect.anchoredPosition = level2Position;
        PlayerPrefs.SetInt(ProfessorReachedLevel2Key, 1);
        PlayerPrefs.Save();
    }
}
