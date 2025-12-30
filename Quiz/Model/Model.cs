using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Cloud.TextToSpeech.V1;


namespace Quiz.Model
{
    using DAL.Encje;
    using DAL.Repozytoria;
    using Google.Apis.Auth.OAuth2;
    using System.Collections.ObjectModel;
    using System.Windows;
    internal class Model
    {
        public ObservableCollection<Quiz> Quiz { get; set; } = new ObservableCollection<Quiz>();
        public ObservableCollection<Question> Question { get; set; } = new ObservableCollection<Question>();

        public Model()
        {
            var question = RepozytoriumQuestion.DownloadAllQuestion();
            foreach (var item in question)
                Question.Add(item);
            var quiz = RepozytoriumQuiz.DownloadAllQuiz();
            foreach (var item in quiz)
                Quiz.Add(item);
        }

        public bool CheckIfQuestionExists(Question question) => Question.Contains(question);

        public bool AddQuestionToDataBase(Question question)
        {
            if (!CheckIfQuestionExists(question))
            {
                if (RepozytoriumQuestion.AddNewQuestionToDatabase(question))
                {
                    Question.Add(question);
                    return true;
                }
            }
            return false;
        }


        public bool CheckIfQuizExists(Quiz quiz) => Quiz.Contains(quiz);
        public bool AddQuizToDataBase(Quiz quiz)
        {
            if (!CheckIfQuizExists(quiz))
            {
                if (RepozytoriumQuiz.AddNewQuizToDatabase(quiz))
                {
                    Quiz.Add(quiz);
                    return true;
                }
            }
            return false;
        }

        public static List<Question> LoadAllQuestionFromDataBase()
        {
            return DAL.Repozytoria.RepozytoriumQuestion.DownloadAllQuestion();
        }

        public static bool DeleteQuestionFromDataBase(int QuestionId)
        {
            if (RepozytoriumQuestion.DeleteQuestionFromDataBase(QuestionId))
                return true;
            return false;
        }


  


    }

    
   
}
