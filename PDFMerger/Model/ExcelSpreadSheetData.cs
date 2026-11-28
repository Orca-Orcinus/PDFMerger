using System;
using System.Collections.Generic;
using System.Text;

namespace FileAssist.Model
{
    public class ExcelSpreadSheetData
    {
        public string SheetTitle { get; set; } = "Report";
        public List<string> Headers { get; set; } = new();
        public List<List<string>> Rows { get; set; } = new();
    }
}
