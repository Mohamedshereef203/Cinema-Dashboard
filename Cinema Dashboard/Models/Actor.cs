namespace Cinema_Dashboard.Models
{
    public class Actor
    {
        public int Id { get; set; } 
        public string FullName { get; set; } 
        public string ImgUrl { get; set; } 

        public ICollection<MovieActor> MovieActors { get; set; }

    }
}
