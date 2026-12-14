using System;
using System.Collections.Generic;
using System.Text;

namespace MovieProjekt
{
    internal class Movie
    {
        private int id;
        private string title;
        private string genre;
        private int year;
        private double rating;

        public Movie(int id, string title, string genre, int year, double rating)
        {
            this.id = id;
            this.title = title;
            this.genre = genre;
            this.year = year;
            this.rating = rating;
        }

        public int Id { get => id; set => id = value; }
        public string Title { get => title; set => title = value; }
        public string Genre { get => genre; set => genre = value; }
        public int Year { get => year; set => year = value; }
        public double Rating { get => rating; set => rating = value; }
    }
}
