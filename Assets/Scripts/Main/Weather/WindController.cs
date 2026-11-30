using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WindController : MonoBehaviour
{
    [SerializeField] private float _windForce = 1;
    [SerializeField] private Vector2 _windDirection = new(.5f, 0f);

    [SerializeField] private Shader[] _shadersWithWind;

    private List<Material> _windMaterials = new();

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        var renderers = FindObjectsByType<Renderer>(FindObjectsInactive.Exclude);
        var terrain = FindAnyObjectByType<Terrain>();

        var treeMaterials = new HashSet<Material>();
        var grassMaterials = new HashSet<Material>();

        if(terrain != null)
        {
            var terrainData = terrain.terrainData;
            if (terrainData != null)
            {
                foreach (var proto in terrainData.detailPrototypes)
                {
                    if (proto.prototype != null)
                    {
                        Renderer[] grassRenderers = proto.prototype.GetComponentsInChildren<Renderer>();
                        foreach (var r in grassRenderers)
                        {
                            foreach (var mat in r.sharedMaterials)
                            {
                                if (mat == null) continue;
                                if (_shadersWithWind.Contains(mat.shader))
                                {
                                    grassMaterials.Add(mat);
                                }
                            }
                        }
                    }
                }

                foreach (var proto in terrainData.treePrototypes)
                {
                    if (proto.prefab == null) continue;

                    Renderer[] treeRenderers = proto.prefab.GetComponentsInChildren<Renderer>();
                    foreach (var r in treeRenderers)
                    {
                        foreach (var mat in r.sharedMaterials)
                        {
                            if (mat == null) continue;
                            if (_shadersWithWind.Contains(mat.shader)) treeMaterials.Add(mat);
                        }
                    }
                }
            }
        }


        var windMaterials = renderers
            .SelectMany(r => r.materials)
            .Where(mat => mat != null && _shadersWithWind.Contains(mat.shader))
            .ToArray();

        _windMaterials.AddRange(windMaterials);
        _windMaterials.AddRange(grassMaterials);
        _windMaterials.AddRange(treeMaterials);

        UpdateMaterials();
    }

    public void SetDirection(Vector2 direction)
    {
        _windDirection = direction;

        UpdateMaterials();
    }

    public void SetWindForce(float force)
    {
        _windForce = force;

        UpdateMaterials();
    }

    private void UpdateMaterials()
    {
        foreach(var mat in _windMaterials)
        {
            mat.SetVector("_WindDirection", _windDirection);
            mat.SetFloat("_WindNoiseSpeed", _windForce);
        }
    }
}
