using CarReview.Data;
using CarReview.Models;

namespace CarReview
{
    public class Seed
    {
        private readonly DataContext dataContext;
        public Seed(DataContext context)
        {
            this.dataContext = context;
        }
        public void SeedDataContext()
        {
            if (!dataContext.CarOwners.Any())
            {
                var carOwners = new List<CarOwner>()
                {
                    new CarOwner()
                    {
                        Car = new Car()
                        {
                            Name = "Tesla",
                            BirthDate = new DateTime(2003,06,01),
                            CarCategories = new List<CarCategory>()
                            {
                                new CarCategory { Category = new Category() { Name = "Electric"}}
                            },
                            Reviews = new List<Review>()
                            {
                                new Review { Title="Tesla",Text = "Tesla has to the best ever invented", Rating = 5,
                                Reviewer = new Reviewer(){ FirstName = "Cynthia", LastName = "Onuoha" } },
                                new Review { Title="Tesla", Text = "Tesla is the best!", Rating = 5,
                                Reviewer = new Reviewer(){ FirstName = "Amanda", LastName = "Fisho" } },
                                new Review { Title="Tesla",Text = "Tesla, Tesla, Tesla", Rating = 1,
                                Reviewer = new Reviewer(){ FirstName = "Mmesoma", LastName = "Ogbonnah" } },
                            }
                        },
                        Owner = new Owner()
                        {
                            FirstName = "Cynthia",
                            LastName = "Onuoha",
                            CarName = "Range Rover",
                            Country = new Country()
                            {
                                Name = "Kanto"
                            }
                        }
                    },
                    new CarOwner()
                    {
                        Car = new Car()
                        {
                            Name = "Toyota",
                            BirthDate = new DateTime(1933,01,01),
                            CarCategories = new List<CarCategory>()
                            {
                                new CarCategory { Category = new Category() { Name = "Hybrid"}}
                            },
                            Reviews = new List<Review>()
                            {
                                new Review { Title= "Toyota", Text = "Toyota has to be the best", Rating = 5,
                                Reviewer = new Reviewer(){ FirstName = "Cynthia", LastName = "Onuoha" } },
                                new Review { Title= "Toyota",Text = "Toyota may be the fastest car, argue with your keyboard!", Rating = 5,
                                Reviewer = new Reviewer(){ FirstName = "chiwuikem", LastName = "Akalonu" } },
                                new Review { Title= "Squirtle", Text = "Toyota, Toyota, Toyota", Rating = 1,
                                Reviewer = new Reviewer(){ FirstName = "Jason", LastName = "Jason" } },
                            }
                        },
                        Owner = new Owner()
                        {
                            FirstName = "Favour",
                            LastName = "Nwafor",
                            CarName = "Honda",
                            Country = new Country()
                            {
                                Name = "Nigeria"
                            }
                        }
                    },
                                    new CarOwner()
                    {
                        Car = new Car()
                        {
                            Name = "Honda",
                            BirthDate = new DateTime(1948,09,24),
                            CarCategories = new List<CarCategory>()
                            {
                                new CarCategory { Category = new Category() { Name = "Japanese automaker"}}
                            },
                            Reviews = new List<Review>()
                            {
                                new Review { Title="Honda",Text = "Honda has to be the best yet again", Rating = 5,
                                Reviewer = new Reviewer(){ FirstName = "Cynthia", LastName = "Onuoha" } },
                                new Review { Title="Honda",Text = "Honda's amazing", Rating = 5,
                                Reviewer = new Reviewer(){ FirstName = "Jedidiah", LastName = "Iheanacho" } },
                                new Review { Title="Honda",Text = "Honda, Honda, Honda", Rating = 1,
                                Reviewer = new Reviewer(){ FirstName = "Damilare", LastName = "Ladipo" } },
                            }
                        },
                        Owner = new Owner()
                        {
                            FirstName = "Tolani",
                            LastName = "Habeeb",
                            CarName = "Ferrari",
                            Country = new Country()
                            {
                                Name = "Nigeria"
                            }
                        }
                    }
                };
                dataContext.CarOwners.AddRange(carOwners);
                dataContext.SaveChanges();
            }
        }
    }
}