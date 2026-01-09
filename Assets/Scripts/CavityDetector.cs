using UnityEngine;
using Unity.Barracuda;
using UnityEngine.UI;
using System.Collections;

public class CavityDetector : MonoBehaviour
{
    [Header("Model and UI Elements")]
    public NNModel modelAsset;
    public RawImage inputImageDisplay;
    public RawImage outputImageDisplay;
    public GameObject loadingSpinner;
    public Text resultText;

    [Header("UI Panels")]
    public GameObject homePanel;
    public GameObject resultPanel;

    private Model model;
    private IWorker worker;

    void Start()
    {
        Debug.Log("✅ CavityDetector initialized.");

        model = ModelLoader.Load(modelAsset);
        worker = WorkerFactory.CreateWorker(WorkerFactory.Type.Auto, model);

    /*
    #if UNITY_EDITOR
            // For test only in Editor
            Texture2D testImg = Resources.Load<Texture2D>("test_tooth");
            if (testImg != null)
            {
                Debug.Log("🧪 Test image loaded. Running model.");
                RunModel(testImg);
            }
            else
            {
                Debug.LogWarning("🧪 Test image not found.");
            }
    #endif
    */

        homePanel.SetActive(true);
        resultPanel.SetActive(false);
    }

    public void RunModel(Texture2D image)
    {
        if (image == null)
        {
            Debug.LogError("❌ Provided image is null. Skipping model run.");
            return;
        }

        Debug.Log("🚀 RunModel() called");

        // Switch panels
        homePanel.SetActive(false);
        resultPanel.SetActive(true);

        Debug.Log("🧭 homePanel active: " + homePanel.activeSelf);
        Debug.Log("🧭 resultPanel active: " + resultPanel.activeSelf);

        // Update input image display
        inputImageDisplay.texture = image;

        // Show loading
        loadingSpinner.SetActive(true);
        resultText.text = "";

        // Run model
        StartCoroutine(RunModelAsync(image));
    }

    private IEnumerator RunModelAsync(Texture2D image)
    {
        yield return null;
        Debug.Log("⏳ Running model...");

        Texture2D resized = ResizeTexture(image, 512, 512);
        Tensor input = new Tensor(resized, channels: 3);

        worker.Execute(input);
        Tensor output = worker.PeekOutput();

        Debug.Log("🧠 Inference done. Output shape: " + output.shape);
        Debug.Log("🌟 Center pixel value (cavity): " + output[0, 256, 256, 1]);

        // Mask texture
        Texture2D resultTex = TensorToTexture(output, 512, 512);
        outputImageDisplay.texture = resultTex;
        outputImageDisplay.color = Color.white;

        // Result label
        string diagnosis = ClassifyFromSegmentation(output);
        resultText.text = diagnosis;
        Debug.Log("📋 Diagnosis: " + diagnosis);

        input.Dispose();
        output.Dispose();
        loadingSpinner.SetActive(false);
    }

    public void BackToHome()
    {
        Debug.Log("🔙 BackToHome called.");

        StopAllCoroutines();

        resultPanel.SetActive(false);
        homePanel.SetActive(true);

        resultText.text = "";
        inputImageDisplay.texture = null;
        outputImageDisplay.texture = null;
        loadingSpinner.SetActive(false);
    }

    Texture2D ResizeTexture(Texture2D source, int width, int height)
    {
        RenderTexture rt = new RenderTexture(width, height, 24);
        Graphics.Blit(source, rt);
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(width, height);
        tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        tex.Apply();
        return tex;
    }

    Texture2D TensorToTexture(Tensor tensor, int width, int height)
    {
        Texture2D tex = new Texture2D(width, height);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float val = Mathf.Clamp01(tensor[0, y, x, 1]); // red channel
                tex.SetPixel(x, y, new Color(val, 0f, 0f));
            }
        }
        tex.Apply();
        return tex;
    }

    string ClassifyFromSegmentation(Tensor output)
    {
        for (int y = 0; y < output.height; y++)
        {
            for (int x = 0; x < output.width; x++)
            {
                float cavityScore = output[0, y, x, 1];
                if (cavityScore > 0.5f)
                {
                    Debug.Log("🦷 Cavity pixel found at: (" + x + ", " + y + ")");
                    return "Cavity Detected";
                }
            }
        }

        Debug.Log("✅ No cavity pixels found in the mask.");
        return "No Cavity Detected";
    }


    void OnDestroy()
    {
        worker?.Dispose();
    }
}
