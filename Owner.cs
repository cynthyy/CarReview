namespace CarReview.Models
{
    public class Owner
    {
        public int Id { get; set; } 

        public string FirstName { get; set; }   

        public string LastName { get; set; }

        public string CarName { get; set; }

        public Country Country { get; set; }    

        public ICollection<CarOwner> CarOwners { get; set; }    
    }
}
