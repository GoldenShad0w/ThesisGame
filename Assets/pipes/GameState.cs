using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using Random = Unity.Mathematics.Random;


public class GameState : MonoBehaviour
{

    public static bool juicy = true;
    public static int difficulty = 4;
    public static int skillEstimate = 0;
    public static int attempts = 0;

    public static int[,] graph = new int[8,8];
    public static int maxFlow = 0;

    public static bool interactionsBlocked = false;

    private static long startTime;
    private static string id;
    private static long challengeStart;

    private static StringBuilder _stringBuilder = new StringBuilder();
    
    private static Random r = new Random(12345);

    public static void CreateNewGraph() {
        attempts = 0;
        challengeStart = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        
        skillEstimate = Math.Max(0, skillEstimate);
        difficulty = CalcDiff();
        
        graph = new int[8,8];
        graph[0, 1] = r.NextInt(1, 10);
        graph[1, 2] = r.NextInt(1, 10);
        graph[2, 7] = r.NextInt(1, 10);
        graph[1, 4] = r.NextInt(1, 10);
        graph[4, 7] = r.NextInt(1, 10);

        if (difficulty > 1) {
            graph[0, 3] = r.NextInt(1, 10);
            graph[3, 4] = r.NextInt(1, 10);
        }

        if (difficulty > 2) {
            graph[1, 6] = r.NextInt(1, 10);
            graph[6, 7] = r.NextInt(1, 10);
        }

        if (difficulty > 3) {
            graph[0, 5] = r.NextInt(1, 10);
            graph[5, 6] = r.NextInt(1, 10);
        }

        maxFlow = fordFulkerson(graph, 0, 7);
        var controllers = FindObjectsByType<GraphController>();
        if (controllers.Length > 0) controllers[0].UpdateGraph();
        print("Max flow is: " + maxFlow);
    }

    public static void StartTimer() {
        startTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        byte[] bytes = new byte[3]; // 3 bytes = 6 hex digits
        RandomNumberGenerator.Fill(bytes);

        id = BitConverter.ToString(bytes).Replace("-", "");
    }

    public static string GetID() {
        return id;
    }

    public static bool IsTimerDone() {
        return (DateTimeOffset.UtcNow.ToUnixTimeSeconds() - startTime) > 360;
    }

    public static void LogChallengeData() {
        _stringBuilder.Append("solveTime = " + (DateTimeOffset.UtcNow.ToUnixTimeSeconds() - challengeStart) + ", difficulty = " + difficulty + ", attempts = " + attempts + " | ");
    }

    public static IEnumerator SendData() {
        string content = "```ID = " + id + ", juicy = " + juicy + " [" + _stringBuilder + "]```";
        string json = "{\"content\": \"" + content + "\"}";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        
        UnityWebRequest request = new UnityWebRequest("https://discord.com/api/webhooks/1487771017832042597/lNzkHWc2KuVuFWH35wNO-9yV5poOCaZ9sN0aCNXH8BC21WYC_nV6R5cjmM00UefbXp6V","POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");
        yield return request.SendWebRequest();
    }

    private static int CalcDiff() {
        return skillEstimate switch {
            < 3 => 1,
            < 6 => 2,
            < 9 => 3,
            _ => 4
        };
    }

    public static void ToggleInteractivity() {
        interactionsBlocked = !interactionsBlocked;
    }
    
    /**
     * Ford Fulkerson Implementation was taken from https://www.geeksforgeeks.org/dsa/ford-fulkerson-algorithm-for-maximum-flow-problem/
     */
    static readonly int V = 8; // Number of vertices in
                               // graph

    /* Returns true if there is a path
    from source 's' to sink 't' in residual
    graph. Also fills parent[] to store the
    path */
    private static bool bfs(int[, ] rGraph, int s, int t, int[] parent)
    {
        // Create a visited array and mark
        // all vertices as not visited
        bool[] visited = new bool[V];
        for (int i = 0; i < V; ++i)
            visited[i] = false;

        // Create a queue, enqueue source vertex and mark
        // source vertex as visited
        List<int> queue = new List<int>();
        queue.Add(s);
        visited[s] = true;
        parent[s] = -1;

        // Standard BFS Loop
        while (queue.Count != 0) {
            int u = queue[0];
            queue.RemoveAt(0);

            for (int v = 0; v < V; v++) {
                if (visited[v] == false
                    && rGraph[u, v] > 0) {
                    // If we find a connection to the sink
                    // node, then there is no point in BFS
                    // anymore We just have to set its parent
                    // and can return true
                    if (v == t) {
                        parent[v] = u;
                        return true;
                    }
                    queue.Add(v);
                    parent[v] = u;
                    visited[v] = true;
                }
            }
        }

        // We didn't reach sink in BFS starting from source,
        // so return false
        return false;
    }

    // Returns the maximum flow
    // from s to t in the given graph
    private static int fordFulkerson(int[, ] graph, int s, int t)
    {
        int u, v;

        // Create a residual graph and fill
        // the residual graph with given
        // capacities in the original graph as
        // residual capacities in residual graph

        // Residual graph where rGraph[i,j]
        // indicates residual capacity of
        // edge from i to j (if there is an
        // edge. If rGraph[i,j] is 0, then
        // there is not)
        int[, ] rGraph = new int[V, V];

        for (u = 0; u < V; u++)
            for (v = 0; v < V; v++)
                rGraph[u, v] = graph[u, v];

        // This array is filled by BFS and to store path
        int[] parent = new int[V];

        int max_flow = 0; // There is no flow initially

        // Augment the flow while there is path from source
        // to sink
        while (bfs(rGraph, s, t, parent)) {
            // Find minimum residual capacity of the edges
            // along the path filled by BFS. Or we can say
            // find the maximum flow through the path found.
            int path_flow = int.MaxValue;
            for (v = t; v != s; v = parent[v]) {
                u = parent[v];
                path_flow
                    = Math.Min(path_flow, rGraph[u, v]);
            }

            // update residual capacities of the edges and
            // reverse edges along the path
            for (v = t; v != s; v = parent[v]) {
                u = parent[v];
                rGraph[u, v] -= path_flow;
                rGraph[v, u] += path_flow;
            }

            // Add path flow to overall flow
            max_flow += path_flow;
        }

        // Return the overall flow
        return max_flow;
    }
}
