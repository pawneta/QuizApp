using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace Quiz.DAL.Encje
{
    internal class Quiz
    {
        public sbyte? Id { get; set; }
        public string Name { get; set; }

        public Quiz(SqliteDataReader sqliteDataReader)
        {
            Id = sbyte.Parse(sqliteDataReader["Id"].ToString());
            Name = sqliteDataReader["name"].ToString();
        }

        public Quiz(string name)
        {
            Id = null;
            Name = name.Trim();
        }

        public Quiz(Quiz quiz)
        {
            Id = quiz.Id;
            Name = quiz.Name;
        }

        public string ToInsert()
        {
            return $"('{Name}')";
        }

        public override bool Equals(object obj)
        {
            var quiz = obj as Quiz;
            if (quiz is null) return false;
            if (Name.ToLower() != quiz.Name.ToLower()) return false;

            return true;
        }
    }
}
