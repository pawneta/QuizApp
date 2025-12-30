using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz.Navigation;
using System.Windows.Input;
using Quiz.ViewModel.BaseClasses;
using System.Collections.ObjectModel;
using System.Windows;

namespace Quiz.ViewModel
{
    using Quiz.Model;
    using BaseClasses;
    using DAL;
    //using System.Data.Entity.Core.Objects.DataClasses;
    using System.Windows;
    using System.Windows.Input;
    using System.Collections.ObjectModel;
    using Quiz.DAL.Encje;

    internal class NewQuizViewModel : ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
        public NewQuizViewModel(NavigationStore navigationStore)
        {
            _navigationStore = navigationStore;
            Model = new Model();
            ButtonCommand = new RelayCommand(OnButtonClicked, null);
            StartWindowViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new StartWindowViewModel(navigationStore);
                },
                arg => true);
        }

        public ICommand StartWindowViewModelCommand
        { get; }

        private Model Model { get; }



        private string _name;
        private bool _addAvailable;
        public static string NameOfQuiz;


        public ICommand ButtonCommand { get; }
     
        private void OnButtonClicked(object parameter)
        {
            System.Windows.MessageBox.Show("Quiz został dodany do bazy!");
            string buttonText = parameter as string;
            NameOfQuiz = buttonText;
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

        private ICommand add = null;

        public ICommand Add
        {
            get
            {
                if (add == null)
                {

                    add = new RelayCommand(
                          arg =>
                          {
                              var quiz = new Quiz(Name);

                              if (Model.AddQuizToDataBase(quiz))
                              {
                                  System.Windows.MessageBox.Show("Quiz został dodany do bazy!");
                                  NameOfQuiz = _name;
                                  _navigationStore.CurrentViewModel = new NewQuestionViewModel(_navigationStore);

                              }
                              else
                              {
                                  MessageBox.Show("W bazie danych istnieje już quiz o takiej nazwie");
                              }
                          }
                          ,
                          arg => (Name != "")
                          );
                }
                return add;
            }
        }

    }
}