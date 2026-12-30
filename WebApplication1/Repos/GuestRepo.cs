using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.InterFaces;
using WebApplication1.Models;

namespace WebApplication1.Repos
{
    public class GuestRepo : IGuest
    {
        private readonly AppDbContext context;
        public GuestRepo(AppDbContext _context)
        {
            context = _context;
        }
        public void addGuest(CreateGuestDto createGuestDto)
        {
            Guest guest = new Guest
            {
                Name = createGuestDto.Name,
                Email = createGuestDto.Email
            };
            var staffs = context.staffs.Where(s => createGuestDto.StaffIDs.Contains(s.Id)).ToList();

            if(staffs.Count !=  createGuestDto.StaffIDs.Distinct().Count())
            {
                throw new ArgumentException("One or more staff IDs are invalid.");
            }

            foreach (var s in staffs) 
            {
                guest.GuestStaffs.Add(new GuestStaff { StaffId = s.Id });
            }
            Room room = new Room
            {
                RoomNumber = createGuestDto.RoomNumber,
                Type = createGuestDto.Type,
                Guest = guest
            };
            context.guests.Add(guest);
            context.rooms.Add(room);
            context.SaveChanges();
        }

        public bool Delete(int id)
        {
            var guest = context.guests.FirstOrDefault(g => g.Id == id);
            if (guest != null)
            {
                var room = context.rooms.FirstOrDefault(r => r.GuestId == guest.Id);
                var gueststaff = context.guestStaffs.FirstOrDefault(gs => gs.GuestId == guest.Id);
                context.guestStaffs.Remove(gueststaff);
                context.rooms.Remove(room);
                context.guests.Remove(guest);
                context.SaveChanges();
                return true;
            }
            else {
                return false;

            }
        }

        public List<GettGuestDto> GettGuest()
        {
            var guest = context.guests.Select(g => new GettGuestDto
            {
                Id = g.Id,
                Name = g.Name,
                Email = g.Email,

                RoomNumber = g.room.RoomNumber,
                Type = g.room.Type,

                StaffIDs = context.guestStaffs.Where(s => s.GuestId == g.Id).Select(gs => gs.StaffId).ToList()





            }).ToList();


            return guest;
        }

        public bool PutGuest(int id , PutGuestDto putGuestDto)
        {
            var guest = context.guests.FirstOrDefault(g => g.Id == id);
            if (guest != null)
            {
                guest.Email = putGuestDto.Email;
                guest.Name = putGuestDto.Name;

                var r = context.rooms.FirstOrDefault(r => r.GuestId == guest.Id);
                r.RoomNumber = putGuestDto.RoomNumber;
                r.Type = putGuestDto.Type;
                context.SaveChanges();
                return true;
            }
            else {
                return false;
            }
        }
    }
}
