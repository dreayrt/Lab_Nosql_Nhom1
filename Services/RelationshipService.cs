using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Neo4j.Driver;
using huit_nhom1_Neoj4.Model;

namespace huit_nhom1_Neoj4.Services
{
    public class RelationshipService
    {
        private readonly IDriver _driver;

        public RelationshipService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<List<Relationships>> GetAllRelationshipsAsync()
        {
            var relationships = new List<Relationships>();
            using (var session = _driver.AsyncSession())
            {
                var result = await session.ReadTransactionAsync(async tx =>
                {
                    var cursor = await tx.RunAsync(@"
                        MATCH (a)-[r]->(b)
                        RETURN id(r) AS relId,
                               coalesce(a.name, toString(id(a))) AS startNode,
                               type(r) AS relType,
                               coalesce(b.name, toString(id(b))) AS endNode,
                               properties(r) AS props
                        ORDER BY relId DESC");
                    return await cursor.ToListAsync();
                });

                foreach (var record in result)
                {
                    var relIdObj = record["relId"];
                    long idVal = 0;
                    if (relIdObj != null) long.TryParse(relIdObj.ToString(), out idVal);

                    var props = record["props"].As<IDictionary<string, object>>();
                    var rel = new Relationships
                    {
                        Id = idVal,
                        StartNodeId = record["startNode"]?.ToString() ?? "",
                        Type = record["relType"]?.ToString() ?? "",
                        EndNodeId = record["endNode"]?.ToString() ?? "",
                        Properties = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
                    };

                    if (props != null)
                    {
                        foreach (var kvp in props)
                        {
                            rel.Properties[kvp.Key] = kvp.Value ?? "";
                        }
                    }
                    relationships.Add(rel);
                }
            }
            return relationships;
        }

        public async Task<List<string>> GetRelationshipTypesAsync()
        {
            var defaultTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "FRIEND_OF",
                "MARRIED_TO",
                "PARENT_OF",
                "CHILD_OF",
                "COLLEAGUE_OF",
                "KNOWS",
                "WORKS_WITH",
                "LOVES",
                "MANAGES",
                "RELATED_TO"
            };

            using (var session = _driver.AsyncSession())
            {
                var dbTypes = await session.ReadTransactionAsync(async tx =>
                {
                    var cursor = await tx.RunAsync("MATCH ()-[r]->() RETURN DISTINCT type(r) AS relType");
                    return await cursor.ToListAsync();
                });

                foreach (var record in dbTypes)
                {
                    var val = record["relType"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        defaultTypes.Add(val.Trim());
                    }
                }
            }

            return defaultTypes.OrderBy(t => t).ToList();
        }

        public async Task<List<string>> GetAllNodeNamesAsync()
        {
            var nodeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var session = _driver.AsyncSession())
            {
                var result = await session.ReadTransactionAsync(async tx =>
                {
                    var cursor = await tx.RunAsync("MATCH (n) RETURN coalesce(n.name, toString(id(n))) AS name ORDER BY name");
                    return await cursor.ToListAsync();
                });

                foreach (var record in result)
                {
                    var val = record["name"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        nodeNames.Add(val.Trim());
                    }
                }
            }
            return nodeNames.OrderBy(n => n).ToList();
        }

        public async Task<long> CreateRelationshipAsync(string startNodeName, string endNodeName, string relType, Dictionary<string, object> properties)
        {
            if (string.IsNullOrWhiteSpace(startNodeName)) throw new ArgumentException("Vui lòng nhập Node nguồn.");
            if (string.IsNullOrWhiteSpace(endNodeName)) throw new ArgumentException("Vui lòng nhập Node đích.");

            string safeType = new string((relType ?? "RELATED_TO").Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray()).ToUpper();
            if (string.IsNullOrWhiteSpace(safeType)) safeType = "RELATED_TO";

            using (var session = _driver.AsyncSession())
            {
                var relId = await session.WriteTransactionAsync(async tx =>
                {
                    var cursor = await tx.RunAsync($@"
                        MATCH (a), (b)
                        WHERE (a.name = $startName OR toString(id(a)) = $startName)
                          AND (b.name = $endName OR toString(id(b)) = $endName)
                        WITH a, b LIMIT 1
                        CREATE (a)-[r:{safeType}]->(b)
                        SET r = $props
                        RETURN id(r) AS relId
                    ", new
                    {
                        startName = startNodeName.Trim(),
                        endName = endNodeName.Trim(),
                        props = properties ?? new Dictionary<string, object>()
                    });

                    var records = await cursor.ToListAsync();
                    if (records.Count == 0) return -1L;
                    long idVal = 0;
                    long.TryParse(records[0]["relId"]?.ToString(), out idVal);
                    return idVal;
                });

                if (relId == -1L)
                {
                    throw new Exception($"Không tìm thấy Node nguồn '{startNodeName}' hoặc Node đích '{endNodeName}'.");
                }
                return relId;
            }
        }

