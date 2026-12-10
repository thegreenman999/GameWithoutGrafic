using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

public class MapImageCreator : MonoBehaviour {

    private Camera camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        camera = GetComponent<Camera>();
    }

    public Texture2D renderMap() {
        print("rendering image");

        // The Render Texture in RenderTexture.active is the one
        // that will be read by ReadPixels.
        var currentRT = RenderTexture.active;
        RenderTexture.active = camera.targetTexture;

        RenderTexture render = RenderTexture.active;

        camera.Render();

        Texture2D image = new Texture2D(render.width, render.height, render.graphicsFormat, TextureCreationFlags.None);

        image.ReadPixels(new Rect(0, 0, camera.targetTexture.width, camera.targetTexture.height), 0, 0);
        image.Apply();

        print("Rended image");

        // Replace the original active Render Texture.
        RenderTexture.active = currentRT;
        return image;
    }

}
