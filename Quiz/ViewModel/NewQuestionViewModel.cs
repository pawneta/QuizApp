using Quiz.DAL.Encje;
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

    internal class NewQuestionViewModel:ViewModelBase
    {
        private string _content;
        private string _answer_1;
        private string _answer_2;
        private string _answer_3;
        private string _answer_4;
        public string Answer { get; set; }
        private bool _addAvailable;
        public string NameOfQuiz { get; set; }

        public int IdQuiz { get; set; }
        private bool _isAnswer1True = true;
        public bool _isAnswer2True = true;
        public bool _isAnswer3True = true;
        public bool _isAnswer4True = true;
        private Model Model { get; } = new Model();

        public NewQuestionViewModel(NavigationStore navigationStore)
        {
            if (string.IsNullOrEmpty(NewQuizViewModel.NameOfQuiz))
            {
                NameOfQuiz = EditQuizViewModel.NameOfQuiz;
            }
            else
                NameOfQuiz = NewQuizViewModel.NameOfQuiz;
            StartWindowViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new StartWindowViewModel(navigationStore);
                },
                arg => true);
            NewQuestionViewModelCommand = new RelayCommand(
             arg =>
             {
                 navigationStore.CurrentViewModel = new NewQuestionViewModel(navigationStore);
                 NameOfQuiz = null;
             },
             arg => true);


        }
        public ICommand StartWindowViewModelCommand { get; }
        public ICommand NewQuestionViewModelCommand { get; }



   


        public string Content
        {
            get { return _content; }
            set
            {
                _content = value;
                onPropertyChanged(nameof(Content));
                AddAvailable = CheckIfComplited() && CheckIfLeastOneAnswerIsTrue();
            }
        }
        public string Answer_1
        {
            get { return _answer_1; }
            set
            {
                _answer_1 = value;
                onPropertyChanged(_answer_1);
                AddAvailable = CheckIfComplited() && CheckIfLeastOneAnswerIsTrue();
            }
        }
        public string Answer_2
        {
            get { return _answer_2; }
            set
            {
                _answer_2 = value;
                onPropertyChanged(_answer_2);
                AddAvailable = CheckIfComplited() && CheckIfLeastOneAnswerIsTrue();
            }
        }
        public string Answer_3
        {
            get { return _answer_3; }
            set
            {
                _answer_3 = value;
                onPropertyChanged(_answer_3);
                AddAvailable = CheckIfComplited() && CheckIfLeastOneAnswerIsTrue();
            }
        }
        public string Answer_4
        {
            get { return _answer_4; }
            set
            {
                _answer_4 = value;
                onPropertyChanged(_answer_4);
                AddAvailable = CheckIfComplited() && CheckIfLeastOneAnswerIsTrue();
            }
        }
        public bool IsAnswer1True
        {
            get { return _isAnswer1True; }
            set
            {
                _isAnswer1True = value;
                onPropertyChanged(_isAnswer1True.ToString());
                AddAvailable = CheckIfLeastOneAnswerIsTrue() && CheckIfComplited();
            }
        }
        public bool IsAnswer2True
        {
            get { return _isAnswer2True; }
            set
            {
                _isAnswer2True = value;
                onPropertyChanged(_isAnswer2True.ToString());
                AddAvailable = CheckIfLeastOneAnswerIsTrue() && CheckIfComplited();
            }
        }
        public bool IsAnswer3True
        {
            get { return _isAnswer3True; }
            set
            {
                _isAnswer3True = value;
                onPropertyChanged(_isAnswer3True.ToString());
                AddAvailable = CheckIfLeastOneAnswerIsTrue() && CheckIfComplited();
            }
        }
        public bool IsAnswer4True
        {
            get { return _isAnswer4True; }
            set
            {
                _isAnswer4True = value;
                GetAnswer();
                onPropertyChanged(_isAnswer4True.ToString());
                AddAvailable = CheckIfLeastOneAnswerIsTrue() && CheckIfComplited();
            }
        }

        public ObservableCollection<Question> Question { get; set; }
        private ICommand add = null;
        public ICommand Add
        {
            get
            {
                if (add == null)
                    add = new RelayCommand(
                        arg =>
                        {
                            var question = new Question((sbyte)DAL.Repozytoria.RepozytoriumQuiz.GetId_quizFromQuiz(NameOfQuiz), Content, Answer_1, Answer_2, Answer_3, Answer_4, Answer);

                            if (Model.AddQuestionToDataBase(question))
                            {
                                System.Windows.MessageBox.Show("Pytanie zostało dodane do bazy!");
                                if (MessageBox.Show("Czy chcesz dodać nowe pytanie?", "Brak pytań", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                                {
                                    NewQuestionViewModelCommand.Execute(null);
                                    ClearForm();
                                }
                                else
                                    StartWindowViewModelCommand.Execute(null);   
                            }
                            else
                                System.Windows.MessageBox.Show("Pytanie jest już w bazie!");
                        }
                        ,
                        arg => (Content != "") && (Answer_1 != "") && (Answer_2 != "") && (Answer_3 != "" && (Answer_4) != "")
                        );
                return add;
            }
        }

        private bool CheckIfComplited()
        {
            GetAnswer();
            if (_content == null) { return false; }
            if (_answer_1 == null) { return false; }
            if (_answer_2 == null) { return false; }
            if (_answer_3 == null) { return false; }
            if (_answer_4 == null) { return false; }
            if (_answer_1 == _answer_2 || _answer_1 == _answer_3 || _answer_1 == _answer_4 || _answer_2 == _answer_3 || _answer_2 == _answer_4 || _answer_3 == _answer_4)
            {
                MessageBox.Show("Odpowiedzi nie mogą się powtarzać");
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            Content = null;
            Answer_1 = null;
            Answer_2 = null;
            Answer_3 = null;
            Answer_4 = null;
            Answer = null;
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
        public ICommand BackToMainWindowCommand { get; }

        private void BuildAnswer(bool isanswer)
        {
            if (isanswer)
                Answer = Answer + "1";
            else
                Answer = Answer + "0";
        }
        private void GetAnswer()
        {
            Answer = "";
            BuildAnswer(IsAnswer1True);
            BuildAnswer(IsAnswer2True);
            BuildAnswer(IsAnswer3True);
            BuildAnswer(IsAnswer4True);
        }

       

      
        private bool CheckIfLeastOneAnswerIsTrue()
        {

            if (Answer == "0000")
            {
                MessageBox.Show("Conajmniej 1 odpowedź musi być prawidłowa");
                return false;
            }
            else
                return true;
        }
    }
}
