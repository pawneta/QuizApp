using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace Quiz.DAL.Encje
{
    internal class Question
    {
        public sbyte? Id { get; set; }
        public sbyte IdQuiz { get; set; }
        public string Content { get; set; }
        public string Answer_1 { get; set; }
        public string Answer_2 { get; set; }
        public string Answer_3 { get; set; }
        public string Answer_4 { get; set; }
        public string Answer { get; set; }

        public Question(SqliteDataReader sqliteDataReader)
        {
            Id = sbyte.Parse(sqliteDataReader["Id"].ToString());
            IdQuiz = sbyte.Parse(sqliteDataReader["idQuiz"].ToString());
            Content = sqliteDataReader["content"].ToString();
            Answer_1 = sqliteDataReader["answer_1"].ToString();
            Answer_2 = sqliteDataReader["answer_2"].ToString();
            Answer_3 = sqliteDataReader["answer_3"].ToString();
            Answer_4 = sqliteDataReader["answer_4"].ToString();
            Answer = sqliteDataReader["answer"].ToString();
        }
        public Question(sbyte idQuiz, string content, string answer_1, string answer_2, string answer_3, string answer_4, string answer)
        {
            Id = null;
            IdQuiz = idQuiz;
            Content = content.Trim();
            Answer_1 = answer_1.Trim();
            Answer_2 = answer_2.Trim();
            Answer_3 = answer_3.Trim();
            Answer_4 = answer_4.Trim();
            Answer = answer.Trim();
        }
        public Question(sbyte? id, sbyte idQuiz, string content, string answer_1, string answer_2, string answer_3, string answer_4, string answer)
        {
            Id = id;
            IdQuiz = idQuiz;
            Content = content.Trim();
            Answer_1 = answer_1.Trim();
            Answer_2 = answer_2.Trim();
            Answer_3 = answer_3.Trim();
            Answer_4 = answer_4.Trim();
            Answer = answer.Trim();
        }

        public Question(Question question)
        {
            Id = question.Id;
            IdQuiz = question.IdQuiz;
            Content = question.Content;
            Answer_1 = question.Answer_1;
            Answer_2 = question.Answer_2;
            Answer_3 = question.Answer_3;
            Answer_4 = question.Answer_4;
            Answer = question.Answer;
        }

        public string ToInsert()
        {
            return $"('{IdQuiz}','{Content}','{Answer_1}','{Answer_2},'{Answer_3}','{Answer_4}','{Answer}')";
        }

        public override bool Equals(object obj)
        {
            var question = obj as Question;
            if (question is null) return false;
            if (IdQuiz != question.IdQuiz) return false;
            if (Content.ToLower() != question.Content.ToLower()) return false;
            if (Answer_1.ToLower() != question.Answer_1.ToLower()) return false;
            if (Answer_2.ToLower() != question.Answer_2.ToLower()) return false;
            if (Answer_3.ToLower() != question.Answer_3.ToLower()) return false;
            if (Answer_4.ToLower() != question.Answer_4.ToLower()) return false;
            if (Answer.ToLower() != question.Answer.ToLower()) return false;

            return true;
        }

    }
}
