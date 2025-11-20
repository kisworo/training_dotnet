using LibraryApp.DTOs;
using LibraryApp.Models;

namespace LibraryApp.Abstract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllMembersAsync();
        Task<MemberDto?> GetMemberByIdAsync(int id);
        Task<MemberDto> CreateMemberAsync(CreateMemberDto createMemberDto);
        Task<MemberDto?> UpdateMemberAsync(int id, UpdateMemberDto updateMemberDto);
        Task<bool> DeleteMemberAsync(int id);
        Task<IEnumerable<MemberDto>> SearchMembersAsync(string searchTerm);
    }
}