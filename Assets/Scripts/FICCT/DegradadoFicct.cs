using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public sealed class DegradadoFicct : BaseMeshEffect
{
    public Color izquierda = Color.white;
    public Color derecha = Color.white;

    public void Cambiar(Color a, Color b)
    {
        izquierda = a;
        derecha = b;
        graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vertices)
    {
        if (!IsActive() || vertices.currentVertCount == 0) return;
        Rect rect = graphic.rectTransform.rect;
        UIVertex vertice = default;
        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            vertices.PopulateUIVertex(ref vertice, i);
            float posicion = Mathf.InverseLerp(rect.xMin, rect.xMax, vertice.position.x);
            Color color = Color.Lerp(izquierda, derecha, posicion);
            color.a *= ((Color)vertice.color).a;
            vertice.color = color;
            vertices.SetUIVertex(vertice, i);
        }
    }
}
