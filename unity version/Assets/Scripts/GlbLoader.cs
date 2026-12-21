using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Minimal glTF binary (.glb) loader: bakes node transforms, combines primitives
// by material (few draw calls), keeps named parts separate on request.
// Coordinates converted glTF (x,y,z) -> Unity (x,y,-z).
public static class GlbLoader
{
    public class Result
    {
        public GameObject root;
        public Dictionary<string, List<GameObject>> parts = new Dictionary<string, List<GameObject>>();
        public Bounds bounds;
    }

    [Serializable] class Gltf { public Node[] nodes; public MeshDef[] meshes; public MaterialDef[] materials; public TextureDef[] textures; public ImageDef[] images; public Accessor[] accessors; public BufferView[] bufferViews; public SceneDef[] scenes; public int scene; }
    [Serializable] class SceneDef { public int[] nodes; }
    [Serializable] class Node { public string name; public int mesh = -1; public int[] children; public float[] translation; public float[] rotation; public float[] scale; public float[] matrix; }
    [Serializable] class MeshDef { public string name; public Prim[] primitives; }
    [Serializable] class Prim { public Attr attributes; public int indices = -1; public int material = -1; public int mode = 4; }
    [Serializable] class Attr { public int POSITION = -1; public int NORMAL = -1; public int TEXCOORD_0 = -1; public int COLOR_0 = -1; }
    [Serializable] class MaterialDef { public string name; public Pbr pbrMetallicRoughness; public float[] emissiveFactor; public string alphaMode; public bool doubleSided; }
    [Serializable] class Pbr { public float[] baseColorFactor; public TexRef baseColorTexture; public float metallicFactor = 1f; public float roughnessFactor = 1f; public TexRef metallicRoughnessTexture; }
    [Serializable] class TexRef { public int index; }
    [Serializable] class TextureDef { public int source; }
    [Serializable] class ImageDef { public int bufferView = -1; public string mimeType; public string name; }
    [Serializable] class Accessor { public int bufferView = -1; public int byteOffset; public int componentType; public int count; public string type; }
    [Serializable] class BufferView { public int buffer; public int byteOffset; public int byteLength; public int byteStride; }

    class Bucket
    {
        public List<Vector3> v = new List<Vector3>();
        public List<Vector3> n = new List<Vector3>();
        public List<Vector2> uv = new List<Vector2>();
        public List<Color> col = new List<Color>();
        public List<int> idx = new List<int>();
        public bool hasUv, hasCol, hasNormals;
    }

    static Gltf g;
    static byte[] bin;
    static Dictionary<int, Material> matCache;
    static Dictionary<int, Texture2D> texCache;

    public static Result Load(string resourcePath, Transform parent, Func<string, bool> keepSeparate = null, bool addColliders = false, Func<string, bool> skipNode = null)
    {
        var ta = Resources.Load<TextAsset>(resourcePath);
        if (ta == null) { Debug.LogError("GLB not found: " + resourcePath); return new Result { root = new GameObject("missing") }; }
        return LoadBytes(ta.bytes, parent, keepSeparate, addColliders, skipNode);
    }

    public static Result LoadBytes(byte[] data, Transform parent, Func<string, bool> keepSeparate = null, bool addColliders = false, Func<string, bool> skipNode = null)
    {
        int jsonLen = BitConverter.ToInt32(data, 12);
        string json = Encoding.UTF8.GetString(data, 20, jsonLen);
        g = JsonUtility.FromJson<Gltf>(json);
        int off = 20 + jsonLen;
        bin = null;
        if (off + 8 <= data.Length)
        {
            int binLen = BitConverter.ToInt32(data, off);
            bin = new byte[binLen];
            Array.Copy(data, off + 8, bin, 0, Math.Min(binLen, data.Length - off - 8));
        }
        matCache = new Dictionary<int, Material>();
        texCache = new Dictionary<int, Texture2D>();

        var res = new Result();
        res.root = new GameObject("GLB");
        res.root.transform.SetParent(parent, false);

        var buckets = new Dictionary<int, Bucket>();
        var partBuckets = new Dictionary<string, Dictionary<int, Bucket>>();
        int[] roots = (g.scenes != null && g.scenes.Length > 0) ? g.scenes[Mathf.Clamp(g.scene, 0, g.scenes.Length - 1)].nodes : null;
        if (roots == null) { roots = new int[g.nodes.Length]; for (int i = 0; i < roots.Length; i++) roots[i] = i; }
        foreach (int r in roots) Walk(r, Matrix4x4.identity, buckets, partBuckets, keepSeparate, skipNode);

        bool first = true;
        foreach (var kv in buckets)
        {
            var go = MakeMesh(kv.Value, GetMaterial(kv.Key), res.root.transform, "mesh_" + kv.Key);
            if (go == null) continue;
            if (addColliders) go.AddComponent<MeshCollider>();
            var b = go.GetComponent<MeshFilter>().sharedMesh.bounds;
            if (first) { res.bounds = b; first = false; } else res.bounds.Encapsulate(b);
        }
        foreach (var pk in partBuckets)
        {
            var holder = new GameObject(pk.Key);
            holder.transform.SetParent(res.root.transform, false);
            foreach (var kv in pk.Value)
            {
                var go = MakeMesh(kv.Value, GetMaterial(kv.Key), holder.transform, pk.Key + "_" + kv.Key);
                if (go != null && addColliders) go.AddComponent<MeshCollider>();
            }
            if (!res.parts.ContainsKey(pk.Key)) res.parts[pk.Key] = new List<GameObject>();
            res.parts[pk.Key].Add(holder);
        }
        return res;
    }

