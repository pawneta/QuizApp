using Quiz.DAL.Encje;
using Quiz.ViewModel.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows;
using Quiz.Model;
using NAudio;
using NAudio.Lame;


namespace Quiz.ViewModel
{
    using Google.Apis.Auth.OAuth2;
    using Google.Cloud.TextToSpeech.V1;
    using NAudio.Wave;
    using Quiz.Model;
    using Quiz.Navigation;
    using Quiz.ViewModel;
    using System.IO;

    internal class SolveQuizViewModel:ViewModelBase
    {
      
        private string _content;
        private string _answer_1;
        private string _answer_2;
        private string _answer_3;
        private string _answer_4;
        private string _answer;
        private string _guessAnswer;
        public bool _check1 = true;
        public bool _check2 = true;
        public bool _check3 = true;
        public bool _check4 = true;
        private bool _addAvailable;
        private int ScoreCount;
        private int QuestionCount;
        private int QuestionsStatus = 0;

        private Visibility _stackPanelVisibility;
        public ICommand BackToMainWindowCommand { get; }
        public ICommand GoToNextQuestionCommand { get; }

        private string NameOfQuiz { get; set; } = StartChooseViewModel.NameOfQuiz;
        private List<Question> QuestionsOfQuiz { get; set; }
        

        public int IdQuiz { get; set; }
        private Model Model { get; } = new Model();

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

        public string GuessAnswer
        {
            get { return _guessAnswer; }
            set
            {
                _guessAnswer = value;
                onPropertyChanged(_guessAnswer);
            }
        }
        public bool Check1
        {
            get { return _check1; }
            set
            {
                _check1 = value;
                GetAnswer();
                onPropertyChanged(_check1.ToString());
                AddAvailable = CheckIfLeastOneAnswerIsTrue();
            }
        }
        public bool Check2
        {
            get { return _check2; }
            set
            {
                _check2 = value;
                GetAnswer();
                onPropertyChanged(_check2.ToString());
                AddAvailable = CheckIfLeastOneAnswerIsTrue();
            }
        }
        public bool Check3
        {
            get { return _check3; }
            set
            {
                _check3 = value;
                GetAnswer();
                onPropertyChanged(_check3.ToString());
                AddAvailable = CheckIfLeastOneAnswerIsTrue();
            }
        }
        public bool Check4
        {
            get { return _check4; }
            set
            {
                _check4 = value;
                GetAnswer();
                onPropertyChanged(_check4.ToString());
                AddAvailable = CheckIfLeastOneAnswerIsTrue();
            }
        }


        //zegar

        private TimeOnly Czas = new TimeOnly(0,0,0);
        public string czas { get => Czas.ToLongTimeString(); }
         private TimeSpan interval = new TimeSpan(0,0,1);
        private Timer _timer;


        public SolveQuizViewModel(NavigationStore navigationStore)
        {
            //timer
            _timer = new Timer((o) => { Czas = Czas.Add(interval); onPropertyChanged(nameof(czas)); }, null, 0, 1000);

            StartWindowViewModelCommand = new RelayCommand(
                arg =>
                {
                    navigationStore.CurrentViewModel = new StartWindowViewModel(navigationStore);
                },
                arg => true);

            GetQuestions();
            if (QuestionCount == 0)
            {
                StartWindowViewModelCommand.Execute(null);
            }
            else
                LoadQuestionToSolve(QuestionsOfQuiz[QuestionsStatus]);
            GoToNextQuestionCommand = new RelayCommand(GoToNextQuetion, null);
        }


        public ICommand StartWindowViewModelCommand{ get; }


