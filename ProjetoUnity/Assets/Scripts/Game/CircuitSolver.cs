using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using System.Collections;

public class CircuitSolver : MonoBehaviour
{
    [NonSerialized] public static CircuitSolver instance;

    public static Action OnCircuitChanged;
    public static Action OnSimulationUpdated;

    private List<VoltageSource> registredSources = new List<VoltageSource>();
    private List<IElectricalLoad> activeLoads = new List<IElectricalLoad>();

    private HashSet<IElectricalLoad> poweredLoads = new HashSet<IElectricalLoad>();

    [NonSerialized] public float currentA;
    [NonSerialized] public bool shortCircuit, isCircuitClosed;

    public Dictionary<string, float> connectionCurrents = new Dictionary<string, float>();
    public Dictionary<GameObject, float> nodeVoltages = new Dictionary<GameObject, float>();

    [SerializeField] private UnityEngine.UI.Image shortCircuitImage;
    [SerializeField] private FMODUnity.EventReference shortCircuitSound;
    [SerializeField] private float shortCircuitWarningDuration = 3f;

    private bool shortCircuitSoundPlayed = false;
    private Coroutine shortCircuitCoroutine;

    private bool isEvaluating = false;
    private bool pendingReevaluation = false;

    void Awake()
    {
        instance = this;

        if (shortCircuitImage != null) shortCircuitImage.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        OnCircuitChanged += EvaluateCircuit;
    }

    void OnDisable()
    {
        OnCircuitChanged -= EvaluateCircuit;
    }

    public static float Round2(float value)
    {
        return (float)Math.Round(value, 2);
    }

    public static void RegisterSource(VoltageSource newSource)
    {
        if (instance && !instance.registredSources.Contains(newSource))
            instance.registredSources.Add(newSource);
    }

    public static void UnregisterSource(VoltageSource oldSource)
    {
        if (instance)
            instance.registredSources.Remove(oldSource);
    }

    public static void RegisterLoad(IElectricalLoad load)
    {
        if (instance && !instance.activeLoads.Contains(load))
            instance.activeLoads.Add(load);
    }

    public static void UnregisterLoad(IElectricalLoad load)
    {
        if (instance)
            instance.activeLoads.Remove(load);
    }

    public List<VoltageSource> GetConnectedSources()
    {
        List<VoltageSource> validSources = new List<VoltageSource>();

        foreach (var src in registredSources)
        {
            if (src == null || src.nodeA == null || src.nodeB == null)
                continue;

            validSources.Add(src);
        }

        return validSources;
    }