    static void Walk(int ni, Matrix4x4 parentM, Dictionary<int, Bucket> buckets, Dictionary<string, Dictionary<int, Bucket>> partBuckets, Func<string, bool> keepSeparate, Func<string, bool> skipNode)
    {
        if (ni < 0 || ni >= g.nodes.Length) return;
        var node = g.nodes[ni];
        string name = node.name ?? "";
        if (skipNode != null && skipNode(name)) return;
        Matrix4x4 local;
        if (node.matrix != null && node.matrix.Length == 16)
        {
            local = new Matrix4x4();
            for (int c = 0; c < 4; c++) for (int r = 0; r < 4; r++) local[r, c] = node.matrix[c * 4 + r];
        }
        else
        {
            Vector3 t = node.translation != null ? new Vector3(node.translation[0], node.translation[1], node.translation[2]) : Vector3.zero;
            Quaternion q = node.rotation != null ? new Quaternion(node.rotation[0], node.rotation[1], node.rotation[2], node.rotation[3]) : Quaternion.identity;
            Vector3 s = node.scale != null ? new Vector3(node.scale[0], node.scale[1], node.scale[2]) : Vector3.one;
            local = Matrix4x4.TRS(t, q, s);
        }
        Matrix4x4 world = parentM * local;
        if (node.mesh >= 0 && node.mesh < g.meshes.Length)
        {
            bool separate = keepSeparate != null && keepSeparate(name);
            Dictionary<int, Bucket> target = buckets;
            if (separate)
            {
                if (!partBuckets.TryGetValue(name, out target)) { target = new Dictionary<int, Bucket>(); partBuckets[name] = target; }
            }
            foreach (var prim in g.meshes[node.mesh].primitives)
            {
                if (prim.mode != 4 && prim.mode != 5 && prim.mode != 6) continue;
                if (!target.TryGetValue(prim.material, out var bucket)) { bucket = new Bucket(); target[prim.material] = bucket; }
                AddPrim(prim, world, bucket);
            }
        }
        if (node.children != null) foreach (int c in node.children) Walk(c, world, buckets, partBuckets, keepSeparate, skipNode);
    }

    static Vector3 Conv(Vector3 v) => new Vector3(v.x, v.y, -v.z);

