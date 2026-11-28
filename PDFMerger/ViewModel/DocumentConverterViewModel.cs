using CommunityToolkit.Mvvm.Input;
using FileAssist.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace FileAssist.ViewModel
{
    public partial class DocumentConverterViewModel : ViewModelBase
    {
        public DocumentConverterViewModel()
        {

        }

        [RelayCommand(CanExecute = nameof(CanConvertDocument))]
        private void ConvertDocument()
        {

        }

        private bool CanConvertDocument()
        {
            return true;
        }
    }
}
