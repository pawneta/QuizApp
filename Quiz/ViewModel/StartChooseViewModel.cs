using Quiz.ViewModel.BaseClasses;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace Quiz.ViewModel
{
    using Quiz.Model;
    using Quiz.Navigation;
    using Quiz.Model;
    using BaseClasses;

    using System.Windows;
    using System.Windows.Input;
    using System.Collections.ObjectModel;
    using Quiz.DAL.Encje;

    internal class StartChooseViewModel:ViewModelBase
    {
        public ObservableCollection<string> Buttons { get; set; }
        Model model = new Model();
        //SolveQuizViewModel qq = new SolveQuizViewModel();
        private string _name;
        public static string NameOfQuiz { get; set; }

        private bool _addAvailable;
        public ICommand ButtonCommand { get; }
        public ICommand BackToMainWindowCommand { get; }
        public ICommand CreateSolveQuizCommand { get; }


        public StartChooseViewModel(NavigationStore navigationStore)
        {
            Buttons = new ObservableCollection<string>();
            foreach (var item in model.Quiz)
            {
                Buttons.Add(item.Name.ToString());
            }
            ButtonCommand = new RelayCommand(OnButtonClicked, null);
            StartWindowViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new StartWindowViewModel(navigationStore);
                },
                arg => true);
            SolveQuizViewModelCommand = new RelayCommand(
               arg =>
               {
                   if (_name != null)
                   {
                       navigationStore.CurrentViewModel = new SolveQuizViewModel(navigationStore);
                       var quiz = new Quiz(Name);
                   }
                   else
                       MessageBox.Show("Wybierz quiz");
               },
               arg => true);



        }

        public ICommand StartWindowViewModelCommand{ get; }
        public ICommand SolveQuizViewModelCommand { get; }

        private void OnButtonClicked(object parameter)
        {
            NameOfQuiz = parameter.ToString();
            string buttonText = parameter as string;
            _name = buttonText;
            System.Windows.MessageBox.Show("Quiz o nazwie \"" + buttonText + "\" został wybrany z bazy!                                      Możesz wciąz zmienić swój wybór klikając inny bloczek:)");
        }

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                onPropertyChanged(nameof(Name));

                AddAvailable = !string.IsNullOrEmpty(value);
            }
        }


        //przycisk podswitlony lub nie
        public bool AddAvailable
        {
            get { return _addAvailable; }
            set
            {
                _addAvailable = value;
                onPropertyChanged(nameof(AddAvailable));
            }
        }

        ObservableCollection<Quiz> Quiz { get; set; }



    //ICommand Choose można usunąc 
        private ICommand choose = null;

        public ICommand Choose
        {
            get
            {
                if (choose == null)
                {

                    choose = new RelayCommand(
                          arg =>
                          {
                              var quiz = new Quiz(Name);

                          }
                    ,
                          arg => (Name != "")
                          );
                }
                return choose;

            }

        }



    }
}