    static void AddPrim(Prim prim, Matrix4x4 world, Bucket bucket)
    {
        var pos = ReadVec3(prim.attributes.POSITION);
        if (pos == null) return;
        var nor = prim.attributes.NORMAL >= 0 ? ReadVec3(prim.attributes.NORMAL) : null;
        var uv = prim.attributes.TEXCOORD_0 >= 0 ? ReadVec2(prim.attributes.TEXCOORD_0) : null;
        var col = prim.attributes.COLOR_0 >= 0 ? ReadColor(prim.attributes.COLOR_0) : null;
        int baseIdx = bucket.v.Count;
        Matrix4x4 nm = world.inverse.transpose;
        for (int i = 0; i < pos.Length; i++)
        {
            bucket.v.Add(Conv(world.MultiplyPoint3x4(pos[i])));
            Vector3 n = nor != null && i < nor.Length ? nm.MultiplyVector(nor[i]).normalized : Vector3.up;
            bucket.n.Add(Conv(n));
            bucket.uv.Add(uv != null && i < uv.Length ? new Vector2(uv[i].x, 1f - uv[i].y) : Vector2.zero);
            bucket.col.Add(col != null && i < col.Length ? col[i] : Color.white);
        }
        if (uv != null) bucket.hasUv = true;
        if (nor != null) bucket.hasNormals = true;
        if (col != null) bucket.hasCol = true;
        int[] idx;
        if (prim.indices >= 0) idx = ReadIndices(prim.indices);
        else { idx = new int[pos.Length]; for (int i = 0; i < idx.Length; i++) idx[i] = i; }
        if (prim.mode == 4)
        {
            for (int i = 0; i + 2 < idx.Length; i += 3)
            {
                bucket.idx.Add(baseIdx + idx[i]); bucket.idx.Add(baseIdx + idx[i + 2]); bucket.idx.Add(baseIdx + idx[i + 1]);
            }
        }
        else if (prim.mode == 5)
        {
            for (int i = 0; i + 2 < idx.Length; i++)
            {
                if (i % 2 == 0) { bucket.idx.Add(baseIdx + idx[i]); bucket.idx.Add(baseIdx + idx[i + 2]); bucket.idx.Add(baseIdx + idx[i + 1]); }
                else { bucket.idx.Add(baseIdx + idx[i]); bucket.idx.Add(baseIdx + idx[i + 1]); bucket.idx.Add(baseIdx + idx[i + 2]); }
            }
        }
        else if (prim.mode == 6)
        {
            for (int i = 1; i + 1 < idx.Length; i++)
            {
                bucket.idx.Add(baseIdx + idx[0]); bucket.idx.Add(baseIdx + idx[i + 1]); bucket.idx.Add(baseIdx + idx[i]);
            }
        }
    }

    static GameObject MakeMesh(Bucket b, Material mat, Transform parent, string name)
    {
        if (b.v.Count == 0 || b.idx.Count == 0) return null;
        var mesh = new Mesh { name = name };
        mesh.indexFormat = b.v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(b.v);
        mesh.SetNormals(b.n);
        if (b.hasUv) mesh.SetUVs(0, b.uv);
        if (b.hasCol) mesh.SetColors(b.col);
        mesh.SetTriangles(b.idx, 0);
        mesh.RecalculateBounds();
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
        return go;
    }