        public async Task<bool> UpdateRelationshipAsync(long relId, string startNodeName, string endNodeName, string relType, Dictionary<string, object> properties)
        {
            if (string.IsNullOrWhiteSpace(startNodeName)) throw new ArgumentException("Vui lòng nhập Node nguồn.");
            if (string.IsNullOrWhiteSpace(endNodeName)) throw new ArgumentException("Vui lòng nhập Node đích.");

            string safeType = new string((relType ?? "RELATED_TO").Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray()).ToUpper();
            if (string.IsNullOrWhiteSpace(safeType)) safeType = "RELATED_TO";

            using (var session = _driver.AsyncSession())
            {
                var updatedId = await session.WriteTransactionAsync(async tx =>
                {
                    var cursor = await tx.RunAsync($@"
                        MATCH (newA), (newB)
                        WHERE (newA.name = $startName OR toString(id(newA)) = $startName)
                          AND (newB.name = $endName OR toString(id(newB)) = $endName)
                        WITH newA, newB LIMIT 1
                        OPTIONAL MATCH (newA)-[oldR]->(newB)
                        DELETE oldR
                        WITH newA, newB
                        OPTIONAL MATCH ()-[selectedR]->() WHERE id(selectedR) = $relId
                        DELETE selectedR
                        WITH newA, newB
                        CREATE (newA)-[newR:{safeType}]->(newB)
                        SET newR = $props
                        RETURN id(newR) AS relId
                    ", new
                    {
                        relId,
                        startName = startNodeName.Trim(),
                        endName = endNodeName.Trim(),
                        props = properties ?? new Dictionary<string, object>()
                    });

                    var records = await cursor.ToListAsync();
                    if (records.Count == 0) return -1L;
                    long idVal = 0;
                    long.TryParse(records[0]["relId"]?.ToString(), out idVal);
                    return idVal;
                });

                return updatedId != -1L;
            }
        }

        public async Task<bool> DeleteRelationshipAsync(long relId)
        {
            using (var session = _driver.AsyncSession())
            {
                await session.WriteTransactionAsync(async tx =>
                {
                    await tx.RunAsync("MATCH ()-[r]->() WHERE id(r) = $relId DELETE r", new { relId });
                });
                return true;
            }
        }

        public async Task<bool> RemoveRelationshipPropertyAsync(long relId, string propertyKey)
        {
            string safeKey = new string((propertyKey ?? "").Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
            if (string.IsNullOrEmpty(safeKey)) return false;

            using (var session = _driver.AsyncSession())
            {
                await session.WriteTransactionAsync(async tx =>
                {
                    await tx.RunAsync($"MATCH ()-[r]->() WHERE id(r) = $relId REMOVE r.{safeKey}", new { relId });
                });
                return true;
            }
        }

        public async Task<int> DeleteAllRelationshipsByTypeAsync(string relType)
        {
            string safeType = new string((relType ?? "").Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray()).ToUpper();
            if (string.IsNullOrWhiteSpace(safeType)) return 0;

            using (var session = _driver.AsyncSession())
            {
                return await session.WriteTransactionAsync(async tx =>
                {
                    var countCursor = await tx.RunAsync($"MATCH ()-[r:{safeType}]->() RETURN count(r) AS total");
                    var countRecord = await countCursor.SingleAsync();
                    int count = countRecord["total"].As<int>();

                    if (count > 0)
                    {
                        await tx.RunAsync($"MATCH ()-[r:{safeType}]->() DELETE r");
                    }
                    return count;
                });
            }
        }
    }
}
