using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AppBindingCommands.ViewModels
{
    public class UsuarioViewModel : INotifyPropertyChanged
    {
        public async Task CountCharacters()
        {
            string nameLenght = 
                string.Format("seu nome tem {0} letras", name.Length);

            await Application.Current.MainPage.DisplayAlert("Informção", nameLenght, "ok");

  
        }
        public ICommand CountCommand { get; }

        public UsuarioViewModel()
        {
            ShowMessageCommand = new Command(ShowMessage);
            CountCommand = new Command(async() => await CountCharacters());
            CleanCommand = new Command(async () => await CleanConfirmation());
            ShowOptionsCommand = new Command(async () => await ShowOptions());
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
        //atalho ctrl + R+ E: CRIA AS PROPRIEDADES
        private string name = string.Empty;

        //PROPRIEDADE      *********
        public string Name
        { get => name;
          set
           { 
              name = value; 
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(DisplayName));
           }
        
        }
        public string DisplayName => $"Nome digitado: {Name}";

        private string displayMessage = string.Empty;
        public string DisplayMessage

        { get => displayMessage;
          set
            {
                if(displayMessage == value)
                    return;

                displayMessage = value;
                OnPropertyChanged(nameof(DisplayMessage));
                
            }
        }
        public ICommand ShowMessageCommand { get; }

        public void ShowMessage()
        {
            DateTime data = DateTime.Now;
            DisplayMessage = $"Boa noite!! {Name} hoje é {data}";
        }


        public ICommand CleanCommand { get; }
        public async Task CleanConfirmation()
        {
            if (await Application.Current.MainPage
                .DisplayAlert("Confirmação", "Confirma limpeza dos dados?", "Yes", "No"))
            {
                Name= string.Empty;
                DisplayMessage = string.Empty;
                OnPropertyChanged(Name);
                OnPropertyChanged(DisplayMessage);

                await Application.Current.MainPage
                    .DisplayAlert("Informação", "Limpeza realizada com sucesso", "Ok");

            }
        }

        public ICommand ShowOptionsCommand { get; } 
        public async Task ShowOptions()
        {
            string result = await Application.Current.MainPage
                .DisplayActionSheet("Selecione uma opção: ", "",
                "Cancelar", "Limpar", "Contar Caracteres", "Exibir Saudação");
            if (result != null)
            {
                if(result.Equals("Limpar"))
                    await CleanConfirmation();
                if(result.Equals("Contar Caracteres"))
                    await CountCharacters();
                if (result.Equals("Exibir Saudação"))
                    ShowMessage();
            }
        }

    }

}
