#include "Graph.h"

int main() {
    Graph g(0);
    g.readGraphFromFile("input.txt");

    int source = 0; // assuming the source vertex is 0
    g.shortestPath(source);

    return 0;
}
