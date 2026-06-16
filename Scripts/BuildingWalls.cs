using UnityEngine;

public class BuildingWalls : MonoBehaviour
{
    void Awake()
    {
        foreach (string nm in new[]{"Corpus_1","Corpus_2","Corpus_3","Corpus_4","Corpus_5","Corpus_6","Corpus_7","Corpus_8","Corpus_9","Corpus_10","Corpus_12","Corpus_16","Corpus_8_Final","Garden"})
        {
            var o = GameObject.Find(nm);
            if (o == null) continue;
            var c3 = o.GetComponent<BoxCollider>();
            if (c3 != null) Destroy(c3);
            var c2 = o.GetComponent<BoxCollider2D>();
            if (c2 != null) { c2.isTrigger = false; if (c2.size.x < 1f) { var s = o.GetComponent<SpriteRenderer>(); if (s != null && s.sprite != null) c2.size = s.sprite.bounds.size * 0.9f; } }
            var rb = o.GetComponent<Rigidbody2D>();
            if (rb == null) { rb = o.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Static; }
            else rb.bodyType = RigidbodyType2D.Static;
        }
        Destroy(this);
    }
}
