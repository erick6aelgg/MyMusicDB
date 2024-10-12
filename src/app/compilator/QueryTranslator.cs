using System;
using System.Text;
using System.Data.SQLite;
using System.Text.RegularExpressions;

namespace MusicDatabase.compilator;

using System;
using System.Text;
using System.Text.RegularExpressions;

public class QueryTranslator
{
    private string setOfConditions;
    private string paramValue;
    private string connectors;
    private string order;

    public QueryTranslator()
    {
        setOfConditions = @"(?<=])\s+([|&])\s+(?=\[)";
        connectors = @"\s+([|&])\s+";
        paramValue = @"(?<field>[tpaygn]):(?<value>[^\|&]+)";
        order = @"o:(?<orderField>[tpaygn])";
    }

    private void CountQuery(StringBuilder sb)
    {
        sb.Append("SELECT COUNT (*) ");
        QueryBody(sb);
    }

    private void SelectQuery(StringBuilder sb)
    {
        sb.Append("SELECT rolas.id_rola, rolas.title, performers.name AS performer_name, albums.name AS album_name ");
        QueryBody(sb);
    }

    private void QueryBody(StringBuilder sb)
    {
        sb.Append("FROM rolas ");
        sb.Append("INNER JOIN performers ON rolas.id_performer = performers.id_performer ");
        sb.Append("INNER JOIN albums ON rolas.id_album = albums.id_album ");
    }

    public string ToQuery(string input, bool count = false)
    {
        StringBuilder finalQuery = new StringBuilder();
        if(count)
            CountQuery(finalQuery);
        else
            SelectQuery(finalQuery);

        if (string.IsNullOrEmpty(input))
        {
            finalQuery.Append("WHERE 1 = 1;");
            return finalQuery.ToString();
        }

        string orderField = "";
        var orderMatch = Regex.Match(input, order);
        if (orderMatch.Success)
        {
            orderField = orderMatch.Groups["orderField"].Value.Trim();
            input = Regex.Replace(input, order, "").Trim();
        }

        bool isFirstSet = true;

        string[] setsOfConditions = Regex.Split(input, setOfConditions);
    
        finalQuery.Append(" WHERE ");

        for (int i = 0; i < setsOfConditions.Length; i++)
        {
            string set = setsOfConditions[i].Trim();

            if (set == "|" || set == "&")
            {
                finalQuery.Append(set == "|"? "|" : "&");
                continue;
            }

            if (!isFirstSet)
            {
                finalQuery.Append(" AND ");
            }

            finalQuery.Append("(" + ProcessSetOfConditions(set) + ")");
            isFirstSet = false;
        }

        if (orderMatch.Success)
        {
            orderField = orderMatch.Groups["orderField"].Value.Trim();
            finalQuery.Append(" ORDER BY ");

            switch (orderField)
            {
                case "t":
                    finalQuery.Append("rolas.title");
                    break;
                case "p":
                    finalQuery.Append("performers.name");
                    break;
                case "a":
                    finalQuery.Append("albums.name");
                    break;
                case "y":
                    finalQuery.Append("rolas.year");
                    break;
                case "g":
                    finalQuery.Append("rolas.genre");
                    break;
                case "n":
                    finalQuery.Append("rolas.track");
                    break;
                default:
                    throw new ArgumentException("Campo de ordenamiento no válido.");
            }
        }

        return finalQuery.ToString();
    }

    private string ProcessSetOfConditions(string conditionsSet)
    {
        conditionsSet = conditionsSet.Trim('[', ']');
        string[] conditions = Regex.Split(conditionsSet, connectors);

        StringBuilder conditionsQuery = new StringBuilder();

        bool isFirstSubSet = true;
        string currentConnector = "";

        for (int i = 0; i < conditions.Length; i++)
        {
            string condition = conditions[i].Trim();

            if (condition == "|" || condition == "&")
            {
                currentConnector = condition == "|" ? " OR " : " AND ";
                continue;
            }

            if (!isFirstSubSet && currentConnector != null)
            {
                conditionsQuery.Append(currentConnector);
                currentConnector = "";
            }

            var conditionMatch = Regex.Match(condition, paramValue);
            if (conditionMatch.Success)
            {
                string field = conditionMatch.Groups["field"].Value.Trim();
                string value = conditionMatch.Groups["value"].Value.Trim();

                switch (field)
                {
                    case "t":
                        conditionsQuery.Append($"rolas.title LIKE '%{value}%'");
                        break;
                    case "p":
                        conditionsQuery.Append($"performers.name LIKE '%{value}%'");
                        break;
                    case "a":
                        conditionsQuery.Append($"albums.name LIKE '%{value}%'");
                        break;
                    case "y":
                        conditionsQuery.Append($"rolas.year = {value}");
                        break;
                    case "g":
                        conditionsQuery.Append($"rolas.genre LIKE '%{value}%'");
                        break;
                    case "n":
                        conditionsQuery.Append($"rolas.track = {value}");
                        break;
                }
            }

            isFirstSubSet = false;
        }

        return conditionsQuery.ToString();
    }
}
