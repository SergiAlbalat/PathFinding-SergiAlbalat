using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int Size;
    public BoxCollider2D Panel;
    public GameObject token;
    public GameObject start;
    public GameObject end;
    public GameObject visited;
    public GameObject finalPath; 

    private Node[,] NodeMatrix;
    private int startPosx, startPosy;
    private int endPosx, endPosy;

    private List<AStarEntry> openList;
    private HashSet<Node> closedSet;

    void Awake()
    {
        Instance = this;
        Calculs.CalculateDistances(Panel, Size);
    }

    private void Start()
    {
        startPosx = Random.Range(0, Size);
        startPosy = Random.Range(0, Size);
        do
        {
            endPosx = Random.Range(0, Size);
            endPosy = Random.Range(0, Size);
        } while (endPosx == startPosx && endPosy == startPosy);

        NodeMatrix = new Node[Size, Size];
        CreateNodes();
    }

    public void CreateNodes()
    {
        for (int i = 0; i < Size; i++)
            for (int j = 0; j < Size; j++)
            {
                NodeMatrix[i, j] = new Node(i, j, Calculs.CalculatePoint(i, j));
                NodeMatrix[i, j].Heuristic = Calculs.CalculateHeuristic(NodeMatrix[i, j], endPosx, endPosy);
            }

        for (int i = 0; i < Size; i++)
            for (int j = 0; j < Size; j++)
                SetWays(NodeMatrix[i, j], i, j);

        Instantiate(start, NodeMatrix[startPosx, startPosy].RealPosition, Quaternion.identity);
        Instantiate(end, NodeMatrix[endPosx, endPosy].RealPosition, Quaternion.identity);

        PrepareAlgorithm();
        Invoke("SearchAlgorithmStep", 0.1f);
    }

    public void PrepareAlgorithm()
    {
        openList = new List<AStarEntry>();
        closedSet = new HashSet<Node>();

        Node startNode = NodeMatrix[startPosx, startPosy];
        openList.Add(new AStarEntry(startNode, 0f, null));
    }

    public void SearchAlgorithmStep()
    {
        if (openList.Count == 0)
        {
            Debug.Log("No path found!");
            return;
        }

        int bestIndex = 0;
        float bestF = openList[0].GCost + openList[0].Node.Heuristic;
        for (int i = 1; i < openList.Count; i++)
        {
            float f = openList[i].GCost + openList[i].Node.Heuristic;
            if (f < bestF)
            {
                bestF = f;
                bestIndex = i;
            }
        }

        AStarEntry current = openList[bestIndex];
        openList.RemoveAt(bestIndex);

        Node currentNode = current.Node;
        closedSet.Add(currentNode);

        bool isStart = currentNode.PositionX == startPosx && currentNode.PositionY == startPosy;
        bool isEnd = currentNode.PositionX == endPosx && currentNode.PositionY == endPosy;
        if (!isStart && !isEnd)
            Instantiate(visited, currentNode.RealPosition, Quaternion.identity);

        if (currentNode.PositionX == endPosx && currentNode.PositionY == endPosy)
        {
            Debug.Log("Path found!");
            ShowPath(current);
            return;
        }

        foreach (Way way in currentNode.WayList)
        {
            Node neighbour = way.NodeDestiny;
            if (closedSet.Contains(neighbour)) continue;

            float tentativeG = current.GCost + way.Cost;

            AStarEntry existing = openList.Find(e => e.Node == neighbour);
            if (existing != null)
            {
                if (tentativeG < existing.GCost)
                {
                    existing.GCost = tentativeG;
                    existing.Parent = current;
                }
            }
            else
            {
                openList.Add(new AStarEntry(neighbour, tentativeG, current));

                bool nIsStart = neighbour.PositionX == startPosx && neighbour.PositionY == startPosy;
                bool nIsEnd = neighbour.PositionX == endPosx && neighbour.PositionY == endPosy;
                if (!nIsStart && !nIsEnd)
                    Instantiate(token, neighbour.RealPosition, Quaternion.identity);
            }
        }

        Invoke("SearchAlgorithmStep", 0.3f);
    }
    public void ShowPath(AStarEntry goalEntry)
    {
        List<Node> optimalPath = new List<Node>();
        AStarEntry step = goalEntry;

        while (step != null)
        {
            optimalPath.Add(step.Node);
            step = step.Parent;
        }

        optimalPath.Reverse(); 

        Debug.Log($"Optimal path: {optimalPath.Count} nodes");
        foreach (Node n in optimalPath)
            Debug.Log($"  -> ({n.PositionX}, {n.PositionY})");

        StartCoroutine(AnimateFinalPath(optimalPath));
    }

    private IEnumerator AnimateFinalPath(List<Node> optimalPath)
    {
        foreach (Node n in optimalPath)
        {
            bool isStart = n.PositionX == startPosx && n.PositionY == startPosy;
            bool isEnd = n.PositionX == endPosx && n.PositionY == endPosy;

            if (!isStart && !isEnd)
                Instantiate(finalPath, n.RealPosition, Quaternion.identity);

            yield return new WaitForSeconds(0.15f);
        }

        Debug.Log("Final path fully displayed.");
    }

    public void SetWays(Node node, int x, int y)
    {
        node.WayList = new List<Way>();

        if (x > 0)
            node.WayList.Add(new Way(NodeMatrix[x - 1, y], Calculs.LinearDistance));
        if (x < Size - 1)
            node.WayList.Add(new Way(NodeMatrix[x + 1, y], Calculs.LinearDistance));
        if (y > 0)
            node.WayList.Add(new Way(NodeMatrix[x, y - 1], Calculs.LinearDistance));
        if (y < Size - 1)
            node.WayList.Add(new Way(NodeMatrix[x, y + 1], Calculs.LinearDistance));

        if (x > 0 && y > 0)
            node.WayList.Add(new Way(NodeMatrix[x - 1, y - 1], Calculs.DiagonalDistance));
        if (x > 0 && y < Size - 1)
            node.WayList.Add(new Way(NodeMatrix[x - 1, y + 1], Calculs.DiagonalDistance));
        if (x < Size - 1 && y > 0)
            node.WayList.Add(new Way(NodeMatrix[x + 1, y - 1], Calculs.DiagonalDistance));
        if (x < Size - 1 && y < Size - 1)
            node.WayList.Add(new Way(NodeMatrix[x + 1, y + 1], Calculs.DiagonalDistance));
    }
}


public class AStarEntry
{
    public Node Node;
    public float GCost;       
    public AStarEntry Parent; 

    public AStarEntry(Node node, float gCost, AStarEntry parent)
    {
        Node = node;
        GCost = gCost;
        Parent = parent;
    }
}