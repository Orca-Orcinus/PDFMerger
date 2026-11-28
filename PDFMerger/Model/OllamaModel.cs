using ClosedXML.Excel;
using OllamaSharp;
using OllamaSharp.Models;
using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Text.Json;

namespace FileAssist.Model
{
    public class OllamaModel
    {
        private readonly Uri _url = new Uri("http://localhost:11434");
        private OllamaApiClient _ollama;

        public OllamaModel()
        {
            _ollama = new OllamaApiClient(_url)
            {
                SelectedModel = "gemma4:latest"
            };
        }

        public async Task GenerateExcelFromPromptAsync(string userPrompt, string outputPath)
        {
            // 2. Ask Ollama to respond strictly in JSON matching your structure
            var systemInstruction = """
                You are a data generator. Output ONLY valid JSON matching this exact schema:
                {
                  "SheetTitle": "string",
                  "Headers": ["col1", "col2"],
                  "Rows": [["val1", "val2"]]
                }
                Do not include markdown formatting or explanations.
                """;

            var request = new GenerateRequest
            {
                Prompt = $"{systemInstruction}\n\nUser request: {userPrompt}",
                Format = "json", // Forces Ollama into JSON mode
                Stream = false
            };

            string jsonResponse = "";
            await foreach (var chunk in _ollama.GenerateAsync(request))
            {
                jsonResponse += chunk?.Response;
            }

            // 3. Deserialize JSON into C# object
            var data = JsonSerializer.Deserialize<ExcelSpreadSheetData>(jsonResponse);
            if (data == null) return;

            // 4. Build the Excel file with ClosedXML
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(data.SheetTitle);

            for (int col = 0; col < data.Headers.Count; col++)
                worksheet.Cell(1, col + 1).Value = data.Headers[col];

            for (int row = 0; row < data.Rows.Count; row++)
                for (int col = 0; col < data.Rows[row].Count; col++)
                    worksheet.Cell(row + 2, col + 1).Value = data.Rows[row][col];

            workbook.SaveAs(outputPath);
        }
    }
}
