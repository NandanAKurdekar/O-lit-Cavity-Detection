using UnityEngine;

public class ImagePicker : MonoBehaviour
{
    public CavityDetector cavityDetector;

    public void PickFromGallery()
    {
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (path == null) return;
            Texture2D tex = NativeGallery.LoadImageAtPath(path, 1024);
            if (tex != null) cavityDetector.RunModel(tex);
        }, "Select a dental image");
    }

    public void TakePhoto()
    {
        NativeCamera.TakePicture((path) =>
        {
            if (path == null) return;
            Texture2D tex = NativeCamera.LoadImageAtPath(path, 1024);
            if (tex != null) cavityDetector.RunModel(tex);
        }, 1024);
    }
}
