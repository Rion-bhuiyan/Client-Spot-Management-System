using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace examination_one.Models
{
    public class Spot
    {
        public int SpotId { get; set; }
        [Display(Name = "Spot Name"), Required]
        public string SpotName { get; set; }
        public virtual ICollection<BookingEntry> BookingEntries { get; set; }
    }
    public partial class Client
    {
        public int ClientId { get; set; }
        [Display(Name = "Client Name"), Required]
        public string ClientName { get; set; }
        [Display(Name = "Date of Birth"), Required, Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public System.DateTime BirthDate { get; set; }
        public int Age { get; set; }
        public string Picture { get; set; }
        [Display(Name = "Marital Status")]
        public bool MaritalStatus { get; set; }
        public virtual ICollection<BookingEntry> BookingEntries { get; set; }

    }
    public partial class BookingEntry
    {
        public int BookingEntryId { get; set; }
        [Display(Name = "Client"), Required]
        public int ClientId { get; set; }
        [Display(Name = "Spot"), Required]
        public int SpotId { get; set; }

        public virtual Client Client { get; set; }
        public virtual Spot Spot { get; set; }
    }
    public partial class TravelDbContext : DbContext
    {
        public virtual DbSet<BookingEntry> BookingEntries { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<Spot> Spots { get; set; }
    }
}