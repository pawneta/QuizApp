using Quiz.DAL.Encje;
using Quiz.ViewModel.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace Quiz.ViewModel
{
    using Quiz.Model;
    using BaseClasses;
    using DAL.Encje;
    using System.Windows;
    using System.Windows.Input;
    using System.Windows.Controls;
    using Navigation;
    using System.Diagnostics.Eventing.Reader;
    using Quiz.View;

    internal class EditQuizViewModel:ViewModelBase
    {
        private string _content;
        private string _answer_1;
        private string _answer_2;
        private string _answer_3;
        private string _answer_4;
        private string _answer;
        public int NumberOfQuestion { get; set; }
        private string _color1;
        private string _color2;
        private string _color3;
        private string _color4;
        public ICommand BackToMainWindowCommand { get; }
        public static string NameOfQuiz { get; set; }
        public List<Question> QuestionFromTheOneQuiz { get; set; }
        public Question DisplayedQuestion { get; set; }

        public EditQuizViewModel(NavigationStore navigationStore)
        {
            NameOfQuiz = EditChooseQuizViewModel.NameOfQuiz;
            BackToPreviousQuestionCommand = new RelayCommand(BackToPreviousQuesiton, null);
            GoToNextQuestionCommand = new RelayCommand(GoToNextQuetion, null);
            EditQuesitonCommand = new RelayCommand(EditQuestionInDataBase, null);
            DeleteQuestionCommand = new RelayCommand(DeleteQuestion, null);
            EditCorrectAnswer1Command = new RelayCommand(EditCorrectAnswer1, null);
            EditCorrectAnswer2Command = new RelayCommand(EditCorrectAnswer2, null);
            EditCorrectAnswer3Command = new RelayCommand(EditCorrectAnswer3, null);
            EditCorrectAnswer4Command = new RelayCommand(EditCorrectAnswer4, null);
            
            
            StartWindowViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new StartWindowViewModel(navigationStore);
                    NameOfQuiz = null;
                },
                arg => true);
            NewQuestionViewModelCommand = new RelayCommand(
              arg =>
              {
                  navigationStore.CurrentViewModel = new NewQuestionViewModel(navigationStore);
                  NameOfQuiz = null;
              },
              arg => true);
            StartEditQuizViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new EditQuizViewModel(navigationStore);
                },
                arg => true);
            GetQuestions();
            DispayedQuestions(null);


        }
        public ICommand StartWindowViewModelCommand{ get; }
        public ICommand NewQuestionViewModelCommand { get; }
        public ICommand StartEditQuizViewModelCommand { get; }



        public string Content
        {
            get { return _content; }
            set
            {
                _content = value;
                onPropertyChanged(nameof(Content));
            }
        }
        public string Answer_1
        {
            get { return _answer_1; }
            set
            {
                _answer_1 = value;
                onPropertyChanged(nameof(Answer_1));
            }
        }
        public string Answer_2
        {
            get { return _answer_2; }
            set
            {
                _answer_2 = value;
                onPropertyChanged(nameof(Answer_2));
            }
        }
        public string Answer_3
        {
            get { return _answer_3; }
            set
            {
                _answer_3 = value;
                onPropertyChanged(nameof(Answer_3));
            }
        }
        public string Answer_4
        {
            get { return _answer_4; }
            set
            {
                _answer_4 = value;
                onPropertyChanged(nameof(Answer_4));
            }
        }
        public string Answer
        {
            get { return _answer; }
            set
            {
                _answer = value;
                onPropertyChanged(_answer);
            }
        }
        public string Color1
        {
            get { return _color1; }
            set
            {
                _color1 = value;
                onPropertyChanged(nameof(Color1));
            }
        }
        public string Color2
        {
            get { return _color2; }
            set
            {
                _color2 = value;
                onPropertyChanged(nameof(Color2));
            }
        }
        public string Color3
        {
            get { return _color3; }
            set
            {
                _color3 = value;
                onPropertyChanged(nameof(Color3));
            }
        }
        public string Color4
        {
            get { return _color4; }
            set
            {
                _color4 = value;
                onPropertyChanged(nameof(Color4));
            }
        }
        private void DispayedQuestions(bool? NextOrPrevious)
        {
            if (DisplayedQuestion == null)
                if (QuestionFromTheOneQuiz.Count > 0)
                {
                    NumberOfQuestion = 1;
                    ModifiedTheDisplayQuestion();
                }
                else
                {
                    if (MessageBox.Show("Quiz nie ma pytań. Czy chcesz dodać nowe pytanie?", "Brak pytań", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                      
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            NewQuestionViewModelCommand.Execute(null);
                        }), System.Windows.Threading.DispatcherPriority.Background);
                        return;
                    }
                }

            else if ((bool)NextOrPrevious)
                if (NumberOfQuestion + 1 <= QuestionFromTheOneQuiz.Count)
                {
                    DisplayedQuestion = QuestionFromTheOneQuiz[NumberOfQuestion];
                    NumberOfQuestion += 1;
                    ModifiedTheDisplayQuestion();
                }
                else
                {
                    MessageBox.Show("Quiz nie ma więcej pytań");
                    if (MessageBox.Show("Czy chcesz dodać nowe pytanie?", "Brak pytań", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        NewQuestionViewModelCommand.Execute(null);
                    }
                }
            else
                if (NumberOfQuestion - 1 > 0)
            {
                DisplayedQuestion = QuestionFromTheOneQuiz[NumberOfQuestion - 2];
                NumberOfQuestion -= 1;
                ModifiedTheDisplayQuestion();

            }
            else
                MessageBox.Show("To jest pierwsze pytanie w Quizie");
            
        }


        public ICommand BackToPreviousQuestionCommand { get; }
        public ICommand GoToNextQuestionCommand { get; }


        private void ModifiedTheDisplayQuestion()
        {
            DisplayedQuestion = QuestionFromTheOneQuiz[NumberOfQuestion - 1];
            Content = DisplayedQuestion.Content;
            Answer_1 = DisplayedQuestion.Answer_1;
            Answer_2 = DisplayedQuestion.Answer_2;
            Answer_3 = DisplayedQuestion.Answer_3;
            Answer_4 = DisplayedQuestion.Answer_4;
            Color1 = ChangeToColor(DisplayedQuestion.Answer[0]);
            Color2 = ChangeToColor(DisplayedQuestion.Answer[1]);
            Color3 = ChangeToColor(DisplayedQuestion.Answer[2]);
            Color4 = ChangeToColor(DisplayedQuestion.Answer[3]);
        }

        private string ChangeToColor(char number)
        {
            if (number == '1')
                return "green";
            else
                return "red";
        }

     
        private void BackToPreviousQuesiton(object parameter)
        {
            ChangesCheck();
            DispayedQuestions(false);
        }
        private void GoToNextQuetion(object parameter)
        {
            ChangesCheck();
            DispayedQuestions(true);
        }

        private void ChangesCheck()
        {

            GetAnswer();
            Question question = new Question(DisplayedQuestion.Id, DisplayedQuestion.IdQuiz, Content, Answer_1, Answer_2, Answer_3, Answer_4, Answer);
             if (question.Content != DisplayedQuestion.Content ||
        question.Answer_1 != DisplayedQuestion.Answer_1 ||
        question.Answer_2 != DisplayedQuestion.Answer_2 ||
        question.Answer_3 != DisplayedQuestion.Answer_3 ||
        question.Answer_4 != DisplayedQuestion.Answer_4 ||
        question.Answer != DisplayedQuestion.Answer)
            {
                    if (MessageBox.Show("Czy chcesz zatwierdzić zmiany?", "Brak pytań", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        EditQuesitonCommand.Execute(null);
                    }
            }
        }


        private void GetQuestions()
        {
            List<Question> questions = Model.LoadAllQuestionFromDataBase();
            int IndexOfQuiz = DAL.Repozytoria.RepozytoriumQuiz.GetId_quizFromQuiz(NameOfQuiz);
            List<Question> temp = new List<Question>();
            foreach (Question question in questions)
            {
                if ((int)question.IdQuiz == IndexOfQuiz)
                {
                    temp.Add(question);
                }
            }
            QuestionFromTheOneQuiz = temp;
        }
     
        public ICommand EditQuesitonCommand { get; }
        public void EditQuestionInDataBase(object parameter)
        {
            if (CheckTheCoorrectOfData())
            {
                Question questionToEdit = new Question(DisplayedQuestion.Id, DisplayedQuestion.IdQuiz, Content, Answer_1, Answer_2, Answer_3, Answer_4, Answer);
                if (DAL.Repozytoria.RepozytoriumQuestion.EditQuestionInDataBase(questionToEdit))
                {
                    GetQuestions();
                    ModifiedTheDisplayQuestion();
                }
            }
        }

        public ICommand EditCorrectAnswer1Command { get; }
        public void EditCorrectAnswer1(object parameter)
        {
            Color1 = EditColor(Color1);
        }
        public ICommand EditCorrectAnswer2Command { get; }
        public void EditCorrectAnswer2(object parameter)
        {
            Color2 = EditColor(Color2);
        }
        public ICommand EditCorrectAnswer3Command { get; }
        public void EditCorrectAnswer3(object parameter)
        {
            Color3 = EditColor(Color3);
        }
        public ICommand EditCorrectAnswer4Command { get; }
        public void EditCorrectAnswer4(object parameter)
        {
            Color4 = EditColor(Color4);
        }

        private string EditColor(string color)
        {
            if (color == "red")
                return "green";
            else
                return "red";
        }
        private void BuildAnswer(string color)
        {
            if (color == "red")
                Answer += "0";
            else
                Answer += "1";
        }

        private void GetAnswer()
        {
            Answer = "";
            BuildAnswer(Color1);
            BuildAnswer(Color2);
            BuildAnswer(Color3);
            BuildAnswer(Color4);
        }


        private bool CheckTheCoorrectOfData()
        {
            GetAnswer();
            if (Answer == "0000") { MessageBox.Show("Co najmniej 1 z odpowiedzi musibyć poprawna"); return false; }
            if (!CheckIfComplited()) { return false; }
            return true;
        }

        private bool CheckIfComplited()
        {
            if (_content == "" || _answer_1 == "" || _answer_2 == "" || _answer_3 == "" || _answer_4 == "")
            {
                MessageBox.Show("Pola nie mogą być puste");
                return false;
            }
            if (_answer_1 == _answer_2 || _answer_1 == _answer_3 || _answer_1 == _answer_4 || _answer_2 == _answer_3 || _answer_2 == _answer_4 || _answer_3 == _answer_4)
            {
                MessageBox.Show("Odpowiedzi nie mogą się powtarzać");
                return false;
            }
            return true;
        }
        public ICommand DeleteQuestionCommand { get; }
        public void DeleteQuestion(object parameter)
        {
            if (Model.DeleteQuestionFromDataBase((int)DisplayedQuestion.Id))
            {
                GetQuestions();
                MessageBox.Show("Usunięto wybrane pytanie pytanie");
                if (NumberOfQuestion <= QuestionFromTheOneQuiz.Count)
                {
                    DisplayedQuestion = QuestionFromTheOneQuiz[NumberOfQuestion];
                    ModifiedTheDisplayQuestion();
                }
                else if (QuestionFromTheOneQuiz.Count > 0)
                {
                    NumberOfQuestion--;
                    DisplayedQuestion = QuestionFromTheOneQuiz[NumberOfQuestion - 1];
                    ModifiedTheDisplayQuestion();
                }
                else { 
                    MessageBox.Show("Quiz nie ma więcej pytań");
                    if (MessageBox.Show("Czy chcesz dodać nowe pytanie?", "Brak pytań", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        NewQuestionViewModelCommand.Execute(null);
                    }
                    else
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            StartWindowViewModelCommand.Execute(null);
                        }), System.Windows.Threading.DispatcherPriority.Background);
                    return;
                }
            }
        }
    }
}
