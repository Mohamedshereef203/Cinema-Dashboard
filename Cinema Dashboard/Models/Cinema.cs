namespace Cinema_Dashboard.Models
{
    public class Cinema
    {
        public int Id { get; set; } 
        public string Name { get; set; } 
        public string ImgUrl { get; set; }
        public ICollection<Movie> Movies { get; set; }
    }

}

