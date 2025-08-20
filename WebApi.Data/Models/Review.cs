using System.ComponentModel.DataAnnotations;

namespace WebApi.Data.Models;

public class Review : IEntity
{
   
        public int Id { get; set; }

        public int Rating { get; set; }  

        public string? Comment { get; set; }

        public int UserId { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public User User { get; set; } = null!;




}
