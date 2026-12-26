using System.Collections.Generic;
using UnityEngine;

// Confetti for a cup win: small coloured cubes that fall away. Cubes are reused from a pool instead of being rebuilt each time.
public static class Confetti
{
    class Piece { public GameObject go; public Transform t; public Vector3 vel; public float life; }
    static readonly List<Piece> active = new List<Piece>();
    static readonly Stack<GameObject> pool = new Stack<GameObject>();

    public static void Burst(Vector3 origin, int count = 90)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject go = pool.Count > 0 ? pool.Pop() : CreateCube();
            go.SetActive(true);
            go.transform.localScale = Vector3.one * Random.Range(0.08f, 0.16f);
            go.transform.position = origin + new Vector3(Random.Range(-3f, 3f), Random.Range(0f, 2f), 0f);
            go.transform.rotation = Quaternion.identity;
            Player.Paint(go, Color.HSVToRGB(Random.value, 0.8f, 1f));
            active.Add(new Piece
            {
                go = go,
                t = go.transform,
                vel = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(2f, 5f), Random.Range(-1.5f, 1.5f)),
                life = Random.Range(2.5f, 4f),
            });
        }
    }

    static GameObject CreateCube()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(go.GetComponent<Collider>());
        return go;
    }

    public static void Tick(float dt)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            Piece p = active[i];
            p.vel.y -= 3f * dt;
            p.t.position += p.vel * dt;
            p.t.Rotate(200f * dt, 120f * dt, 0f);
            p.life -= dt;
            if (p.life <= 0f)
            {
                p.go.SetActive(false);
                pool.Push(p.go);
                active.RemoveAt(i);
            }
        }
    }
}
