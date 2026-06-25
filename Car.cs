namespace CarReview.Models
{
    public class Car
    {
        public int Id { get; set; }     
        public string Name { get; set; }    
        public DateTime BirthDate { get; set; } 

        public ICollection<Review> Reviews { get; set; }    
        public ICollection<CarOwner> CarOwners { get; set; }    

        public ICollection<CarCategory> CarCategories { get; set; } 

    }
}
