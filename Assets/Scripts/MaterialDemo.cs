using UnityEngine;

/// <summary>
/// 演示材质Material的使用
/// </summary>
public class MaterialDemo : MonoBehaviour
{
    public Color targetColor = Color.red;

    void Start()
    {
        // 获取Renderer组件
        Renderer rend = GetComponent<Renderer>();

        // 获取材质
        Material mat = rend.material;

        // 修改颜色
        mat.color = targetColor;

        // 修改主纹理
        // mat.mainTexture = texture;

        // 修改Shader
        // mat.shader = Shader.Find("Standard");

        // 启用/禁用关键字
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", Color.green);

        // 透明度
        mat.SetFloat("_Mode", 3); // 3 = Transparent
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;
    }
}