    static Material GetMaterial(int mi)
    {
        if (matCache.TryGetValue(mi, out var m)) return m;
        var mat = new Material(Shader.Find("Standard"));
        mat.SetFloat("_Glossiness", 0.25f);
        mat.SetFloat("_Metallic", 0.0f);
        if (mi >= 0 && g.materials != null && mi < g.materials.Length)
        {
            var md = g.materials[mi];
            mat.name = md.name ?? ("mat" + mi);
            if (md.pbrMetallicRoughness != null)
            {
                var pbr = md.pbrMetallicRoughness;
                if (pbr.baseColorFactor != null && pbr.baseColorFactor.Length >= 3)
                {
                    float a = pbr.baseColorFactor.Length > 3 ? pbr.baseColorFactor[3] : 1f;
                    mat.color = new Color(pbr.baseColorFactor[0], pbr.baseColorFactor[1], pbr.baseColorFactor[2], a);
                }
                if (pbr.baseColorTexture != null)
                {
                    var tex = GetTexture(pbr.baseColorTexture.index);
                    if (tex != null) mat.mainTexture = tex;
                }
                mat.SetFloat("_Glossiness", Mathf.Clamp01(1f - pbr.roughnessFactor) * 0.7f);
                mat.SetFloat("_Metallic", Mathf.Clamp01(pbr.metallicFactor) * 0.6f);
            }
            if (md.emissiveFactor != null && md.emissiveFactor.Length >= 3)
            {
                var e = new Color(md.emissiveFactor[0], md.emissiveFactor[1], md.emissiveFactor[2]);
                if (e.maxColorComponent > 0.01f) { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", e * 1.6f); }
            }
            // jemná vlastní svítivost, aby stěny nebyly černé (mapy nemají normály)
            mat.EnableKeyword("_EMISSION");
            var ec = mat.GetColor("_EmissionColor");
            if (ec.maxColorComponent <= 0.01f)
            {
                mat.SetColor("_EmissionColor", new Color(mat.color.r, mat.color.g, mat.color.b) * 0.18f);
                if (mat.mainTexture != null) mat.SetTexture("_EmissionMap", mat.mainTexture);
            }
            if (md.alphaMode == "BLEND" || mat.color.a < 0.99f)
            {
                mat.SetFloat("_Mode", 3);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.renderQueue = 3000;
            }
            else if (md.alphaMode == "MASK")
            {
                mat.SetFloat("_Mode", 1);
                mat.EnableKeyword("_ALPHATEST_ON");
                mat.SetFloat("_Cutoff", 0.4f);
                mat.renderQueue = 2450;
            }
            mat.SetInt("_Cull", 0); // double-sided: map walls are single planes
        }
        matCache[mi] = mat;
        return mat;
    }

    static Texture2D GetTexture(int ti)
    {
        if (texCache.TryGetValue(ti, out var t)) return t;
        Texture2D tex = null;
        if (g.textures != null && ti >= 0 && ti < g.textures.Length && g.images != null)
        {
            int si = g.textures[ti].source;
            if (si >= 0 && si < g.images.Length && g.images[si].bufferView >= 0 && bin != null)
            {
                var bv = g.bufferViews[g.images[si].bufferView];
                var bytes = new byte[bv.byteLength];
                Array.Copy(bin, bv.byteOffset, bytes, 0, bv.byteLength);
                tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                tex.LoadImage(bytes);
                tex.wrapMode = TextureWrapMode.Repeat;
                tex.anisoLevel = 4;
            }
        }
        texCache[ti] = tex;
        return tex;
    }

    static int CompSize(int ct) => ct == 5120 || ct == 5121 ? 1 : ct == 5122 || ct == 5123 ? 2 : 4;
    static int TypeCount(string t) => t == "SCALAR" ? 1 : t == "VEC2" ? 2 : t == "VEC3" ? 3 : t == "VEC4" ? 4 : 1;

    static float ReadFloat(Accessor a, int elem, int comp)
    {
        var bv = g.bufferViews[a.bufferView];
        int stride = bv.byteStride > 0 ? bv.byteStride : CompSize(a.componentType) * TypeCount(a.type);
        int off = bv.byteOffset + a.byteOffset + elem * stride + comp * CompSize(a.componentType);
        switch (a.componentType)
        {
            case 5126: return BitConverter.ToSingle(bin, off);
            case 5123: return BitConverter.ToUInt16(bin, off) / 65535f;
            case 5125: return BitConverter.ToUInt32(bin, off) / 4294967295f;
            case 5121: return bin[off] / 255f;
            case 5122: return BitConverter.ToInt16(bin, off) / 32767f;
            case 5120: return (sbyte)bin[off] / 127f;
            default: return 0;
        }
    }

    static Vector3[] ReadVec3(int ai)
    {
        if (ai < 0 || bin == null) return null;
        var a = g.accessors[ai];
        var r = new Vector3[a.count];
        for (int i = 0; i < a.count; i++) r[i] = new Vector3(ReadFloat(a, i, 0), ReadFloat(a, i, 1), ReadFloat(a, i, 2));
        return r;
    }
    static Vector2[] ReadVec2(int ai)
    {
        var a = g.accessors[ai];
        var r = new Vector2[a.count];
        for (int i = 0; i < a.count; i++) r[i] = new Vector2(ReadFloat(a, i, 0), ReadFloat(a, i, 1));
        return r;
    }
    static Color[] ReadColor(int ai)
    {
        var a = g.accessors[ai];
        int n = TypeCount(a.type);
        var r = new Color[a.count];
        for (int i = 0; i < a.count; i++) r[i] = new Color(ReadFloat(a, i, 0), ReadFloat(a, i, 1), ReadFloat(a, i, 2), n > 3 ? ReadFloat(a, i, 3) : 1f);
        return r;
    }
    static int[] ReadIndices(int ai)
    {
        var a = g.accessors[ai];
        var bv = g.bufferViews[a.bufferView];
        int stride = bv.byteStride > 0 ? bv.byteStride : CompSize(a.componentType);
        var r = new int[a.count];
        for (int i = 0; i < a.count; i++)
        {
            int off = bv.byteOffset + a.byteOffset + i * stride;
            r[i] = a.componentType == 5125 ? (int)BitConverter.ToUInt32(bin, off) : a.componentType == 5123 ? BitConverter.ToUInt16(bin, off) : bin[off];
        }
        return r;
    }
}
