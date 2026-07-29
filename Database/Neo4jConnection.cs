using Neo4j.Driver;

public class Neo4jConnection
{
    private readonly IDriver _driver;

    public Neo4jConnection()
    {
        _driver = GraphDatabase.Driver(
            "bolt://localhost:7687",
            //"neo4j://127.0.0.1:7687",
            AuthTokens.Basic("neo4j", "12345678")

        );
    }

    public IDriver Driver => _driver;
}