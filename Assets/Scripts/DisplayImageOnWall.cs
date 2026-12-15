using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class DisplayImagesOnWall : MonoBehaviour
{
    [SerializeField] private SpriteRenderer wallSpriteRenderer;
    [SerializeField] private string imagesFolderPath;
    [SerializeField] private float disableProbability = .6f;
    [SerializeField] private int maxSize = 750;

    private List<Texture2D> textures = new List<Texture2D>();

    private void Start()
    {
        if(wallSpriteRenderer != null)
            wallSpriteRenderer.gameObject.SetActive(true);        

        LoadTexturesFromFolder();

        if (GameManager.instance.goTuto == 0)
            DisplayRandomImage();
    }

    private void LoadTexturesFromFolder()
    {
        string[] imagePaths = Directory.GetFiles(Application.dataPath + "/" + imagesFolderPath);

        foreach (string imagePath in imagePaths)
        {
            if (IsSupportedImageFormat(imagePath))
            {
                byte[] fileData = File.ReadAllBytes(imagePath);
                Texture2D texture = new Texture2D(2, 2);
                texture.LoadImage(fileData);
                textures.Add(texture);
            }
        }
    }

    private bool IsSupportedImageFormat(string path)
    {
        string extension = Path.GetExtension(path).ToLower();
        return extension == ".png" || extension == ".jpg" ||  extension == ".jpeg" || extension == ".bmp";
    }

    private void DisplayRandomImage()
    {
        if (textures.Count == 0)
        {
            Debug.LogWarning("No images found in the folder.");
            return;
        }

        Texture2D randomTexture = textures[Random.Range(0, textures.Count)];

        if (randomTexture.width > maxSize)
        {
            float scaleRatio = (float)maxSize / randomTexture.width;
            int newWidth = Mathf.RoundToInt(randomTexture.width * scaleRatio);
            int newHeight = Mathf.RoundToInt(randomTexture.height * scaleRatio);

            // Créer une nouvelle texture de destination avec la taille correcte
            Texture2D downscaledTexture = new Texture2D(newWidth, newHeight);

            // Copier la texture source dans la texture de destination
            for (int y = 0; y < newHeight; y++)
            {
                for (int x = 0; x < newWidth; x++)
                {
                    downscaledTexture.SetPixel(x, y, randomTexture.GetPixelBilinear((float)x / newWidth, (float)y / newHeight));
                }
            }

            // Appliquer les modifications
            downscaledTexture.Apply();

            // Utiliser la texture de destination downscalée
            randomTexture = downscaledTexture;
        }

        Sprite sprite = Sprite.Create(randomTexture, new Rect(0, 0, randomTexture.width, randomTexture.height), new Vector2(0.5f, 0.5f), 100f);
        wallSpriteRenderer.sprite = sprite;

        wallSpriteRenderer.transform.localScale = new Vector3(1f, 1f, 1f);

        if (Random.value < disableProbability)
        {
            wallSpriteRenderer.gameObject.SetActive(false);
        }
    }
}