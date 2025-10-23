using GameProject;

GamerManager gamerManager = new GamerManager(new UserValidationManager());
gamerManager.Add(new Gamer 
{ 
    Id = 1, 
    BirthYear = 2004, 
    FirstName = "Yusuf", 
    LastName = "Karaca", 
    NickName = "Roe", 
    IdentityNumber = 123456789 
});
