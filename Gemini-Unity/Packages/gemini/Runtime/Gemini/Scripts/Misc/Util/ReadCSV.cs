using UnityEngine;
using System.IO;
using System;
using System.Globalization;

namespace Gemini.Misc.Util
{
    public class ReadCSV
    {
        // Cache the detected CSV separator to avoid re-detection
        private static char? _csvSeparator = null;
        
        public static T[] readColumnData<T>(string columnName, string dataPath) where T : IConvertible
        {
            string[] data = readCSVColumn(columnName, dataPath);
            T[] dataFloat = new T[data.Length - 1];
            var VarType = typeof(T);

            for (int i = 1; i < data.Length; i++)
            {
                var elem = data[i];
                if(VarType != typeof(string))
                {
                    // Use invariant culture to parse numbers consistently across all locales
                    dataFloat[i - 1] = (T)Convert.ChangeType(elem, typeof(T), CultureInfo.InvariantCulture);
                }
                else
                {
                    dataFloat[i - 1] = (T)Convert.ChangeType(elem, typeof(T));
                }
            }
            return dataFloat;
        }

        private static string[] readCSVColumn(string columnName, string dataPath)
        {
            string fileData = File.ReadAllText(dataPath);
            var lines = fileData.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            
            // Detect the CSV separator from the first line
            char csvSeparator = DetectCSVSeparator(lines[0]);
            
            int index = ColumnIndex(columnName, lines[0], csvSeparator);
            // Remove garbage at end of CSV file
            string[] column = new string[lines.Length - 1];

            for (int i = 0; i < lines.Length - 1; i++)
            {
                var line = lines[i];
                column[i] = line.Split(csvSeparator)[index];
            }
            return column;
        }

        private static char DetectCSVSeparator(string firstRow)
        {
            // Use cached separator if already detected
            if (_csvSeparator.HasValue)
            {
                return _csvSeparator.Value;
            }

            // Common CSV separators to check
            char[] possibleSeparators = { ',', ';', '\t' };
            
            // Get the current culture's list separator as a hint
            string cultureSeparator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
            char cultureChar = cultureSeparator.Length > 0 ? cultureSeparator[0] : ',';
            
            // Check if the culture separator exists in the first row
            if (firstRow.Contains(cultureChar.ToString()))
            {
                _csvSeparator = cultureChar;
                Debug.Log($"CSV separator detected based on culture: '{cultureChar}'");
                return cultureChar;
            }
            
            // Fallback: check common separators and pick the one with most occurrences
            char bestSeparator = ',';
            int maxCount = 0;
            
            foreach (char separator in possibleSeparators)
            {
                int count = 0;
                foreach (char c in firstRow)
                {
                    if (c == separator) count++;
                }
                
                if (count > maxCount)
                {
                    maxCount = count;
                    bestSeparator = separator;
                }
            }
            
            _csvSeparator = bestSeparator;
            Debug.Log($"CSV separator detected by frequency analysis: '{bestSeparator}' (count: {maxCount})");
            return bestSeparator;
        }

        private static int ColumnIndex(string columnName, string firstRow, char separator)
        {
            var firstRowElements = firstRow.Split(separator);
            for (int i = 0; i < firstRowElements.Length; i++)
            {
                if (firstRowElements[i].Trim() == columnName.Trim())
                {
                    return i;
                }
            }
            throw new Exception(columnName + ", was not found as a column name");
        }
    }
}
