using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz.DAL.Repozytoria
{

    using Encje;
    using Microsoft.Data.Sqlite;
    using System.Collections.ObjectModel;
    using System.Data;
    using System.Data.Common;
    using System.Windows;
    using System.Windows.Controls;

    internal class RepozytoriumQuestion
    {
        private const string ALL_QUESTIONS = "SELECT * FROM question";

        private const string ADD_QUESTION = "INSERT INTO `question`(`id_quiz`,`content`, `answer_1`, `answer_2`, `answer_3`,`answer_4`,`answer`) VALUES ";


        public static List<Question> DownloadAllQuestion()
        {
            List<Question> questions = new List<Question>();
            using (var connection = DBConnection.Instance.Connection)
            {

                string createQuizTable = @"
    CREATE TABLE IF NOT EXISTS [Quiz] (
        [Id] INTEGER NOT NULL PRIMARY KEY,
        [Name] TEXT NOT NULL
    );";
                string createQuestionTable = @"
    CREATE TABLE IF NOT EXISTS [Question] (
        [Id] INTEGER NOT NULL PRIMARY KEY,
        [IdQuiz] INTEGER NOT NULL,
        [Content] TEXT NOT NULL,
        [Answer_1] TEXT NOT NULL,
        [Answer_2] TEXT NOT NULL,
        [Answer_3] TEXT NOT NULL,
        [Answer_4] TEXT NOT NULL,
        [Answer] TEXT NOT NULL
    );";

                connection.Open();
                using (var command1 = new SqliteCommand(createQuizTable, connection))
                {
                    command1.ExecuteNonQuery();
                }
                using (var command1 = new SqliteCommand(createQuestionTable, connection))
                {
                    command1.ExecuteNonQuery();
                }


                SqliteCommand command = new SqliteCommand(ALL_QUESTIONS, connection);
                connection.Open();
                var reader = command.ExecuteReader();
                while (reader.Read())
                    questions.Add(new Question(reader));
                connection.Close();
            }
            return questions;
        }

        public static bool EditQuestionInDataBase(Question question)
        {
            bool stan = false;
            using (var connection = DBConnection.Instance.Connection)
            {
                connection.Open();
                string sql = "UPDATE question SET content=@content, answer_1=@answer_1, answer_2=@answer_2, answer_3=@answer_3, answer_4=@answer_4, answer=@answer WHERE id=@id";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", question.Id);
                    command.Parameters.AddWithValue("@content", question.Content);
                    command.Parameters.AddWithValue("@answer_1", question.Answer_1);
                    command.Parameters.AddWithValue("@answer_2", question.Answer_2);
                    command.Parameters.AddWithValue("@answer_3", question.Answer_3);
                    command.Parameters.AddWithValue("@answer_4", question.Answer_4);
                    command.Parameters.AddWithValue("@answer", question.Answer);

                    var rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        stan = true;
                    }

                }
                connection.Close();
            }
            return stan;
        }



        public static bool AddNewQuestionToDatabase(Question question)
        {
            bool stan = false;
            using (var connection = DBConnection.Instance.Connection)
            {
                connection.Open();
                string sql = "INSERT INTO question (idQuiz, content, answer_1, answer_2, answer_3, answer_4, answer) VALUES (@idQuiz, @content, @answer_1, @answer_2, @answer_3, @answer_4, @answer)";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@idQuiz", question.IdQuiz);
                    command.Parameters.AddWithValue("@content", question.Content);
                    command.Parameters.AddWithValue("@answer_1", question.Answer_1);
                    command.Parameters.AddWithValue("@answer_2", question.Answer_2);
                    command.Parameters.AddWithValue("@answer_3", question.Answer_3);
                    command.Parameters.AddWithValue("@answer_4", question.Answer_4);
                    command.Parameters.AddWithValue("@answer", question.Answer);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        stan = true;
                    }
                }
                connection.Close();
            }
            return stan;
        }
        public static bool DeleteQuestionFromDataBase(int questionId)
        {
            bool status = false;
            using (var connection = DBConnection.Instance.Connection)
            {
                connection.Open();
                string sql = "DELETE FROM question WHERE id=@id";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", questionId);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        status = true;
                    }
                }
                connection.Close();
            }
            return status;
        }

      

    }
}
