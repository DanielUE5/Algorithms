#ifndef GRAPH_H
#define GRAPH_H

#include <vector>
#include <limits>
#include <stack>
#include <iostream>
#include <fstream>
#include <string>
#include <sstream>

class Edge {
public:
    int src, dest, weight;
    Edge(int s, int d, int w) : src(s), dest(d), weight(w) {}
};

class Graph {
private:
    int V;
    std::vector<std::vector<Edge>> adjList;
    void topologicalSortUtil(int v, std::vector<bool>& visited, std::stack<int>& Stack);
public:
    Graph(int V);
    void addEdge(int src, int dest, int weight);
    void shortestPath(int s);
    void readGraphFromFile(const std::string& filename);
};

#endif
