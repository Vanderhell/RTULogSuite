using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.IO;
using System.Windows;

namespace RTULogScope
{
    /// <summary>
    /// Provides functionality to load newline-delimited JSON (NDJSON) logs
    /// into a DataTable for visualization or analysis.
    /// Each line in the file is expected to be a valid JSON object with a
    /// "timestamp" field and a "values" array containing key-value-unit triples.
    /// </summary>
    public static class JsonLogLoader
    {
        /// <summary>
        /// Loads a JSON log file into a DataTable.
        /// Assumes each line is a separate JSON object with a timestamp and an array of measurement values.
        /// Automatically creates columns for measurement keys as they appear.
        /// Explicit null values are replaced with 0.0; absent measurements remain empty.
        /// </summary>
        /// <param name="path">Full path to the log file</param>
        /// <returns>Populated DataTable, or empty if loading fails</returns>
        public static DataTable Load(string path)
        {
            var table = new DataTable();

            try
            {
                // Parse each non-empty line and expand the schema as new keys appear.
                table.Columns.Add("timestamp", typeof(string));
                foreach (var line in File.ReadLines(path))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var obj = JObject.Parse(line);
                    var values = (JArray)obj["values"];
                    foreach (JObject valueObj in values)
                    {
                        string key = (string)valueObj["key"];
                        if (!table.Columns.Contains(key))
                            table.Columns.Add(key, typeof(double));
                    }

                    var row = table.NewRow();
                    row["timestamp"] = (string)obj["timestamp"];

                    foreach (JObject valueObj in values)
                    {
                        string key = (string)valueObj["key"];
                        JToken token = valueObj["value"];

                        // Replace nulls with 0.0 to prevent exception
                        double value = (token != null && token.Type != JTokenType.Null)
                            ? token.Value<double>()
                            : 0.0;

                        row[key] = value;
                    }

                    table.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                // Show error dialog if JSON loading fails
                MessageBox.Show(
                    $"Error while reading JSON file:\n{path}\n\nDetails:\n{ex.Message}",
                    "JSON Read Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

            return table;
        }
    }
}
