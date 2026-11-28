using Microsoft.Win32;
using PdfSharp;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Text;

namespace FileAssist.Model
{
    public class ToolModel
    {
        public ToolModel()
        {
            PdfSharpLicense.SetAgplLicense();
        }

        public void SelectAndMergePdfs()
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                Multiselect = true,
                Title = "Select PDF files to merge"
            };

            if (openDialog.ShowDialog() != true) return;

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                FileName = "MergedDocument.pdf",
                Title = "Save merged PDF"
            };

            if (saveDialog.ShowDialog() != true) return;

            MergePdfFiles(openDialog.FileNames, saveDialog.FileName);
        }

        private void MergePdfFiles(string[] filePaths, string outputPath)
        {
            using PdfDocument outputDocument = new PdfDocument();

            foreach (string file in filePaths)
            {
                // Open each selected PDF in Import mode
                using PdfDocument inputDocument = PdfReader.Open(file, PdfDocumentOpenMode.Import);

                // Copy every page into the output document
                for (int i = 0; i < inputDocument.PageCount; i++)
                {
                    outputDocument.AddPage(inputDocument.Pages[i]);
                }
            }

            outputDocument.Save(outputPath);
        }
    }
}
