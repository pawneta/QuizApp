using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quiz.Navigation;
using System.Windows.Input;
using Quiz.ViewModel.BaseClasses;

namespace Quiz.ViewModel
{
    internal class StartWindowViewModel:ViewModelBase
    {
        public StartWindowViewModel(NavigationStore navigationStore)
        {

            EditChooseQuizViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new EditChooseQuizViewModel(navigationStore);
                },
                arg => true);

            NewQuizViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new NewQuizViewModel(navigationStore);
                },
                arg => true);
            SolveQuizCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new StartChooseViewModel(navigationStore);
                },
                arg => true);
        }

        public ICommand EditChooseQuizViewModelCommand { get; }
        public ICommand NewQuizViewModelCommand{ get; }
        public ICommand SolveQuizCommand { get; }
    }
}
