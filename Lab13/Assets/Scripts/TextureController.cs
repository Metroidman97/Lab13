#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class TextureController : MonoBehaviour
{
    public MeshRenderer meshRenderer;

    public TextureManager textureManager;

    [ImagePicker(images = new string[] { "image1", "image2", "image3"})]
    public string image;


    public int GetImageID(string image)
    {
        switch (image)
        {
            case "image1":
                return 0;
            case "image2":
                return 1;
            case "image3":
                return 2;
            default:
                Debug.Log("Invald image name");
                return 0;   // Default to image 1 if no image is selected
        }
    }

    public void OnTextureLoaded(Texture2D texture)
    {
        if (meshRenderer != null && texture != null)
        {
            meshRenderer.sharedMaterial.mainTexture = texture;
        }
    }

    public void LoadTexture(int imageID)
    {
        StartCoroutine(textureManager.GetWebImage(OnTextureLoaded, imageID));
    }
}

public class ImagePickerAttribute : PropertyAttribute
{
    public string[] images;
}

#if UNITY_EDITOR
[CustomEditor(typeof(TextureController))]
public class TextureControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var t = target as TextureController;
        base.OnInspectorGUI();

        if (GUILayout.Button("Change Billboard Texture"))
        {
            t.LoadTexture(t.GetImageID(t.image));
        }
    }
}

[CustomPropertyDrawer(typeof(ImagePickerAttribute))]
public class ImagePickerAttributeDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var attr = (ImagePickerAttribute)attribute;

        EditorGUI.BeginProperty(position, label, property);

        var propertyRect = new Rect(position.x, position.y, position.width - 20, position.height);
        var dropdownButtonRect = new Rect(propertyRect.xMax, position.y, 20, position.height);

        EditorGUI.PropertyField(propertyRect, property);

        if (GUI.Button(dropdownButtonRect, "..."))
        {
            var menu = new GenericMenu();
            foreach (var option in attr.images)
            {
                menu.AddItem(new GUIContent(option.ToString()), false, () =>
                {
                    property.stringValue = option.ToString();
                    property.serializedObject.ApplyModifiedProperties();
                });
            }
            menu.ShowAsContext();
        }

        EditorGUI.EndProperty();
    }
}
#endif