        private void GetQuestions()
        {
            List<Question> pytania = Model.LoadAllQuestionFromDataBase();
            int IndexOfQuiz = DAL.Repozytoria.RepozytoriumQuiz.GetId_quizFromQuiz(NameOfQuiz);
            List<Question> temp = new List<Question>();
            foreach (Question question in pytania)
            {

                if ((int)question.IdQuiz == IndexOfQuiz)
                {
                    temp.Add(question);
                }

            }
            QuestionsOfQuiz = temp;
            QuestionCount = temp.Count();
            if (QuestionCount == 0)
            {
                
                MessageBox.Show("Quiz nie ma pytań do rozwiązania");
                
                    //MessageBox.Show(":)");// to się wyświetla 
                    //NewQuestionViewModelCommand.Execute(null);
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        StartWindowViewModelCommand.Execute(null);
                    }), System.Windows.Threading.DispatcherPriority.Background);
                    
                
            }
        }

        private async void LoadQuestionToSolve(Question question)
        {
            
            Content = question.Content;
            Answer = question.Answer;
            Answer_1 = question.Answer_1;
            Answer_2 = question.Answer_2;
            Answer_3 = question.Answer_3;
            Answer_4 = question.Answer_4;

            await ReadTheQuestions(Content);

            QuestionsStatus++;

        }

        private void GoToNextQuetion(object parameter)
        {
            if (_guessAnswer == _answer)
            {
                ScoreCount++;
            }
            if (QuestionsStatus < QuestionCount)
            {
                //MessageBox.Show(GuessAnswer);
                //MessageBox.Show(Answer);
                

                //MessageBox.Show(ScoreCount.ToString());
                LoadQuestionToSolve(QuestionsOfQuiz[QuestionsStatus]);
                // MessageBox.Show("Nowe pytanie");
                //MessageBox.Show(_content);
            }
            else
            {
                MessageBox.Show("Koniec Quizu. Twój wynik to:" + ScoreCount.ToString() + "/" + QuestionCount.ToString() + ". Rozwiązanie zajęło: " + Czas.ToLongTimeString());
                StartWindowViewModelCommand.Execute(null);
            }
        }

        private void BuildAnswer(bool isanswer)
        {
            if (isanswer)
                GuessAnswer = GuessAnswer + "1";
            else
                GuessAnswer = GuessAnswer + "0";
        }
        private void GetAnswer()
        {
            GuessAnswer = "";
            BuildAnswer(Check1);
            BuildAnswer(Check2);
            BuildAnswer(Check3);
            BuildAnswer(Check4);
        }




        private bool CheckIfLeastOneAnswerIsTrue()
        {

            if (GuessAnswer == "0000")
            {
                MessageBox.Show("Conajmniej 1 odpowedź musi być prawidłowa");
                return false;
            }
            else
                return true;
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

        public static async Task<byte[]> ReadTheQuestions(string _textToRead)
        {

            //string jsonPath = "\"C:\\Users\\olast\\Downloads\\friendly-basis-445315-e0-4ca60bd7cfe3.json\"";

            //GoogleCredential credential = GoogleCredential.FromFile(jsonPath)
            //    .CreateScoped(TextToSpeechClient.DefaultScopes);

            var client = TextToSpeechClient.Create();

            var input = new SynthesisInput
            {
                Text = _textToRead
            };

            var voice = new VoiceSelectionParams
            {
                LanguageCode = "en-us",
                SsmlGender = SsmlVoiceGender.Female
            };

            var audioConfig = new AudioConfig
            {
                AudioEncoding = AudioEncoding.Mp3
            };


            var response = client.SynthesizeSpeech(input, voice, audioConfig);

            return response.AudioContent.ToByteArray();

            byte[] audioData = response.AudioContent.ToByteArray();

            using (var memoryStream = new MemoryStream(audioData))
            using (var reader = new Mp3FileReader(memoryStream))
            using (var outputDevice = new WaveOutEvent()) // Używamy domyślnego urządzenia audio
            {
                outputDevice.Init(reader);
                outputDevice.Play();

                // Czekamy, aż dźwięk się skończy
                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    await Task.Delay(100); // Czekamy aż dźwięk się skończy
                }
            }
        }
    }
}
