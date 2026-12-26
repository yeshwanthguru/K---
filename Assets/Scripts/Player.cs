using UnityEngine;

// A visible kabaddi player: a capsule that turns grey and lies down when tagged out.
public class Player
{
    static readonly Vector3 Scale = new Vector3(0.6f, 0.9f, 0.6f);

    readonly GameObject body;
    readonly Color baseColor;

    public bool Out { get; private set; }
    public float X => body.transform.position.x;
    public float Z => body.transform.position.z;

    public Vector3 Position
    {
        get => body.transform.position;
        set => body.transform.position = new Vector3(value.x, Out ? 0.3f : 0.9f, value.z);
    }

    public Player(string name, Color color)
    {
        baseColor = color;
        body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = name;
        Object.Destroy(body.GetComponent<Collider>());
        Reset(Vector3.zero);
    }

    public void Reset(Vector3 pos)
    {
        Out = false;
        body.transform.rotation = Quaternion.identity;
        body.transform.localScale = Scale;
        Paint(body, baseColor);
        Position = pos;
    }

    public void MarkOut()
    {
        Out = true;
        body.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        Paint(body, Color.gray);
        Position = body.transform.position;
    }

    // Tints the body, for example to show a tired defender. Tagged-out players stay grey.
    public void Tint(Color c)
    {
        if (!Out) Paint(body, c);
    }

    public void Destroy()
    {
        Object.Destroy(body);
    }

    // Sets the colour in a way that works with built-in and URP materials.
    public static void Paint(GameObject g, Color c)
    {
        Material m = g.GetComponent<Renderer>().material;
        m.color = c;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
    }
}
