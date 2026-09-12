#include "Graph.h"

Graph::Graph(int V) : V(V) {
    adjList.resize(V);
}

void Graph::addEdge(int src, int dest, int weight) {
    adjList[src].emplace_back(src, dest, weight);
}

void Graph::topologicalSortUtil(int v, std::vector<bool>& visited, std::stack<int>& Stack) {
    visited[v] = true;
    for (const auto& edge : adjList[v]) {
        if (!visited[edge.dest])
            topologicalSortUtil(edge.dest, visited, Stack);
    }
    Stack.push(v);
}

void Graph::shortestPath(int s) {
    std::stack<int> Stack;
    std::vector<int> dist(V, std::numeric_limits<int>::max());
    std::vector<bool> visited(V, false);

    for (int i = 0; i < V; i++) {
        if (!visited[i])
            topologicalSortUtil(i, visited, Stack);
    }

    dist[s] = 0;

    while (!Stack.empty()) {
        int u = Stack.top();
        Stack.pop();

        if (dist[u] != std::numeric_limits<int>::max()) {
            for (const auto& edge : adjList[u]) {
                if (dist[edge.dest] > dist[u] + edge.weight) {
                    dist[edge.dest] = dist[u] + edge.weight;
                }
            }
        }
    }

    for (int i = 0; i < V; i++) {
        if (dist[i] == std::numeric_limits<int>::max())
            std::cout << "INF ";
        else
            std::cout << dist[i] << " ";
    }
    std::cout << std::endl;
}

void Graph::readGraphFromFile(const std::string& filename) {
    std::ifstream infile(filename);
    if (!infile.is_open()) {
        std::cerr << "Unable to open file: " << filename << std::endl;
        return;
    }

    int V, E;
    infile >> V >> E;
    this->V = V;
    adjList.resize(V);

    int src, dest, weight;
    while (infile >> src >> dest >> weight) {
        addEdge(src, dest, weight);
    }

    infile.close();
}