    public void EvaluateCircuit()
    {
        if(isEvaluating)
        {
            pendingReevaluation = true;
            return;
        }

        isEvaluating = true;
        pendingReevaluation = false;

        try
        {
            poweredLoads.Clear();
            connectionCurrents.Clear();
            nodeVoltages.Clear();

            List<VoltageSource> connectedSources = GetConnectedSources();

            if (connectedSources.Count == 0)
            {
                foreach (var load in activeLoads)
                {
                    load.SetPowerState(false);
                }

                isCircuitClosed = false;
                shortCircuit = false;
                currentA = 0;
                shortCircuitSoundPlayed = false;

                OnSimulationUpdated?.Invoke();
                return;
            }

            bool anyShortCircuit = false;
            bool anyPathClosed = false;
            float totalSystemCurrent = 0f;

            if(!ValidateParallelSources(connectedSources)) anyShortCircuit = true;

            List<GameObject> activeNodes = new List<GameObject>(WireManager.allNodes.Values);

            if (activeNodes.Count == 0)
            {
                foreach (var load in activeLoads) load.SetPowerState(false);

                return;
            }

            Dictionary<GameObject, int> nodeToIndex = new Dictionary<GameObject, int>();

            for (int i = 0; i < activeNodes.Count; i++)
            {
                nodeToIndex[activeNodes[i]] = i;
                nodeVoltages[activeNodes[i]] = 0f;
            }

            int n = activeNodes.Count;
            int m = connectedSources.Count;
            int vars = (n - 1) + m;

            double[,] M = new double[vars, vars];
            double[] Z = new double[vars];

            for (int i = 0; i < n - 1; i++) M[i, i] += 1e-5f;

            HashSet<string> addedToMatrix = new HashSet<string>();

            foreach(var kvp in WireManager.globalConnections)
            {
                string connID = kvp.Key;
                GameObject comp = kvp.Value;

                string[] parts = connID.Split('-');
                if (parts.Length < 2) continue;

                WireManager.allNodes.TryGetValue(parts[0], out GameObject nodeA);
                WireManager.allNodes.TryGetValue(parts[1], out GameObject nodeB);

                if (nodeA == null || nodeB == null) continue;

                VoltageSource vs = comp != null ? comp.GetComponent<VoltageSource>() : null;
                if (vs != null) continue;

                IElectricalLoad load = comp != null ? comp.GetComponent<IElectricalLoad>() : null;
                ISwitchControl sw = comp != null ? comp.GetComponent<ISwitchControl>() : null;

                float r = -1f;
                if (load != null) r = load.GetResistance();
                else if (sw != null) r = sw.IsClosed ? 0.001f : -1f;
                else r = 0.001f;

                if (r > -0.05f)
                {
                    r = Mathf.Max(r, 0.001f);

                    double g = 1f / r;

                    int idxA = nodeToIndex[nodeA];
                    int idxB = nodeToIndex[nodeB];

                    if (idxA > 0) M[idxA - 1, idxA - 1] += g;
                    if (idxB > 0) M[idxB - 1, idxB - 1] += g;

                    if (idxA > 0 && idxB > 0)
                    {
                        M[idxA - 1, idxB - 1] -= g;
                        M[idxB - 1, idxA - 1] -= g;
                    }

                    addedToMatrix.Add(connID);
                }
            }

            foreach (var load in activeLoads)
            {
                GameObject nodeA = load.GetNodeA();
                GameObject nodeB = load.GetNodeB();

                if (nodeA == null || nodeB == null) continue;

                string connID = WireManager.GetID(nodeA.name, nodeB.name);
                if (addedToMatrix.Contains(connID)) continue;

                float rawR = load.GetResistance();;
                if(rawR <= 0f) continue;

                float r = Mathf.Max(load.GetResistance(), 0.001f);
                double g = 1f / r;

                if (nodeToIndex.TryGetValue(nodeA, out int idxA) &&
                    nodeToIndex.TryGetValue(nodeB, out int idxB))
                {
                    if (idxA > 0)
                        M[idxA - 1, idxA - 1] += g;

                    if (idxB > 0)
                        M[idxB - 1, idxB - 1] += g;

                    if (idxA > 0 && idxB > 0)
                    {
                        M[idxA - 1, idxB - 1] -= g;
                        M[idxB - 1, idxA - 1] -= g;
                    }
                }
            }

            for (int k = 0; k < m; k++)
            {
                var src = connectedSources[k];

                int idxA = nodeToIndex[src.nodeA];
                int idxB = nodeToIndex[src.nodeB];
                int idx_v = (n - 1) + k;

                if (idxA > 0)
                {
                    M[idxA - 1, idx_v] += 1;
                    M[idx_v, idxA - 1] += 1;
                }

                if (idxB > 0)
                {
                    M[idxB - 1, idx_v] -= 1;
                    M[idx_v, idxB - 1] -= 1;
                }

                M[idx_v, idx_v] -= 1e-4;

                Z[idx_v] = src.voltage;
            }

            double[] X = new double[vars];
            bool solved = SolveLinearSystem(M, Z, out X);

            if (!solved)
            {
                anyShortCircuit = true;
            }
            else
            {
                for (int i = 0; i < n; i++)
                {
                    nodeVoltages[activeNodes[i]] = i == 0 ? 0f : (float)X[i - 1];
                }

                for (int k = 0; k < m; k++)
                {
                    float srcCurrent = (float)X[(n - 1) + k];

                    totalSystemCurrent += Mathf.Abs(srcCurrent);

                    var src = connectedSources[k];
                    string srcID = WireManager.GetID(src.nodeA.name, src.nodeB.name);

                    connectionCurrents[srcID] = Mathf.Abs(srcCurrent);

                    if (Mathf.Abs(srcCurrent) > 100f) anyShortCircuit = true;

                    if (Mathf.Abs(srcCurrent) > 0.01f) anyPathClosed = true;
                }

                HashSet<string> evaluatedConnections = new HashSet<string>();

                foreach (var kvp in WireManager.globalConnections)
                {
                    string connID = kvp.Key;
                    GameObject comp = kvp.Value;

                    string[] parts = connID.Split('-');
                    if (parts.Length < 2) continue;

                    WireManager.allNodes.TryGetValue(parts[0], out GameObject nodeA);
                    WireManager.allNodes.TryGetValue(parts[1], out GameObject nodeB);

                    if (nodeA == null || nodeB == null) continue;

                    VoltageSource vs = comp != null ? comp.GetComponent<VoltageSource>() : null;
                    if (vs != null) continue;

                    float vA = nodeVoltages[nodeA];
                    float vB = nodeVoltages[nodeB];

                    IElectricalLoad load = comp != null ? comp.GetComponent<IElectricalLoad>() : null;
                    ISwitchControl sw = comp != null ? comp.GetComponent<ISwitchControl>() : null;

                    float r = -1f;
                    if (load != null) r = load.GetResistance();
                    else if (sw != null) r = sw.IsClosed ? 0.001f : -1f;
                    else r = 0.001f;

                    if (r > -0.5f)
                    {
                        r = Mathf.Max(r, 0.001f);

                        float currentFlow = Mathf.Abs((vA - vB) / r);

                        connectionCurrents[connID] = currentFlow;

                        if (currentFlow > 100f && load == null) anyShortCircuit = true;

                        if (load != null && !anyShortCircuit)
                        {
                            if (currentFlow > 0.01f)
                            {
                                poweredLoads.Add(load);
                                load.SetPowerState(true);
                                float power = r * Mathf.Pow(currentFlow, 2);

                                load.UpdatePowerValue(Round2(power));
                            }
                        }
                    }

                    evaluatedConnections.Add(connID);
                }

                foreach (var load in activeLoads)
                {
                    GameObject nodeA = load.GetNodeA();
                    GameObject nodeB = load.GetNodeB();

                    if (nodeA == null || nodeB == null) continue;

                    string connID = WireManager.GetID(nodeA.name, nodeB.name);
                    if (evaluatedConnections.Contains(connID)) continue;

                    float rawR = load.GetResistance();
                    if(rawR <= 0f) continue;

                    if (nodeVoltages.TryGetValue(nodeA, out float vA) 
                        && nodeVoltages.TryGetValue(nodeB, out float vB))
                    {
                        float r = Mathf.Max(load.GetResistance(), 0.001f);
                        float currentFlow = Mathf.Abs((vA - vB) / r);

                        if (currentFlow > 100f) anyShortCircuit = true;

                        if (!anyShortCircuit && currentFlow > 0.01f)
                        {
                            poweredLoads.Add(load);
                            load.SetPowerState(true);
                            float power = r * Mathf.Pow(currentFlow, 2);
                            load.UpdatePowerValue(Round2(power));
                        }
                    }
                }
            }

            foreach (var load in activeLoads)
            {
                if (!poweredLoads.Contains(load)) load.SetPowerState(false);
            }

            shortCircuit = anyShortCircuit;
            isCircuitClosed = anyPathClosed && !shortCircuit;
            currentA = shortCircuit ? 0f : Round2(totalSystemCurrent);

            List<string> connKeys = new List<string>(connectionCurrents.Keys);
            foreach (var key in connKeys)
            {
                connectionCurrents[key] = Round2(connectionCurrents[key]);
            }

            List<GameObject> nodeKeys = new List<GameObject>(nodeVoltages.Keys);
            foreach (var key in nodeKeys)
            {
                nodeVoltages[key] = Round2(nodeVoltages[key]);
            }

            if (shortCircuit)
            {
                if (!shortCircuitSoundPlayed)
                {
                    shortCircuitSoundPlayed = true;
                    RuntimeManager.PlayOneShot(shortCircuitSound);

                    if (shortCircuitCoroutine != null) StopCoroutine(shortCircuitCoroutine);

                    shortCircuitCoroutine = StartCoroutine(ShowShortCircuitWarning());
                }
            }
            else
            {
                shortCircuitSoundPlayed = false;
            }

            OnSimulationUpdated?.Invoke();
        }
        finally
        {
            isEvaluating = false;
        }

        if(pendingReevaluation) EvaluateCircuit();
    }

