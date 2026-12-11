using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

public class MapImageCreator : MonoBehaviour {

    private Camera camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        camera = GetComponent<Camera>();
    }

    // Funktion gotten from unity docs
    public Texture2D renderMap() {
        print("rendering image");

        // The Render Texture in RenderTexture.active is the one
        // that will be read by ReadPixels.
        var currentRT = RenderTexture.active;
        RenderTexture.active = camera.targetTexture;

        RenderTexture render = RenderTexture.active;

        // Renders camera
        camera.Render();

        // create a image withe the render textures size
        Texture2D image = new Texture2D(render.width, render.height, render.graphicsFormat, TextureCreationFlags.None);
        
        // Reads the pixels from the render texture
        image.ReadPixels(new Rect(0, 0, camera.targetTexture.width, camera.targetTexture.height), 0, 0);
        image.Apply();

        print("Rended image");

        // Replace the original active Render Texture.
        RenderTexture.active = currentRT;
        return image;
    }

}
