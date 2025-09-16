using System;
using System.Collections.Generic;

public class Graph
{
    private int numberOfNodes;
    private Dictionary<string, List<string>> adjacentList;

    public Graph()
    {
        numberOfNodes = 0;
        adjacentList = new Dictionary<string, List<string>>();
    }

    public void AddVertex(string node)
    {
        if (!adjacentList.ContainsKey(node))
        {
            adjacentList[node] = new List<string>();
            numberOfNodes++;
        }
    }

    public void AddEdge(string node1, string node2)
    {
        //Undirected Graph
        adjacentList[node1].Add(node2);
        adjacentList[node2].Add(node1);
    }

    public void ShowConnections()
    {
        foreach (var node in adjacentList.Keys)
        {
            var nodeConnections = adjacentList[node];
            string connections = string.Join(" ", nodeConnections);
            Console.WriteLine($"{node} --> {connections}");
        }
    }
}

class Program
{
    static void Main()
    {
        Graph myGraph = new Graph();

        myGraph.AddVertex("0");
        myGraph.AddVertex("1");
        myGraph.AddVertex("2");
        myGraph.AddVertex("3");
        myGraph.AddVertex("4");
        myGraph.AddVertex("5");
        myGraph.AddVertex("6");

        myGraph.AddEdge("3", "1");
        myGraph.AddEdge("3", "4");
        myGraph.AddEdge("4", "2");
        myGraph.AddEdge("4", "5");
        myGraph.AddEdge("1", "0");
        myGraph.AddEdge("3", "1");
        myGraph.AddEdge("0", "2");
        myGraph.AddEdge("6", "5");

        myGraph.ShowConnections();
    }
}
