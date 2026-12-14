
using UnityEngine;
using System.Collections;

public class BoardSetup : MonoBehaviour
{
    private const int Columns = 7;
    private const int Rows = 6;

    private const float CellSize = 0.9f;
    private const float Spacing = 0.35f;

    private Sprite circleSprite;
    private Sprite squareSprite;

    void Start()
    {
        CreateSprites();
        CreateBoard();
    }

    void CreateSprites()
    {
        // Create a white square sprite.
        Texture2D squareTexture = new Texture2D(1, 1);
        squareTexture.SetPixel(0, 0, Color.white);
        squareTexture.Apply();

        squareSprite = Sprite.Create(
            squareTexture,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f)
        );

        // Create a circular sprite.
        int textureSize = 128;
        Texture2D circleTexture = new Texture2D(textureSize, textureSize);

        for (int x = 0; x < textureSize; x++)
        {
            for (int y = 0; y < textureSize; y++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    new Vector2(textureSize / 2f, textureSize / 2f)
                );

                Color pixel = distance < textureSize / 2f
                    ? Color.white
                    : Color.clear;

                circleTexture.SetPixel(x, y, pixel);
            }
        }

        circleTexture.Apply();

        circleSprite = Sprite.Create(
            circleTexture,
            new Rect(0, 0, textureSize, textureSize),
            new Vector2(0.5f, 0.5f)
        );
    }

    void CreateBoard()
    {
        float totalWidth = Columns * CellSize + (Columns - 1) * Spacing;

        float totalHeight = Rows * CellSize + (Rows - 1) * Spacing;

        // Create the blue board background.
        GameObject board = new GameObject("Board");
        SpriteRenderer boardRenderer = board.AddComponent<SpriteRenderer>();

        boardRenderer.sprite = squareSprite;
        boardRenderer.color = new Color(0.05f, 0.25f, 0.8f);

        board.transform.position = Vector3.zero;
        board.transform.localScale = new Vector3(totalWidth + 0.3f, totalHeight + 0.3f, 1);

        // Create the 42 empty slots.
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                float x = col * (CellSize + Spacing) - totalWidth / 2f + CellSize / 2f;

                float y = row * (CellSize + Spacing) - totalHeight / 2f + CellSize / 2f;

                GameObject slot = new GameObject(  "Slot_" + col + "_" + row );

                SpriteRenderer renderer = slot.AddComponent<SpriteRenderer>();

                renderer.sprite = circleSprite;
                renderer.color = new Color(0.28f, 0.12f, 0.05f);

                CircleCollider2D collider = slot.AddComponent<CircleCollider2D>();

                slot.transform.position = new Vector3(x, y, -0.1f);

                slot.transform.localScale = new Vector3(CellSize, CellSize, 1);
            }
        }

    }
}
