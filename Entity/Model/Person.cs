namespace Entity.Model
{
    public class Person : Base
    {
        public string FirstName { get; set; }
        public string? SecondName { get; set; }
        public string FirstLastName { get; set; }
        public string? SecondLastName { get; set; }
        public int PhoneNumber { get; set; }
        public int NumberIdentification { get; set; }
        public User users { get; set; }
    }
}
