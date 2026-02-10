using NUnit.Framework;
using UnityEngine;

public class HealthTests
{
    [Test]
    public void TakeDamage_DecreasesHealth()
    {
        var go = new GameObject("test");
        var health = go.AddComponent<Health>();

        float before = health.CurrentHp;
        health.TakeDamage(10f);
        float after = health.CurrentHp;

        Object.DestroyImmediate(go);

        Assert.Less(after, before);
    }
}
