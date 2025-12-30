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
    internal class EditChooseQuizViewModel : ViewModelBase
    {
        public EditChooseQuizViewModel(NavigationStore navigationStore)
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
            StartEditQuizViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new EditQuizViewModel(navigationStore);
                },
                arg => true);
            DeleteTheQuizCommand = new RelayCommand(DeleteTheQuiz, null);

        }
        public ICommand StartEditQuizViewModelCommand { get; }
        public ICommand StartWindowViewModelCommand { get; }

        public ICommand DeleteTheQuizCommand { get; }
        public void DeleteTheQuiz(object parameter)
        {
           if( DAL.Repozytoria.RepozytoriumQuiz.DeleteQuizFromDataBase((sbyte)DAL.Repozytoria.RepozytoriumQuiz.GetId_quizFromQuiz(NameOfQuiz)))
            {
 
                Buttons.Clear();
                model = new Model();
                foreach (var item in model.Quiz)
                {
                    Buttons.Add(item.Name.ToString());
                }
                NameOfQuiz = null;
                AddAvailable = false;
                MessageBox.Show("Quiz został pomyślnie usunięty.");
            }
           else
            {
                MessageBox.Show("Wystąpił problem podczas usuwania quizu.");
            }
        }


        public ObservableCollection<string> Buttons { get; set; }
        Model model = new Model();
        public ICommand ButtonCommand { get; }
        public ICommand BackToMainWindowCommand { get; }
        public static string NameOfQuiz { get; set; }

        

        private void OnButtonClicked(object parameter)
        {
            string buttonText = parameter as string;
            NameOfQuiz = buttonText;
            AddAvailable = true;
            MessageBox.Show($"Wybrano quiz: {buttonText}");
        }

        private bool _addAvailable;
        public bool AddAvailable
        {
            get { return _addAvailable; }
            set
            {
                _addAvailable = value;
                onPropertyChanged(nameof(AddAvailable));
            }
        }


    }

}

