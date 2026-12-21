using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatureGenerator : MonoBehaviour
{
    public int randomSeed = 123456;
    public bool generateOnStart = true;

    public float spacing = 5f;
    public int creatureCount = 5;

    public Material bodyMaterial;

    private List<GameObject> currentCreatures = new List<GameObject>();

    void Start()
    {
        spacing = 15f;
        if (generateOnStart)
        {
            GenerateCreatures();
        }
    }

    public void GenerateCreatures()
    {
        for (int i = currentCreatures.Count - 1; i >= 0; i--)
        {
            var creature = currentCreatures[i];
            // so that the creatures dont overlap
            if (creature != null)
            {
                DestroyImmediate(currentCreatures[i]);
            }
        }
        // clearing current creatures
        currentCreatures.Clear();

        Random.InitState(randomSeed);

        // generating the creatures
        for (int i = 0; i < creatureCount; i++)
        {
            int creatureSeed = Random.Range(0, int.MaxValue);

            GameObject creature = new GameObject($"creature_{i}");
            creature.transform.SetParent(transform);

            // positioning creatures
            creature.transform.localPosition = new Vector3(i * spacing, 0, 0);
            creature.transform.localRotation = Quaternion.identity;

            CreatureBuilder builder = creature.AddComponent<CreatureBuilder>();
            builder.bodyMaterial = bodyMaterial;
            builder.creatureSeed = creatureSeed;

            builder.GenerateCreature();

            currentCreatures.Add(creature);
        }
    }

    void OnValidate()
    {
        if (Application.isPlaying)
        {
            //GenerateCreatures();
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    GenerateCreatures();
                }
            };
        }
    }
}