using WebApplication1.Dtos;

namespace WebApplication1.InterFaces
{
    public interface IGuest
    {
        void addGuest(CreateGuestDto createGuestDto);
        List<GettGuestDto> GettGuest();
        bool PutGuest(int id , PutGuestDto PutGuestDto);
        bool Delete(int id);
    }
}
