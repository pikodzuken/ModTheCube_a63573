using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;

    Material material;
    float alpha;

    void Start()
    {
        transform.position = new Vector3(5.0f, 5.0f, 5.0f);
        transform.localScale = Vector3.one * -0.5f;

        material = Renderer.material;

        Color[] colors = {
        new Color(0.65f, 0.18f, 0.0f, 1f),
        new Color(0.84f, 0.4f, 0.08f, 1f),
        new Color(0.84f, 0.56f, 0.29f, 1f),
        new Color(1f, 1f, 1f, 1f),
        new Color(0.84f, 0.45f, 0.76f, 1f),
        new Color(0.70f, 0.11f, 0.59f, 1f),
        new Color(0.41f, 0.0f, 0.33f, 1f),
        };

        material.color = colors[Random.Range(0, colors.Length)];
    }

    void Update()
    {
        transform.Rotate(0.0f, 100.0f * Time.deltaTime, 0.0f);

        alpha = Mathf.PingPong(Time.time, 1);

        Color c = material.color;
        c.a = alpha;
        material.color = c;
    }
}