    private bool ValidateParallelSources(List<VoltageSource> sources)
    {
        for(int i = 0; i < sources.Count; i++)
        {
            for(int j = i + 1; j < sources.Count; j++)
            {
                var s1 = sources[i];
                var s2 = sources[j];

                if(s1 == null || s2 == null || s1.nodeA == null || s1.nodeB == null || s2.nodeA == null || s2.nodeB == null)
                {
                    continue;
                }

                bool sameNodesDirect = (s1.nodeA == s2.nodeA && s1.nodeB == s2.nodeB);
                bool sameNodesInverted = (s1.nodeA == s2.nodeB && s1.nodeB == s2.nodeA);

                if(sameNodesDirect)
                {
                    if(Mathf.Abs(s1.voltage - s2.voltage) > 0.01f) return false;
                }
                else if(sameNodesInverted)
                {
                    if(s1.voltage > 0.01f || s2.voltage > 0.01f) return false;
                }
            }
        }
        return true;
    }

    private bool SolveLinearSystem(double[,] A, double[] B, out double[] X)
    {
        int size = B.Length;

        X = new double[size];

        if (size == 0) return true;

        double[,] mat = (double[,])A.Clone();
        double[] b = (double[])B.Clone();

        for (int i = 0; i < size; i++)
        {
            int maxRow = i;

            for (int k = i + 1; k < size; k++)
            {
                if (Math.Abs(mat[k, i]) > Math.Abs(mat[maxRow, i])) maxRow = k;
            }

            if (Math.Abs(mat[maxRow, i]) < 1e-7f) return false;

            for (int k = i; k < size; k++)
            {
                double tmp = mat[maxRow, k];

                mat[maxRow, k] = mat[i, k];
                mat[i, k] = tmp;
            }

            double tmpB = b[maxRow];

            b[maxRow] = b[i];
            b[i] = tmpB;

            for (int k = i + 1; k < size; k++)
            {
                double factor = mat[k, i] / mat[i, i];

                for (int j = i; j < size; j++)
                {
                    mat[k, j] -= factor * mat[i, j];
                }

                b[k] -= factor * b[i];
            }
        }

        for (int i = size - 1; i >= 0; i--)
        {
            double sum = 0f;

            for (int j = i + 1; j < size; j++)
            {
                sum += mat[i, j] * X[j];
            }

            X[i] = (b[i] - sum) / mat[i, i];
        }

        return true;
    }

