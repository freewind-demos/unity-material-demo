# Unity Material Demo

## 简介

演示Unity材质的使用。

## 教程

### 获取材质

```csharp
Renderer rend = GetComponent<Renderer>();
Material mat = rend.material; // 会创建材质副本
Material matShared = rend.sharedMaterial; // 共享材质
```

### 修改属性

```csharp
mat.color = Color.red;
mat.mainTexture = texture;
mat.SetFloat("_Glossiness", 0.5f);
mat.SetColor("_EmissionColor", Color.green);
```
