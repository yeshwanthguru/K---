using System.Collections.Generic;
using UnityEngine;

// Confetti for a cup win: small coloured cubes that fall away and are cleared after a few seconds.
public static class Confetti
{
    class Piece { public Transform t; public Vector3 vel; public float life; }
    static readonly List<Piece> pieces = new List<Piece>();

    public static void Burst(Vector3 origin, int count = 90)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.localScale = Vector3.one * Random.Range(0.08f, 0.16f);
            go.transform.position = origin + new Vector3(Random.Range(-3f, 3f), Random.Range(0f, 2f), 0f);
            Player.Paint(go, Color.HSVToRGB(Random.value, 0.8f, 1f));
            pieces.Add(new Piece
            {
                t = go.transform,
                vel = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(2f, 5f), Random.Range(-1.5f, 1.5f)),
                life = Random.Range(2.5f, 4f),
            });
        }
    }

    public static void Tick(float dt)
    {
        for (int i = pieces.Count - 1; i >= 0; i--)
        {
            Piece p = pieces[i];
            p.vel.y -= 3f * dt;
            p.t.position += p.vel * dt;
            p.t.Rotate(200f * dt, 120f * dt, 0f);
            p.life -= dt;
            if (p.life <= 0f)
            {
                Object.Destroy(p.t.gameObject);
                pieces.RemoveAt(i);
            }
        }
    }
}