    private IEnumerator ShowShortCircuitWarning()
    {
        if (shortCircuitImage == null) yield break;

        float elapsedTime = 0f;
        float blinkInterval = 0.4f;
        bool imageVisible = false;

        while (elapsedTime < shortCircuitWarningDuration)
        {
            imageVisible = !imageVisible;
            shortCircuitImage.gameObject.SetActive(imageVisible);

            yield return new WaitForSeconds(blinkInterval);

            elapsedTime += blinkInterval;
        }

        shortCircuitImage.gameObject.SetActive(false);

        shortCircuitCoroutine = null;
    }

    public List<List<GameObject>> FindAllPaths(GameObject start, GameObject end, bool ignoreComponents, VoltageSource activeSource)
    {
        List<List<GameObject>> results = new List<List<GameObject>>();

        List<GameObject> currentPath = new List<GameObject>();

        HashSet<GameObject> visited = new HashSet<GameObject>();

        DepthFirstSearch(start, end, visited, currentPath, results, ignoreComponents, activeSource);

        return results;
    }

    private void DepthFirstSearch(GameObject current, GameObject target, HashSet<GameObject> visisted, List<GameObject> currentPath, List<List<GameObject>> results, bool ignoreComponents, VoltageSource activeSource)
    {
        visisted.Add(current);
        currentPath.Add(current);

        if (current == target)
        {
            results.Add(new List<GameObject>(currentPath));
        }
        else
        {
            foreach (GameObject neighbor in GetNeighbors(current, ignoreComponents, activeSource))
            {
                if (!visisted.Contains(neighbor))
                {
                    DepthFirstSearch(neighbor, target, visisted, currentPath, results, ignoreComponents, activeSource);
                }
            }
        }

        currentPath.RemoveAt(currentPath.Count - 1);

        visisted.Remove(current);
    }

    private List<GameObject> GetNeighbors(GameObject node, bool ignoreComponents, VoltageSource activeSource)
    {
        List<GameObject> neighbors = new List<GameObject>();

        foreach (var id in WireManager.globalConnections)
        {
            if (id.Value == null || (activeSource != null && id.Value == activeSource.gameObject))
            {
                continue;
            }

            ISwitchControl switchControl = id.Value.GetComponent<ISwitchControl>();

            if (switchControl != null && !switchControl.IsClosed)
            {
                continue;
            }

            string[] parts = id.Key.Split('-');

            if (parts[0] == node.name || parts[1] == node.name)
            {
                if (parts.Length < 2) continue;

                if (ignoreComponents && id.Value.GetComponent<IElectricalLoad>() != null)
                {
                    continue;
                }

                string neighborName = (parts[0] == node.name) ? parts[1] : parts[0];

                WireManager.allNodes.TryGetValue(neighborName, out GameObject neighborNode);

                if (neighborNode != null) neighbors.Add(neighborNode);
            }
        }

        return neighbors;
    }
}
