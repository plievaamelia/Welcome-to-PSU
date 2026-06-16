using UnityEngine;
using System.Collections.Generic;

public class BuildingCollisionFix : MonoBehaviour
{
    private static readonly HashSet<string> buildingNames = new HashSet<string>
    {
        "Corpus_1", "Corpus_2", "Corpus_3", "Corpus_4", "Corpus_5",
        "Corpus_6", "Corpus_7", "Corpus_8", "Corpus_9", "Corpus_10",
        "Corpus_12", "Corpus_16", "Corpus_8_Final", "Garden"
    };

    void Awake()
    {
        int n = 0;
        var all = FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        foreach (var o in all)
        {
            if (!buildingNames.Contains(o.name)) continue;

            var col3d = o.GetComponent<BoxCollider>();
            if (col3d != null) Destroy(col3d);

            var col2d = o.GetComponent<BoxCollider2D>();
            if (col2d == null) col2d = o.AddComponent<BoxCollider2D>();
            col2d.isTrigger = false;

            SpriteRenderer sr = o.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null && col2d.size.magnitude < 1f)
                col2d.size = sr.sprite.bounds.size;

            var rb = o.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = o.AddComponent<Rigidbody2D>();
                rb.bodyType = RigidbodyType2D.Static;
                rb.simulated = true;
            }
            else rb.bodyType = RigidbodyType2D.Static;
            n++;
        }

        Debug.Log("[BuildingFix] Fixed " + n + " buildings");
        Destroy(this);
    }
}
