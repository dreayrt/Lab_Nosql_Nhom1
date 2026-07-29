using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Neo4j.Driver;
using huit_nhom1_Neoj4.Model;

namespace huit_nhom1_Neoj4.Services
{
    public class PersonService
    {
        private readonly IDriver _driver;

        public PersonService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<List<Person>> GetAllPersonsAsync(string nodeLabel = "Person")
        {
            string label = string.IsNullOrWhiteSpace(nodeLabel) ? "Person" : nodeLabel.Trim().Replace("`", "");
            var persons = new List<Person>();
            using (var session = _driver.AsyncSession())
            {
                var result = await session.ReadTransactionAsync(async tx =>
                {
                    var cursor = await tx.RunAsync($"MATCH (n:`{label}`) RETURN properties(n) AS props ORDER BY coalesce(n.name, '')");
                    return await cursor.ToListAsync();
                });

                foreach (var record in result)
                {
                    var props = record["props"].As<IDictionary<string, object>>();
                    var person = new Person();
                    if (props != null)
                    {
                        foreach (var kvp in props)
                        {
                            string key = kvp.Key;
                            string val = kvp.Value?.ToString() ?? "";

                            if (string.Equals(key, "name", StringComparison.OrdinalIgnoreCase))
                                person.Name = val;
                            else if (string.Equals(key, "gender", StringComparison.OrdinalIgnoreCase))
                                person.Gender = val;
                            else if (string.Equals(key, "birth", StringComparison.OrdinalIgnoreCase))
                                person.Birth = val;
                            else
                                person.CustomProperties[key] = val;
                        }
                    }
                    persons.Add(person);
                }
            }
            return persons;
        }

        public async Task AddPersonAsync(Person person, string nodeLabel = "Person")
        {
            string label = string.IsNullOrWhiteSpace(nodeLabel) ? "Person" : nodeLabel.Trim().Replace("`", "");
            var propMap = BuildPropertyMap(person);

            using (var session = _driver.AsyncSession())
            {
                await session.WriteTransactionAsync(async tx =>
                {
                    await tx.RunAsync(
                        $"CREATE (n:`{label}`) SET n = $props",
                        new { props = propMap }
                    );
                });
            }
        }

        public async Task UpdatePersonAsync(string oldName, Person person, string nodeLabel = "Person")
        {
            string label = string.IsNullOrWhiteSpace(nodeLabel) ? "Person" : nodeLabel.Trim().Replace("`", "");
            var propMap = BuildPropertyMap(person);

            using (var session = _driver.AsyncSession())
            {
                await session.WriteTransactionAsync(async tx =>
                {
                    await tx.RunAsync(
                        $"MATCH (n:`{label}` {{name: $oldName}}) SET n = $props",
                        new
                        {
                            oldName = oldName ?? "",
                            props = propMap
                        }
                    );
                });
            }
        }

        public async Task DeletePersonAsync(string name, string nodeLabel = "Person")
        {
            string label = string.IsNullOrWhiteSpace(nodeLabel) ? "Person" : nodeLabel.Trim().Replace("`", "");
            using (var session = _driver.AsyncSession())
            {
                await session.WriteTransactionAsync(async tx =>
                {
                    await tx.RunAsync(
                        $"MATCH (n:`{label}` {{name: $name}}) DETACH DELETE n",
                        new { name = name ?? "" }
                    );
                });
            }
        }

        public async Task<List<Person>> SearchPersonsAsync(string keyword, string nodeLabel = "Person")
        {
            string label = string.IsNullOrWhiteSpace(nodeLabel) ? "Person" : nodeLabel.Trim().Replace("`", "");
            var persons = new List<Person>();
            using (var session = _driver.AsyncSession())
            {
                var result = await session.ReadTransactionAsync(async tx =>
                {
                    var cursor = await tx.RunAsync(
                        $"MATCH (n:`{label}`) " +
                        "WHERE any(k IN keys(n) WHERE toLower(toString(n[k])) CONTAINS toLower($kw)) " +
                        "RETURN properties(n) AS props ORDER BY coalesce(n.name, '')",
                        new { kw = keyword ?? "" }
                    );
                    return await cursor.ToListAsync();
                });

                foreach (var record in result)
                {
                    var props = record["props"].As<IDictionary<string, object>>();
                    var person = new Person();
                    if (props != null)
                    {
                        foreach (var kvp in props)
                        {
                            string key = kvp.Key;
                            string val = kvp.Value?.ToString() ?? "";

                            if (string.Equals(key, "name", StringComparison.OrdinalIgnoreCase))
                                person.Name = val;
                            else if (string.Equals(key, "gender", StringComparison.OrdinalIgnoreCase))
                                person.Gender = val;
                            else if (string.Equals(key, "birth", StringComparison.OrdinalIgnoreCase))
                                person.Birth = val;
                            else
                                person.CustomProperties[key] = val;
                        }
                    }
                    persons.Add(person);
                }
            }
            return persons;
        }

        public async Task AddPropertyToAllPersonsAsync(string propertyName, string defaultValue = "", string nodeLabel = "Person")
        {
            string label = string.IsNullOrWhiteSpace(nodeLabel) ? "Person" : nodeLabel.Trim().Replace("`", "");
            string safePropName = propertyName.Replace("`", "");
            using (var session = _driver.AsyncSession())
            {
                await session.WriteTransactionAsync(async tx =>
                {
                    string cypher = $"MATCH (n:`{label}`) SET n.`{safePropName}` = $defVal";
                    await tx.RunAsync(cypher, new { defVal = defaultValue ?? "" });
                });
            }
        }

        public async Task RemovePropertyFromAllPersonsAsync(string propertyName, string nodeLabel = "Person")
        {
            string label = string.IsNullOrWhiteSpace(nodeLabel) ? "Person" : nodeLabel.Trim().Replace("`", "");
            string safePropName = propertyName.Replace("`", "");
            using (var session = _driver.AsyncSession())
            {
                await session.WriteTransactionAsync(async tx =>
                {
                    string cypher = $"MATCH (n:`{label}`) REMOVE n.`{safePropName}`";
                    await tx.RunAsync(cypher);
                });
            }
        }

        private Dictionary<string, object> BuildPropertyMap(Person person)
        {
            var propMap = new Dictionary<string, object>
            {
                ["name"] = person.Name ?? "",
                ["gender"] = person.Gender ?? "",
                ["birth"] = person.Birth ?? ""
            };
            if (person.CustomProperties != null)
            {
                foreach (var kvp in person.CustomProperties)
                {
                    if (!string.IsNullOrWhiteSpace(kvp.Key))
                    {
                        propMap[kvp.Key] = kvp.Value ?? "";
                    }
                }
            }
            return propMap;
        }
    }
}
