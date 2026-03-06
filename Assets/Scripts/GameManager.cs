using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    //private int[,] GameMatrix; //0 not chosen, 1 player, 2 enemy de momento no hago nada con esto
    private Node[,] NodeMatrix;
    private int startPosx, startPosy;
    private int endPosx, endPosy;
    private bool _notFound = true;
    private int currentX;
    private int currentY;
    private float shortestHeuristic;
    private List<Node> visitedNodes;
    private List<Node> nodesToVisit;
    private List<Way> ways;
    void Awake()
    {
        Instance = this;
        //GameMatrix = new int[Size, Size];
        Calculs.CalculateDistances(Panel, Size);
    }
    private void Start()
    {
        /*for(int i = 0; i<Size; i++)
        {
            for (int j = 0; j< Size; j++)
            {
                GameMatrix[i, j] = 0;
            }
        }*/
        
        startPosx = Random.Range(0, Size);
        startPosy = Random.Range(0, Size);
        do
        {
            endPosx = Random.Range(0, Size);
            endPosy = Random.Range(0, Size);
        } while(endPosx== startPosx || endPosy== startPosy);

        //GameMatrix[startPosx, startPosy] = 2;
        //GameMatrix[startPosx, startPosy] = 1;
        NodeMatrix = new Node[Size, Size];
        CreateNodes();
    }
    public void CreateNodes()
    {
        for(int i=0; i<Size; i++)
        {
            for(int j=0; j<Size; j++)
            {
                NodeMatrix[i, j] = new Node(i, j, Calculs.CalculatePoint(i,j));
                NodeMatrix[i,j].Heuristic = Calculs.CalculateHeuristic(NodeMatrix[i,j],endPosx,endPosy);
            }
        }
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                SetWays(NodeMatrix[i, j], i, j);
            }
        }
        Instantiate(start, NodeMatrix[startPosx, startPosy].RealPosition, Quaternion.identity);
        Instantiate(end, NodeMatrix[endPosx, endPosy].RealPosition, Quaternion.identity);
        //DebugMatrix();
        PrepareAlgorithm();
        SearchAlgorithm();
    }
    public void DebugMatrix()
    {
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                Instantiate(token, NodeMatrix[i, j].RealPosition, Quaternion.identity);
                Debug.Log("Element (" + j + ", " + i + ")");
                Debug.Log("Position " + NodeMatrix[i, j].RealPosition);
                Debug.Log("Heuristic " + NodeMatrix[i, j].Heuristic);
                Debug.Log("Ways: ");
                foreach (var way in NodeMatrix[i, j].WayList)
                {
                    Debug.Log(" (" + way.NodeDestiny.PositionX + ", " + way.NodeDestiny.PositionY + ")");
                }
            }
        }
    }
    public void PrepareAlgorithm()
    {
        currentX = startPosx;
        currentY = startPosy;
        shortestHeuristic = NodeMatrix[currentX, currentY].Heuristic;
        visitedNodes = new List<Node>();
        nodesToVisit = new List<Node>();
        visitedNodes.Add(NodeMatrix[currentX, currentY]);
        ways = new List<Way>();
        for(int i = 0; i < NodeMatrix[currentX, currentY].WayList.Count; i++)
        {
            ways.Add(NodeMatrix[currentX, currentY].WayList[i]);
        }
    }
    public void SearchAlgorithm()
    {
        shortestHeuristic = Mathf.Infinity;
        for(int i = 0; i < NodeMatrix[currentX, currentY].WayList.Count; ++i)
        {
            if(!visitedNodes.Contains(NodeMatrix[currentX, currentY].WayList[i].NodeDestiny))
            {
                nodesToVisit.Add(NodeMatrix[currentX, currentY].WayList[i].NodeDestiny);
                nodesToVisit[nodesToVisit.Count - 1].Cost += NodeMatrix[currentX, currentY].WayList[i].Cost + NodeMatrix[currentX, currentY].Cost;
                nodesToVisit[nodesToVisit.Count - 1].NodeParent = NodeMatrix[currentX, currentY];
                Instantiate(token, NodeMatrix[currentX, currentY].WayList[i].NodeDestiny.RealPosition, Quaternion.identity);
            }
        }
        for(int i = 0; i < nodesToVisit.Count; ++i)
        {
            if (nodesToVisit[i].Heuristic + nodesToVisit[i].Cost <  shortestHeuristic)
            {
                shortestHeuristic = nodesToVisit[i].Heuristic + nodesToVisit[i].Cost;
            }
        }
        for(int i = 0;i < nodesToVisit.Count; i++)
        {
            if (nodesToVisit[i].Heuristic + nodesToVisit[i].Cost == shortestHeuristic)
            {
                visitedNodes.Add(nodesToVisit[i]);
                currentX = nodesToVisit[i].PositionX;
                currentY = nodesToVisit[i].PositionY;
                Instantiate(visited, NodeMatrix[currentX, currentY].RealPosition, Quaternion.identity);
                nodesToVisit.RemoveAt(i);
                break;
            }
        }
        if(currentX == endPosx && currentY == endPosy)
        {
            _notFound = false;
        }
        if (_notFound)
        {
            Invoke("SearchAlgorithm", 1f);
        }
    }
    public void ShowPath()
    {

    }
    public void SetWays(Node node, int x, int y)
    {
        node.WayList = new List<Way>();
        if (x>0)
        {
            node.WayList.Add(new Way(NodeMatrix[x - 1, y], Calculs.LinearDistance));
            if (y > 0)
            {
                node.WayList.Add(new Way(NodeMatrix[x - 1, y - 1], Calculs.DiagonalDistance));
            }
        }
        if(x<Size-1)
        {
            node.WayList.Add(new Way(NodeMatrix[x + 1, y], Calculs.LinearDistance));
            if (y > 0)
            {
                node.WayList.Add(new Way(NodeMatrix[x + 1, y - 1], Calculs.DiagonalDistance));
            }
        }
        if(y>0)
        {
            node.WayList.Add(new Way(NodeMatrix[x, y - 1], Calculs.LinearDistance));
        }
        if (y<Size-1)
        {
            node.WayList.Add(new Way(NodeMatrix[x, y + 1], Calculs.LinearDistance));
            if (x>0)
            {
                node.WayList.Add(new Way(NodeMatrix[x - 1, y + 1], Calculs.DiagonalDistance));
            }
            if (x<Size-1)
            {
                node.WayList.Add(new Way(NodeMatrix[x + 1, y + 1], Calculs.DiagonalDistance));
            }
        }
    }

}
