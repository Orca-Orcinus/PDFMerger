using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PDFMerger.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace PDFMerger.ViewModel
{
    public partial class ToolViewModel : ViewModelBase
    {
        private ToolModel _toolModel = new ToolModel();

        public ToolViewModel()
        {

        }

        [RelayCommand(CanExecute = nameof(CanMergePdf))]
        private void MergePdf()
        {
            _toolModel.SelectAndMergePdfs();
        }

        private bool CanMergePdf()
        {
            return true;
        }
    }
}
