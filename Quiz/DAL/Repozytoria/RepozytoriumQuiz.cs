using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz.DAL.Repozytoria
{
    using Encje;
    using Microsoft.Data.Sqlite;
    using System.Data.Common;
    using System.Windows;
    using System.Windows.Documents;

    internal class RepozytoriumQuiz
    {
        private const string ALL_QUIZ = "SELECT * FROM quiz";
        //private const string ADD_QUIZ = "INSERT INTO `quiz`(`Id`,`Name`) VALUES ";
        private const string ADD_QUIZ = "INSERT INTO Quiz (Name) VALUES";


        public static List<Quiz> DownloadAllQuiz()
        {
            List<Quiz> quiz = new List<Quiz>();
            using (var connection = DBConnection.Instance.Connection)
            {
                SqliteCommand command = new SqliteCommand(ALL_QUIZ, connection);
                connection.Open();
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    quiz.Add(new Quiz(reader));
                }
                connection.Close();
            }
            return quiz;
        }

        public static int GetId_quizFromQuiz(string quiz)
        {
            using (var connection = DBConnection.Instance.Connection)
            {
                connection.Open();
                string query = "SELECT id FROM Quiz WHERE Name = @quiz;";
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@quiz", quiz);
                    var result = command.ExecuteScalar();
                    connection.Close();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                    {
                        return id;
                    }
                    else
                    {
                        throw new InvalidOperationException("No matching record found or result is not a valid integer.");
                    }
                }
            }
        }

        public static bool AddNewQuizToDatabase(Quiz quiz)
        {
            bool stan = false;
            using (var connection = DBConnection.Instance.Connection)
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand($"{ADD_QUIZ} {quiz.ToInsert()}; SELECT last_insert_rowid();", connection);
                var n = command.ExecuteScalar();
                if (n != null && int.TryParse(n.ToString(), out int id))
                {
                    quiz.Id = (sbyte)id;
                    stan = true;
                }
                connection.Close();
            }
            return stan;
        }
        public static bool DeleteQuestionFromOneQuizFromDataBase(sbyte quizId)
        {
            bool status = false;
            using (var connection = DBConnection.Instance.Connection)
            {
                connection.Open();
                string sql = "DELETE FROM question WHERE idQuiz=@idQuiz";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@idQuiz", quizId);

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

        public static bool DeleteQuizFromDataBase(sbyte IdOfQuiz)
        {
            DeleteQuestionFromOneQuizFromDataBase(IdOfQuiz);
            bool status = false;
            using (var connection = DBConnection.Instance.Connection)
            {
                connection.Open();
                string sql = "DELETE FROM quiz WHERE id=@id";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", IdOfQuiz);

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
